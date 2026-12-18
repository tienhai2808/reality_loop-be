using ListeningPractice.Tests;
using Npgsql;

DomainChecks.Run();
Console.WriteLine($"Passed {Check.Count} Domain checks.");
ModelChecks.Run();
Console.WriteLine($"Passed {Check.Count} Domain/EF model checks.");
var database = Environment.GetEnvironmentVariable("LISTENING_PRACTICE_TEST_DATABASE");
if (database is null)
{
    Console.WriteLine("DB checks require an EMPTY isolated listening_practice_tests database.");
    return;
}
if (new NpgsqlConnectionStringBuilder(database).Database != "listening_practice_tests")
    throw new InvalidOperationException("Only the isolated listening_practice_tests database is allowed.");
await DatabaseChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} Domain/EF/PostgreSQL checks.");

await ApiChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} Domain/EF/PostgreSQL/API checks.");
