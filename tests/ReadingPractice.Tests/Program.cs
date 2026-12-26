using Npgsql;
using ReadingPractice.Tests;

DomainChecks.Run();
ModelChecks.Run();
Console.WriteLine($"Passed {Check.Count} Domain/model checks.");
var database = Environment.GetEnvironmentVariable("READING_PRACTICE_TEST_DATABASE");
if (database is null)
{
    Console.WriteLine("PostgreSQL checks need an EMPTY isolated reading_practice_tests database.");
    return;
}
if (new NpgsqlConnectionStringBuilder(database).Database != "reading_practice_tests")
    throw new InvalidOperationException("Only the isolated reading_practice_tests database is allowed.");
await DatabaseChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} Domain/model/PostgreSQL checks.");

await ApiChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} Domain/model/PostgreSQL/API checks.");
