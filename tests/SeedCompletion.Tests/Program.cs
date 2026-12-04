using LearningTopics.Tests;
using Npgsql;

CompletionChecks.RunModel();
Console.WriteLine($"Passed {Check.Count} model/content/audio checks.");
var database = Environment.GetEnvironmentVariable("SEED_COMPLETION_TEST_DATABASE");
if (database is null)
{
    Console.WriteLine("Database checks require an EMPTY isolated seed_completion_tests database.");
    return;
}
if (new NpgsqlConnectionStringBuilder(database).Database != "seed_completion_tests")
    throw new InvalidOperationException("Only the isolated seed_completion_tests database is allowed.");
await CompletionChecks.RunDatabaseAsync(database);
await CompletionChecks.RunApiAsync(database);
Console.WriteLine($"Passed {Check.Count} model/content/audio/PostgreSQL/HTTP checks.");
