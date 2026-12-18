using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Today.Tests;

using (var model = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
    .UseNpgsql("Host=localhost;Database=unused;Username=unused").Options))
    Check.That(!model.Database.HasPendingModelChanges(), "Today requires no entity or migration changes.");
var database = Environment.GetEnvironmentVariable("TODAY_TEST_DATABASE");
if (database is null)
{
    Console.WriteLine($"Passed {Check.Count} model check. HTTP checks need an EMPTY isolated today_tests database.");
    return;
}
if (new NpgsqlConnectionStringBuilder(database).Database != "today_tests")
    throw new InvalidOperationException("Only the isolated today_tests database is allowed.");
await ApiChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} model/PostgreSQL/HTTP checks.");
