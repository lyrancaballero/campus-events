using System.Net;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Text.RegularExpressions;
using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;
using Xunit;

namespace CampusEvents.Tests;

public class AccountRateLimitHttpTests
{
	private const string ParticipantEmail = "student@example.test";
	private const string ParticipantPassword = "CampusTestPassword1!";

	private static FakeTimeProvider FixedClock()
	{
		var clock = new FakeTimeProvider(new DateTimeOffset(2026, 4, 15, 16, 0, 0, TimeSpan.Zero));
		clock.SetLocalTimeZone(TimeZoneInfo.CreateCustomTimeZone(
			"CemsFixedUtcMinus4", TimeSpan.FromHours(-4),
			"CEMS fixed UTC-04 test zone", "CEMS fixed UTC-04 test zone"));
		return clock;
	}

	private static WebApplicationFactory<Program> CreateHost(IsolatedSqlServerDatabase database, FakeTimeProvider clock)
	{
		return new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
		{
			builder.UseEnvironment("Testing");
			builder.UseSetting("ConnectionStrings:DefaultConnection", database.ConnectionString);

			// Resolve the application content root for the integration-test host.
			string solutionRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
			builder.UseContentRoot(Path.Combine(solutionRoot, "src", "CampusEvents"));

			// Supply the isolated SQL Server connection through test-host configuration.
			builder.ConfigureAppConfiguration((_, configuration) =>
				configuration.AddInMemoryCollection(new Dictionary<string, string?>
				{
					["ConnectionStrings:DefaultConnection"] = database.ConnectionString
				}));

			// Replace the EF Core registration to use the same isolated database.
			builder.ConfigureTestServices(services =>
			{
				services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
				services.RemoveAll<ApplicationDbContext>();
				services.AddDbContext<ApplicationDbContext>(options =>
					options.UseSqlServer(database.ConnectionString));

				services.AddSingleton<IStartupFilter, TestAddressFilter>();

				services.RemoveAll<TimeProvider>();
				services.AddSingleton<TimeProvider>(clock);

			});
		});
	}

	private static HttpClient CreateBrowserClient(WebApplicationFactory<Program> host)
	{
		return host.CreateClient(new WebApplicationFactoryClientOptions
		{
			AllowAutoRedirect = false,
			HandleCookies = true,
			BaseAddress = new Uri("https://localhost")
		});
	}

	private static async Task<string> AntiforgeryTokenAsync(HttpClient browser, string getPath)
	{
		var page = await browser.GetAsync(getPath);
		Assert.Equal(HttpStatusCode.OK, page.StatusCode);
		var html = await page.Content.ReadAsStringAsync();
		// Locate the hidden input by name, regardless of HTML attribute order.
		foreach (Match input in Regex.Matches(html, @"<input\b[^>]*>", RegexOptions.IgnoreCase))
		{
			var name = Regex.Match(input.Value, @"\bname\s*=\s*['""']([^'""']+)['""']", RegexOptions.IgnoreCase);
			if (!name.Success || name.Groups[1].Value != "__RequestVerificationToken")
			{
				continue;
			}

			var value = Regex.Match(input.Value, @"\bvalue\s*=\s*['""']([^'""']+)['""']", RegexOptions.IgnoreCase);
			Assert.True(value.Success, $"Missing antiforgery token value on {getPath}");
			return WebUtility.HtmlDecode(value.Groups[1].Value);
		}

		throw new InvalidOperationException($"Missing antiforgery token on {getPath}");
	}

	private static async Task<HttpResponseMessage> RegisterThroughFormAsync(HttpClient browser, string email)
	{
		var token = await AntiforgeryTokenAsync(browser, "/Account/Register");
		return await browser.PostAsync("/Account/Register", new FormUrlEncodedContent(
			new Dictionary<string, string>
			{
				["DisplayName"] = "New Student",
				["Email"] = email,
				["Password"] = ParticipantPassword,
				["ConfirmPassword"] = ParticipantPassword,
				["__RequestVerificationToken"] = token
			}));
	}

	private static async Task<HttpResponseMessage> LoginAttemptAsync(
		HttpClient browser, string email, string password, string? returnUrl = null)
	{
		var token = await AntiforgeryTokenAsync(browser, "/Account/Login");
		return await browser.PostAsync("/Account/Login", new FormUrlEncodedContent(
			new Dictionary<string, string>
			{
				["Email"] = email,
				["Password"] = password,
				["ReturnUrl"] = returnUrl ?? string.Empty,
				["__RequestVerificationToken"] = token
			}));
	}


    // This filter is registered only in the test host, never in the application.
    private sealed class TestAddressFilter : IStartupFilter
    {
        public TestAddressFilter() { }

        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
        {
            return app =>
            {
                app.Use(async (context, continuation) =>
                {
                    context.Connection.RemoteIpAddress = IPAddress.Parse(
                        context.Request.Headers["X-Cems-Test-Partition"].ToString() == "B"
                            ? "192.0.2.2" : "192.0.2.1");
                    await continuation();
                });
                next(app);
            };
        }
    }

    private static async Task AssertLimitedAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
        Assert.Equal("Too many attempts. Please try again later.",
            await response.Content.ReadAsStringAsync());
        Assert.True(response.Headers.TryGetValues("Retry-After", out var values));
        Assert.True(int.TryParse(Assert.Single(values!), out var seconds) && seconds > 0);
    }

    [Fact]
    public async Task Login_FiveAllowed_SixthLimited_SecondAddressAndRegisterUnaffected()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        using var host = CreateHost(database, FixedClock());
        using var browser = CreateBrowserClient(host);
        for (var i = 0; i < 5; i++)
        {
            using var response = await LoginAttemptAsync(browser, "unknown@example.test", "WrongPassword1!");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("Invalid login attempt.", await response.Content.ReadAsStringAsync());
        }
        using var refused = await LoginAttemptAsync(browser, "unknown@example.test", "WrongPassword1!");
        await AssertLimitedAsync(refused);

        // A different route retains its own budget, even at the same address.
        using var created = await RegisterThroughFormAsync(browser, "separate-route@example.test");
        Assert.Equal(HttpStatusCode.Redirect, created.StatusCode);

        using var second = CreateBrowserClient(host);
        second.DefaultRequestHeaders.Add("X-Cems-Test-Partition", "B");
        using var login = await LoginAttemptAsync(second, "separate-route@example.test", ParticipantPassword);
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
    }

    [Fact]
    public async Task Register_FiveAllowed_SixthLimited_NoUserCreated_SecondAddressAllowed()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync();
        using var host = CreateHost(database, FixedClock());
        using var browser = CreateBrowserClient(host);
        for (var i = 0; i < 5; i++)
        {
            using var response = await RegisterThroughFormAsync(browser, $"quota-{i}@example.test");
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        }
        const string blockedEmail = "quota-blocked@example.test";
        using var refused = await RegisterThroughFormAsync(browser, blockedEmail);
        await AssertLimitedAsync(refused);
        await using (var verify = database.CreateContext())
        {
            Assert.Equal(5, await verify.Users.CountAsync());
            Assert.False(await verify.Users.AnyAsync(user => user.Email == blockedEmail));
        }

        using var second = CreateBrowserClient(host);
        second.DefaultRequestHeaders.Add("X-Cems-Test-Partition", "B");
        using var allowed = await RegisterThroughFormAsync(second, blockedEmail);
        Assert.Equal(HttpStatusCode.Redirect, allowed.StatusCode);
        await using var final = database.CreateContext();
        Assert.Equal(6, await final.Users.CountAsync());
        Assert.True(await final.Users.AnyAsync(user => user.Email == blockedEmail));
    }
}
