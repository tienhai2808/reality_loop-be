using LearningTopics.Tests;
using Npgsql;

DomainChecks.Run();
Console.WriteLine($"Passed {Check.Count} Domain checks.");
var database = Environment.GetEnvironmentVariable("LEARNING_TOPICS_TEST_DATABASE");
if (database is null)
{
    Console.WriteLine("DB checks require an empty isolated database named learning_topics_tests.");
    return;
}
if (new NpgsqlConnectionStringBuilder(database).Database != "learning_topics_tests")
    throw new InvalidOperationException("Only the isolated learning_topics_tests database is allowed.");
await DatabaseChecks.RunAsync(database);
await TimeAndCalendarChecks.RunDatabaseAsync(database);
await TimeAndCalendarChecks.RunApiAsync(database);
await ApiChecks.RunAsync(database);
Console.WriteLine($"Passed {Check.Count} Domain/EF/PostgreSQL/HTTP checks.");
