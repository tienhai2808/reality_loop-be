using GrammarProgress.Tests;
using Npgsql;

DomainChecks.Run();
Console.WriteLine($"Passed {Check.Count} Domain checks.");
var database = Environment.GetEnvironmentVariable("GRAMMAR_PROGRESS_TEST_DATABASE");
if (database is null)
{
    Console.WriteLine("PostgreSQL checks require an empty isolated database named grammar_progress_tests.");
    return;
}
if (new NpgsqlConnectionStringBuilder(database).Database != "grammar_progress_tests")
    throw new InvalidOperationException("Only an isolated database named grammar_progress_tests is allowed.");
await DatabaseChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} Domain/EF/PostgreSQL checks.");
await ApiChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} Domain/EF/PostgreSQL/HTTP checks.");
