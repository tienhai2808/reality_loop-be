using LearningTopicPractice.Tests;
using Npgsql;

DomainChecks.Run();
Console.WriteLine($"Passed {Check.Count} Domain checks.");
ModelChecks.Run();
Console.WriteLine($"Passed {Check.Count} Domain/EF model checks.");
var database = Environment.GetEnvironmentVariable("LEARNING_TOPIC_PRACTICE_TEST_DATABASE");
if (database is null)
{
    Console.WriteLine("DB checks require an EMPTY isolated learning_topic_practice_tests database.");
    return;
}
if (new NpgsqlConnectionStringBuilder(database).Database != "learning_topic_practice_tests")
    throw new InvalidOperationException("Only the isolated learning_topic_practice_tests database is allowed.");
await DatabaseChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} Domain/EF/PostgreSQL checks.");

await ApiChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} Domain/EF/PostgreSQL/API checks.");
