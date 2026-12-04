using System.Text.Json;
using Domain.GrammarPractice;
using Domain.Languages;
using Domain.Pronunciation;
using Domain.Vocabulary;
using Domain.WritingSystems;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

if (args.Length != 1) throw new ArgumentException("Provide the output JSON path. No database is accessed.");
using var db = new ApplicationDbContext(new DbContextOptionsBuilder<ApplicationDbContext>()
    .UseNpgsql("Host=localhost;Database=unused;Username=unused").Options);
var model = db.GetService<IDesignTimeModel>().Model;
IDictionary<string, object?>[] Rows<T>() => model.FindEntityType(typeof(T))!.GetSeedData().ToArray();
var languages = Rows<Language>().ToDictionary(row => (long)row["Id"]!, row => (string)row["Code"]!);
var systems = Rows<WritingSystem>().ToDictionary(row => (long)row["Id"]!, row => (long)row["LanguageId"]!);
var items = Rows<WritingSystemItem>().ToDictionary(row => (long)row["Id"]!);
var rules = Rows<PronunciationRule>().ToDictionary(row => (long)row["Id"]!, row => (long)row["LanguageId"]!);
var export = new
{
    Vocabulary = Rows<VocabularyEntry>().Select(row => new
    {
        Id = (long)row["Id"]!, Language = languages[(long)row["LanguageId"]!],
        Term = (string)row["Term"]!, Reading = row.TryGetValue("Reading", out var reading) ? reading as string : null
    }),
    Readings = Rows<WritingSystemItemReading>().Select(row => new
    {
        Id = (long)row["Id"]!, Language = languages[systems[(long)items[(long)row["WritingSystemItemId"]!]["WritingSystemId"]!]],
        Text = (string)items[(long)row["WritingSystemItemId"]!]["Symbol"]!,
        Transcription = (string)row["Transcription"]!, TranscriptionSystem = (string)row["TranscriptionSystem"]!
    }),
    Examples = Rows<PronunciationExample>().Select(row => new
    {
        Id = (long)row["Id"]!, Language = languages[rules[(long)row["PronunciationRuleId"]!]],
        Text = (string)row["Text"]!, Transcription = (string)row["Transcription"]!
    }),
    Exercises = Rows<GrammarExercise>().Select(row => new
    {
        Id = (long)row["Id"]!, GrammarPointId = (long)row["GrammarPointId"]!, Prompt = (string)row["Prompt"]!,
        Options = (string[])row["Options"]!, CorrectOptionIndex = (int)row["CorrectOptionIndex"]!
    })
};
await File.WriteAllTextAsync(Path.GetFullPath(args[0]), JsonSerializer.Serialize(export, new JsonSerializerOptions(JsonSerializerDefaults.Web)
{
    WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
}));
Console.WriteLine("Exported the EF seed model without connecting to a database.");
