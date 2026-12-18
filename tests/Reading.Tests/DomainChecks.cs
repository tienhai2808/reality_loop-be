using System.Reflection;
using System.Text.Json;
using Domain.Reading;

namespace Reading.Tests;

internal static class DomainChecks
{
    internal static readonly DateTimeOffset Now = new(2026, 12, 18, 9, 0, 0, TimeSpan.FromHours(7));
    internal static ReadingPassage Passage(long id = 10) => ReadingPassage.Create(id, 1, "intro", "Introduction", "Mika lives in Berlin.", true, 0, Now);
    internal static ReadingQuestion Question(ReadingPassage? passage = null) => ReadingQuestion.Create(20, passage ?? Passage(), "city", "Where does Mika live?", ["Berlin", "Paris"], 0, true, 0, Now);
    private static string State(object value) => JsonSerializer.Serialize(value, value.GetType());

    internal static void Run()
    {
        var passage = ReadingPassage.Create(10, 1, " INTRO ", " Cafe\u0301 ", " A paragraph.\nA second line. ", true, 1, Now);
        Check.That(passage.Code == "intro" && passage.Title == "Café" && passage.Body == "A paragraph.\nA second line." && passage.Version == 1 &&
            passage.CreatedAt.Offset == TimeSpan.Zero, "Content trims/normalizes NFC and retains meaningful line breaks with UTC versioned identity.");
        var translation = ReadingPassageTranslation.Create(11, passage, " EN-US ", " Title ", " Body ", "  ", Now);
        Check.That(translation.Locale == "en-us" && translation.Notes == null && translation.PassageVersion == 1, "Translation captures its source revision and normalized locale.");
        foreach (var code in new[] { "", " ", "1bad", "bad_code", "a/b", new string('a', 65) })
            Check.Throws<ArgumentException>(() => ReadingPassage.Create(10, 1, code, "T", "B", true, 0, Now), "Invalid stable content code rejected.");
        foreach (var text in new[] { "", " ", "a\0b", new string('x', 201) })
            Check.Throws<ArgumentException>(() => ReadingPassage.Create(10, 1, "intro", text, "B", true, 0, Now), "Invalid title rejected.");
        foreach (var text in new[] { "", "\t", "a\0b", new string('x', 12001) })
            Check.Throws<ArgumentException>(() => ReadingPassage.Create(10, 1, "intro", "T", text, true, 0, Now), "Invalid passage body rejected.");
        foreach (var locale in new[] { "", "x", "en_US", "en--us", new string('a', 36) })
            Check.Throws<ArgumentException>(() => ReadingPassageTranslation.Create(11, passage, locale, "T", "B", null, Now), "Invalid locale rejected.");
        Check.Throws<ArgumentOutOfRangeException>(() => ReadingPassage.Create(0, 1, "p", "T", "B", false, 0, Now), "Passage ID must be positive.");
        Check.Throws<ArgumentOutOfRangeException>(() => ReadingPassage.Create(1, 0, "p", "T", "B", false, 0, Now), "Language ID must be positive.");
        Check.Throws<ArgumentOutOfRangeException>(() => ReadingPassage.Create(1, 1, "p", "T", "B", false, -1, Now), "Sort order must be nonnegative.");
        Check.Throws<ArgumentException>(() => ReadingPassageTranslation.Create(11, passage, "vi", "T", "B", new string('x', 2001), Now), "Notes length is bounded.");
        Check.Throws<ArgumentException>(() => ReadingPassageTranslation.Create(11, passage, "vi", "T", "B", null, Now.AddTicks(-1)), "Translation cannot predate its source.");

        var source = Passage();
        var originalOptions = new[] { " Berlin ", "Paris" };
        var question = ReadingQuestion.Create(20, source, " CITY ", " Where? ", originalOptions, 0, true, 2, Now);
        originalOptions[0] = "tampered"; var returned = question.Options; returned[0] = "tampered";
        Check.That(question.Code == "city" && question.Options[0] == "Berlin" && question.PassageVersion == 1 && question.Prompt == "Where?", "Question snapshots defensive, normalized choice arrays and the passage revision.");
        foreach (var choices in new[] { Array.Empty<string>(), new[] { "a" }, new[] { "a", "b", "c", "d", "e" }, new[] { "a", "a" },
            new[] { "Café", "Cafe\u0301" }, new[] { "a", " " }, new[] { "a", "x\0y" }, new[] { "a", new string('x', 251) } })
            Check.Throws<ArgumentException>(() => ReadingQuestion.Create(20, source, "q", "Prompt", choices, 0, true, 0, Now), "Missing/invalid/duplicated normalized options rejected.");
        var caseQuestion = ReadingQuestion.Create(20, source, "case", "Choose a form.", ["sie", "Sie"], 1, true, 0, Now);
        Check.That(caseQuestion.CorrectOptionIndex == 1, "Written case can distinguish German options, matching grammar catalog conventions.");
        foreach (var index in new[] { -1, 2 })
            Check.Throws<ArgumentOutOfRangeException>(() => ReadingQuestion.Create(20, source, "q", "Prompt", ["a", "b"], index, true, 0, Now), "Correct index must address a real choice.");
        Check.Throws<ArgumentException>(() => ReadingQuestion.Create(20, source, "q", " ", ["a", "b"], 0, true, 0, Now), "Question prompt is required.");
        Check.Throws<ArgumentException>(() => ReadingQuestion.Create(20, source, "q", "Prompt", ["a", "b"], 0, true, 0, Now.AddTicks(-1)), "Question cannot predate source.");
        var localizedOptions = new[] { "Béc-lin", "Pa-ri" };
        var localized = ReadingQuestionTranslation.Create(21, question, " VI ", " Ở đâu? ", localizedOptions, " Bài đọc nói Berlin. ", Now);
        localizedOptions[0] = "changed"; returned = localized.Options; returned[0] = "changed";
        Check.That(localized.Locale == "vi" && localized.Options[0] == "Béc-lin" && localized.QuestionVersion == 1, "Localized options retain aligned indices and defensive copies.");
        Check.Throws<ArgumentException>(() => ReadingQuestionTranslation.Create(21, question, "en", "Where?", ["a", "b", "c"], "Explanation", Now), "A translation must match the canonical option count.");
        Check.Throws<ArgumentException>(() => ReadingQuestionTranslation.Create(21, question, "en", "Where?", ["a", "b"], " ", Now), "Localized explanation is required.");
        Check.Throws<ArgumentException>(() => ReadingQuestionTranslation.Create(21, question, "en", "Where?", ["a", "b"], new string('x', 4001), Now), "Localized explanation length is bounded.");
        Check.Throws<ArgumentException>(() => ReadingQuestionTranslation.Create(21, question, "en", "Where?", ["a", "b"], "Explanation", Now.AddTicks(-1)), "Localized question cannot predate source.");

        var snapshot = State(question);
        Check.Throws<ArgumentException>(() => question.Update(Passage(99), "Changed", ["a", "b"], 0, false, 0, Now), "A question cannot move to another passage.");
        Check.Throws<ArgumentException>(() => question.Update(source, "Changed", ["a", "a"], 0, false, 0, Now), "Invalid option edits are rejected before mutation.");
        Check.That(State(question) == snapshot, "Rejected source/choice updates preserve all fields.");
        source.Update("New title", "Mika lives in Paris.", true, 0, Now.AddMinutes(1));
        Check.That(question.PassageVersion < source.Version && translation.PassageVersion == 1, "Source edits leave dependent content explicitly stale until refreshed.");
        question.Update(source, "Where now?", ["Berlin", "Paris", "Hanoi"], 1, true, 3, Now.AddMinutes(1));
        Check.That(question.PassageVersion == source.Version && question.Version == 2 && localized.QuestionVersion == 1,
            "Refreshing a question captures the new passage revision and invalidates old translated choices by revision.");
        snapshot = State(localized);
        Check.Throws<ArgumentException>(() => localized.Update(question, "Where?", ["a", "b"], "E", Now.AddMinutes(1)), "Changing option count requires matching translated choices.");
        Check.That(snapshot == State(localized), "Rejected translation update leaves both revisions/content unchanged.");
        localized.Update(question, "Ở đâu?", ["Berlin", "Paris", "Hà Nội"], "Giờ là Paris.", Now.AddMinutes(2));
        Check.That(localized.Version == 2 && localized.QuestionVersion == question.Version && localized.Options.Length == 3 && localized.Locale == "vi", "Translation refresh preserves identity/locale and tracks the new question.");
        translation.Update(source, "Mới", "Mika sống tại Paris.", " Ghi chú ", Now.AddMinutes(2));
        Check.That(translation.PassageVersion == source.Version && translation.Version == 2 && translation.Notes == "Ghi chú", "Passage translation refresh follows its source revision.");
        foreach (var entity in new object[] { source, translation, question, localized })
        {
            var before = State(entity);
            Check.Throws<ArgumentException>(() => Update(entity, source, question, Now), "Every content entity rejects backdating.");
            Check.That(before == State(entity), "Backdated edits are atomic.");
            entity.GetType().GetProperty("Version")!.SetValue(entity, long.MaxValue);
            before = State(entity);
            Check.Throws<OverflowException>(() => Update(entity, source, question, Now.AddMinutes(3)), "Every content version increment checks overflow.");
            Check.That(before == State(entity), "Overflow does not partially mutate content or source revision.");
            Check.That(entity.GetType().GetConstructors().Length == 0 && entity.GetType().GetProperties().All(property => property.SetMethod?.IsPublic != true), "Entities expose controlled creation/mutation.");
        }
        Check.Throws<ArgumentException>(() => localized.Update(ReadingQuestion.Create(99, Passage(), "other", "Q", ["a", "b"], 0, true, 0, Now), "Q", ["a", "b"], "E", Now.AddMinutes(4)), "A localized question cannot move to another source question.");
        Check.Throws<ArgumentException>(() => translation.Update(Passage(99), "T", "B", null, Now.AddMinutes(4)), "A passage translation cannot move to another parent.");
    }

    private static void Update(object entity, ReadingPassage passage, ReadingQuestion question, DateTimeOffset at)
    {
        switch (entity)
        {
            case ReadingPassage row: row.Update("T", "B", false, 0, at); break;
            case ReadingPassageTranslation row: row.Update(passage, "T", "B", null, at); break;
            case ReadingQuestion row: row.Update(passage, "Q", ["a", "b"], 0, false, 0, at); break;
            case ReadingQuestionTranslation row: row.Update(question, "Q", ["a", "b", "c"], "E", at); break;
        }
    }
}
