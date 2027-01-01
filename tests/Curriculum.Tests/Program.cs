using Curriculum.Tests;
using Npgsql;

DomainChecks.Run();
ModelChecks.Run();
SeedChecks.Run();
Console.WriteLine($"Passed {Check.Count} Domain/model checks.");
var database = Environment.GetEnvironmentVariable("CURRICULUM_TEST_DATABASE");
if (database is null)
{
    Console.WriteLine("PostgreSQL checks require an EMPTY isolated curriculum_tests database.");
    return;
}
if (new NpgsqlConnectionStringBuilder(database).Database != "curriculum_tests")
    throw new InvalidOperationException("Only the isolated curriculum_tests database is allowed.");
await DatabaseChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} Domain/model/PostgreSQL checks.");

await SeedChecks.RunDatabaseAsync(database);
await ApiChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} Domain/model/PostgreSQL/API checks.");
