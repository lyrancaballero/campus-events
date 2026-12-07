using System.Data;
using System.Text;
using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

const string server = "tcp:cems-sql-lyran-fr.database.windows.net,1433";
const string database = "cemsdb";
Console.WriteLine($"Target: {server} / {database}");
Console.WriteLine("Run only with recorded course authorization. Use a new private Administrator password.");
Console.Write("Type BOOTSTRAP to confirm: ");
if (Console.ReadLine() != "BOOTSTRAP") return 1;
Console.Write("SQL cems_runtime password: ");
var sqlPassword = ReadSecret();
Console.Write("New Administrator email (controlled by you): ");
var email = Console.ReadLine()?.Trim() ?? "";
Console.Write("New Administrator password (at least 16 characters): ");
var password = ReadSecret();
Console.Write("Confirm Administrator password: ");
var confirmation = ReadSecret();
if (password.Length < 16 || password != confirmation || !password.Any(char.IsUpper) ||
    !password.Any(char.IsLower) || !password.Any(char.IsDigit) || !password.Any(c => !char.IsLetterOrDigit(c)) ||
    string.IsNullOrWhiteSpace(sqlPassword) || !new System.ComponentModel.DataAnnotations.EmailAddressAttribute().IsValid(email) ||
    email.EndsWith("@campus.local", StringComparison.OrdinalIgnoreCase))
{
    Console.Error.WriteLine("Invalid input. No database changes made.");
    return 1;
}
var connection = new SqlConnectionStringBuilder
{
    DataSource = server, InitialCatalog = database, UserID = "cems_runtime",
    Password = sqlPassword, Encrypt = true, TrustServerCertificate = false, ConnectTimeout = 60
};
var services = new ServiceCollection();
services.AddLogging();
services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(connection.ConnectionString));
services.AddIdentityCore<ApplicationUser>(o =>
{
    o.User.RequireUniqueEmail = true;
    o.Password.RequiredLength = 8;
    o.Password.RequireDigit = true;
    o.Password.RequireLowercase = true;
    o.Password.RequireUppercase = true;
    o.Password.RequireNonAlphanumeric = false;
}).AddRoles<IdentityRole>().AddEntityFrameworkStores<ApplicationDbContext>();
var stage = "Resolve Identity services";
try
{
    Console.WriteLine(stage);
    await using var provider = services.BuildServiceProvider();
    await using var scope = provider.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    stage = "Open database transaction";
    Console.WriteLine(stage);
    await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
    stage = "Verify migration history";
    Console.WriteLine(stage);
    if ((await db.Database.GetPendingMigrationsAsync()).Any())
        throw new InvalidOperationException("Pending migrations; bootstrap refused.");
    stage = "Check existing administrators";
    Console.WriteLine(stage);
    if (await roles.RoleExistsAsync(RoleNames.Administrator) &&
        (await users.GetUsersInRoleAsync(RoleNames.Administrator)).Count != 0)
        throw new InvalidOperationException("Administrator already exists; bootstrap refused.");
    stage = "Check account uniqueness";
    Console.WriteLine(stage);
    if (await users.FindByEmailAsync(email) is not null || await users.FindByNameAsync(email) is not null)
        throw new InvalidOperationException("Account already exists; bootstrap refused.");
    stage = "Initialize roles";
    Console.WriteLine(stage);
    foreach (var role in new[] { RoleNames.Administrator, RoleNames.Organizer })
        if (!await roles.RoleExistsAsync(role))
            Ensure(await roles.CreateAsync(new IdentityRole(role)));
    stage = "Create Administrator account";
    Console.WriteLine(stage);
    var user = new ApplicationUser { UserName = email, Email = email, DisplayName = "CEMS Production Administrator" };
    Ensure(await users.CreateAsync(user, password));
    stage = "Assign Administrator role";
    Console.WriteLine(stage);
    Ensure(await users.AddToRoleAsync(user, RoleNames.Administrator));
    stage = "Verify Administrator role";
    Console.WriteLine(stage);
    if (!await users.IsInRoleAsync(user, RoleNames.Administrator))
        throw new InvalidOperationException("Role verification failed.");
    stage = "Commit transaction";
    Console.WriteLine(stage);
    await transaction.CommitAsync();
    Console.WriteLine("SUCCESS: Administrator account and required roles initialized.");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Bootstrap failed at stage: {stage}");
    for (Exception? current = ex; current is not null; current = current.InnerException)
    {
        Console.Error.WriteLine($"Exception type: {current.GetType().FullName}");
        if (current is SqlException sql)
        {
            Console.Error.WriteLine($"SQL error: {sql.Number}; state: {sql.State}; class: {sql.Class}");

            if (sql.Number == 40615)
            {
                var match = System.Text.RegularExpressions.Regex.Match(
                    sql.Message,
                    @"Client with IP address '(\d{1,3}(?:\.\d{1,3}){3})'");

                if (match.Success)
                    Console.Error.WriteLine($"BLOCKED SQL CLIENT IP: {match.Groups[1].Value}");
            }
        }
        if (current is InvalidOperationException && current.Message is
            "Pending migrations; bootstrap refused." or
            "Administrator already exists; bootstrap refused." or
            "Account already exists; bootstrap refused." or
            "Role verification failed." or "Identity operation failed.")
            Console.Error.WriteLine(current.Message);
        foreach (var frame in new System.Diagnostics.StackTrace(current).GetFrames() ?? Array.Empty<System.Diagnostics.StackFrame>())
        {
            var method = frame.GetMethod();
            if (method is not null)
                Console.Error.WriteLine($"  {method.DeclaringType?.FullName}.{method.Name}");
        }
    }
    Console.Error.WriteLine("Verify database state before retrying.");
    return 1;
}
finally { connection.Clear(); }

static void Ensure(IdentityResult result)
{
    if (!result.Succeeded)
    {
        Console.Error.WriteLine("Identity validation: " + string.Join(", ", result.Errors.Select(e => e.Code)));
        throw new InvalidOperationException("Identity operation failed.");
    }
}
static string ReadSecret()
{
    var buffer = new StringBuilder();
    while (true)
    {
        var key = Console.ReadKey(intercept: true);
        if (key.Key == ConsoleKey.Enter) { Console.WriteLine(); return buffer.ToString(); }
        if (key.Key == ConsoleKey.Backspace) { if (buffer.Length > 0) buffer.Length--; }
        else if (!char.IsControl(key.KeyChar)) buffer.Append(key.KeyChar);
    }
}
