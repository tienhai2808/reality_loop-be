using Reading.Tests;
using Npgsql;

DomainChecks.Run();
ModelChecks.Run();
Console.WriteLine($"Passed {Check.Count} Domain/model/seed checks.");
var database = Environment.GetEnvironmentVariable("READING_TEST_DATABASE");
if (database is null)
{
    Console.WriteLine("PostgreSQL checks need an EMPTY isolated reading_tests database.");
    return;
}
if (new NpgsqlConnectionStringBuilder(database).Database != "reading_tests")
    throw new InvalidOperationException("Only the isolated reading_tests database is allowed.");
await DatabaseChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} Domain/model/seed/PostgreSQL checks.");

await ApiChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} Domain/model/seed/PostgreSQL/API checks.");
