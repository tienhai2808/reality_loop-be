using LearningLessons.Tests;
using Npgsql;

DomainChecks.Run();
ModelChecks.Run();
Console.WriteLine($"Passed {Check.Count} Domain/model checks.");
var database = Environment.GetEnvironmentVariable("LESSON_TEST_DATABASE");
if (database is null) { Console.WriteLine("PostgreSQL checks require an EMPTY isolated lesson_tests database."); return; }
if (new NpgsqlConnectionStringBuilder(database).Database != "lesson_tests") throw new InvalidOperationException("Only isolated lesson_tests is allowed.");
await DatabaseChecks.Run(database);
Console.WriteLine($"Passed {Check.Count} Domain/model/PostgreSQL checks.");

await ApiChecks.Run(database);
Console.WriteLine($"Passed {Check.Count} Domain/model/PostgreSQL/API checks.");
