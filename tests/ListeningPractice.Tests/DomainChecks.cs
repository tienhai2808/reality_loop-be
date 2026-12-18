using System.Reflection;
using System.Text.Json;
using Domain.Languages;
using Domain.LearningProfiles;
using Domain.LearningProgress;
using Domain.ListeningPractice;
using Domain.LearningTopics;
using Domain.Vocabulary;

namespace ListeningPractice.Tests;

internal static class DomainChecks
{
    internal static readonly DateTimeOffset Now = new(2026, 12, 8, 8, 0, 0, TimeSpan.FromHours(7));
    internal static Language Language(string code = "de", bool enabled = true) => Domain.Languages.Language.Create(20, code, code, enabled, 0, Now);
    internal static LearningProfile Profile(long id = 10, string code = "de") => LearningProfile.Create(id, 1, code, "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, Now);
    internal static LearningTopic Topic(long id = 30, long languageId = 20, bool published = true) => LearningTopic.Create(id, languageId, "numbers", "Numbers", published, 0, Now);
    internal static VocabularyEntry Entry(int index = 0) => VocabularyEntry.Create(40 + index, 20, "word-" + index, "Term " + index, "reading-" + index, "https://audio.test.invalid/word-" + index + ".mp3", true, index, Now);
    internal static LearningTopicItem Item(int index = 0, LearningTopic? topic = null, VocabularyEntry? entry = null) =>
        LearningTopicItem.Create(60 + index, topic ?? Topic(), entry ?? Entry(index), "Prompt " + index, ["alias-" + index], index, Now);
    internal static ListeningPracticeQuestion[] Questions(int count = 5, LearningTopic? topic = null) => Enumerable.Range(0, count)
        .Select(index => ListeningPracticeQuestion.Create(100 + index, topic ?? Topic(), Item(index, topic), Entry(index), Language(),
            ["wrong-a", "Prompt " + index, "wrong-b", "wrong-c"])).ToArray();
    internal static ListeningPracticeSession Session(long id = 200, LearningProfile? profile = null, int count = 5) =>
        ListeningPracticeSession.Create(id, Guid.NewGuid(), profile ?? Profile(), Topic(), Language(), Questions(count), Now);
    internal static ListeningTopicProgress Progress() => ListeningTopicProgress.Create(300, Profile(), Topic(), Language(), Now);
    internal static void Complete(ListeningPracticeSession session, DateTimeOffset now, int incorrect = 0)
    {
        foreach (var item in session.Items)
            session.Answer(item.Id, item.Position < incorrect ? (item.CorrectOptionIndex + 1) % item.Options.Length : item.CorrectOptionIndex, now);
    }
    private static string State(ListeningPracticeSession session) => JsonSerializer.Serialize(new
    {
        session.Id, session.Status, session.EndedAt, session.ProgressRecordedAt, session.Version, session.UpdatedAt,
        Items = session.Items.Select(item => new { item.Id, item.SelectedOptionIndex, item.AnsweredAt, item.Version, item.UpdatedAt })
    });
    private static string State(ListeningTopicProgress progress) => JsonSerializer.Serialize(progress);

    public static void Run()
    {
        var options = new[] { " wrong ", " Prompt 0 ", "other" };
        var entry = Entry(); var item = Item(); var topic = Topic(); var language = Language();
        var question = ListeningPracticeQuestion.Create(100, topic, item, entry, language, options);
        options[1] = "changed";
        Check.That(question.Options[0] == "wrong" && question.Options[1] == "Prompt 0" && question.CorrectOptionIndex == 1 &&
            question.AudioUrl == entry.AudioUrl && question.Reading == "reading-0", "Question owns normalized written choices and captures audio/reading separately.");
        var written = ListeningPracticeQuestion.Create(101, topic, item, entry, language, ["PROMPT 0", "wrong"]);
        Check.That(written.CorrectOptionIndex == 0 && written.DisplayText == "Prompt 0", "Written answer matching ignores case after NFC normalization.");
        foreach (var invalid in new[] { new[] { "Prompt 0" }, new[] { "Prompt 0", "a", "b", "c", "d" }, new[] { "a", "b" },
            new[] { "reading-0", "alias-0" }, new[] { "Prompt 0", "PROMPT 0" }, new[] { "Prompt 0", " " },
            new[] { "Prompt 0", "a\0" }, new[] { "Prompt 0", new string('x', 201) }, new[] { "Prompt 0", "Café", "Cafe\u0301" } })
            Check.Throws<ArgumentException>(() => ListeningPracticeQuestion.Create(100, topic, item, entry, language, invalid), "Invalid/ambiguous written choices or reading aliases are rejected.");
        Check.Throws<ArgumentException>(() => ListeningPracticeQuestion.Create(100, Topic(31), item, entry, language, ["Prompt 0", "wrong"]), "Topic ownership is enforced.");
        Check.Throws<ArgumentException>(() => ListeningPracticeQuestion.Create(100, topic, item, Entry(1), language, ["Prompt 0", "wrong"]), "Vocabulary ownership is enforced.");
        var otherLanguage = Domain.Languages.Language.Create(21, "ja", "日本語", true, 0, Now);
        Check.Throws<ArgumentException>(() => ListeningPracticeQuestion.Create(100, topic, item, entry, otherLanguage, ["Prompt 0", "wrong"]), "Other language IDs are rejected.");
        Check.Throws<ArgumentException>(() => ListeningPracticeQuestion.Create(100, Topic(published: false), item, entry, language, ["Prompt 0", "wrong"]), "Unpublished topics are rejected.");
        Check.Throws<ArgumentException>(() => ListeningPracticeQuestion.Create(100, topic, item, entry, Language(enabled: false), ["Prompt 0", "wrong"]), "Disabled languages are rejected.");
        foreach (var audio in new string?[] { null, "", " ", "http://audio.test.invalid/a.mp3", "/a.mp3", "https://user:secret@audio.test.invalid/a.mp3", "https://audio.test.invalid/a.mp3#fragment", "https://audio.test.invalid/a b.mp3" })
        {
            if (string.IsNullOrWhiteSpace(audio))
            {
                var missing = VocabularyEntry.Create(40, 20, "word-0", "Term", null, audio, true, 0, Now);
                Check.Throws<ArgumentException>(() => ListeningPracticeQuestion.Create(100, topic, item, missing, language, ["Prompt 0", "wrong"]), "Audio is required even when text has no reading.");
            }
            else Check.Throws<ArgumentException>(() => VocabularyEntry.Create(40, 20, "word-0", "Term", null, audio, true, 0, Now), "Source URL uses the shared HTTPS validator.");
        }
        var noReading = VocabularyEntry.Create(40, 20, "word-0", "Term", null, "https://audio.test.invalid/a.mp3", true, 0, Now);
        Check.That(ListeningPracticeQuestion.Create(100, topic, item, noReading, language, ["Prompt 0", "wrong"]).Reading == null, "A reading/transcription is optional; audio is mandatory.");
        entry.Update("Changed", "changed", "https://audio.test.invalid/replacement.mp3", false, 0, Now.AddMinutes(1));
        Check.That(question.Term == "Term 0" && question.Reading == "reading-0" && question.AudioUrl.EndsWith("word-0.mp3") && question.VocabularyVersion == 1,
            "Changing/unpublishing the source cannot mutate the captured audio, text or revision.");
        Check.Throws<ArgumentException>(() => ListeningPracticeQuestion.Create(100, topic, item, entry, language, ["Prompt 0", "wrong"]), "Unpublished vocabulary cannot issue new questions.");
        var profile = Profile(); var questions = Questions();
        foreach (var count in new[] { 4, 11 }) Check.Throws<ArgumentException>(() => ListeningPracticeSession.Create(200, Guid.NewGuid(), profile, topic, language, Questions(count), Now), "Session question count is bounded.");
        Check.Throws<ArgumentException>(() => ListeningPracticeSession.Create(200, Guid.Empty, profile, topic, language, questions, Now), "A nonempty creation receipt is required.");
        Check.Throws<ArgumentException>(() => ListeningPracticeSession.Create(200, Guid.NewGuid(), Profile(code: "ja"), topic, language, questions, Now), "Profile language must match the topic language.");
        Check.Throws<ArgumentException>(() => ListeningPracticeSession.Create(100, Guid.NewGuid(), profile, topic, language, questions, Now), "Root and item Snowflake IDs must be distinct.");
        Check.Throws<ArgumentException>(() => ListeningPracticeSession.Create(200, Guid.NewGuid(), profile, topic, language, [questions[0], questions[0], questions[2], questions[3], questions[4]], Now), "Duplicate snapshots are rejected.");
        var repeatedSource = ListeningPracticeQuestion.Create(150, topic, Item(), Entry(), language, ["Prompt 0", "wrong"]);
        Check.Throws<ArgumentException>(() => ListeningPracticeSession.Create(200, Guid.NewGuid(), profile, topic, language, [questions[0], repeatedSource, questions[2], questions[3], questions[4]], Now), "Distinct item IDs cannot duplicate one catalog item.");
        Check.Throws<ArgumentException>(() => ListeningPracticeSession.Create(200, Guid.NewGuid(), profile, topic, language, questions, Now.AddTicks(-1)), "Session cannot predate its sources.");
        topic.Update("New topic", true, 0, Now.AddMinutes(1));
        Check.Throws<ArgumentException>(() => ListeningPracticeSession.Create(200, Guid.NewGuid(), profile, topic, language, questions, Now.AddMinutes(1)), "A session rejects mixed topic editions.");
        var session = Session();
        Check.That(session.Status == ListeningPracticeSessionStatus.InProgress && session.Version == 1 && session.TopicVersion == 1 &&
            session.AnsweredCount == 0 && session.CorrectCount == 0 && session.TargetLanguage == "de" && session.ExplanationLanguage == "vi" &&
            session.CreatedAt.Offset == TimeSpan.Zero && session.Items.All(row => row.Version == 1 && row.CreatedAt.Offset == TimeSpan.Zero), "Initial session, snapshots and UTC timestamps follow conventions.");
        var returned = session.Items.First().Options; returned[1] = "tampered";
        Check.That(session.Items.First().Options[1] == "Prompt 0", "Persisted snapshots expose defensive copies.");
        var before = State(session);
        Check.Throws<ArgumentOutOfRangeException>(() => session.Answer(100, 4, Now), "Invalid option indices are rejected.");
        Check.Throws<ArgumentException>(() => session.Answer(999, 0, Now), "Unknown question IDs are rejected.");
        Check.Throws<ArgumentException>(() => session.Answer(100, 0, Now.AddTicks(-1)), "Answer timestamps cannot move backward.");
        Check.That(before == State(session), "Rejected answers leave the complete aggregate unchanged.");
        session.Answer(100, 0, Now.AddMinutes(1));
        before = State(session);
        session.Answer(100, 0, Now.AddMinutes(2));
        Check.That(State(session) == before, "Identical answer retries do not change timestamps or versions.");
        Check.Throws<InvalidOperationException>(() => session.Answer(100, 1, Now.AddMinutes(2)), "A recorded answer cannot be replaced.");
        foreach (var next in session.Items.Skip(1)) session.Answer(next.Id, next.CorrectOptionIndex, Now.AddMinutes(2));
        Check.That(session.Status == ListeningPracticeSessionStatus.Completed && session.AnsweredCount == 5 && session.CorrectCount == 4 &&
            session.Version == 6 && session.EndedAt == Now.AddMinutes(2) && session.Items.All(row => row.Version == 2), "The final answer completes the session once.");
        Check.Throws<InvalidOperationException>(() => session.Abandon(Now.AddMinutes(3)), "Completed sessions cannot be abandoned.");
        var progress = Progress();
        Check.That(progress.CompletedSessionCount == 0 && progress.LastPracticedAt is null && progress.Version == 1 && progress.CreatedAt.Offset == TimeSpan.Zero, "Progress begins with no counted sessions.");
        Check.That(progress.RecordCompletedSession(session, Now.AddMinutes(3)) && progress.CompletedSessionCount == 1 && progress.AnsweredQuestionCount == 5 &&
            progress.CorrectAnswerCount == 4 && progress.IncorrectAnswerCount == 1 && progress.LastPracticedAt == session.EndedAt &&
            session.ProgressRecordedAt == Now.AddMinutes(3) && session.Version == 7 && progress.Version == 2, "Recording updates both the summary and the durable session receipt.");
        before = State(progress); var recorded = State(session);
        Check.That(!progress.RecordCompletedSession(session, Now.AddMinutes(4)) && State(progress) == before && State(session) == recorded, "Progress retry is an unchanged no-op.");
        var newer = Session(201, count: 10); Complete(newer, Now.AddMinutes(5), incorrect: 2);
        progress.RecordCompletedSession(newer, Now.AddMinutes(6));
        var older = Session(202); Complete(older, Now.AddMinutes(4)); progress.RecordCompletedSession(older, Now.AddMinutes(7));
        Check.That(progress.CompletedSessionCount == 3 && progress.AnsweredQuestionCount == 20 && progress.CorrectAnswerCount == 17 && progress.LastPracticedAt == Now.AddMinutes(5), "Late arrivals count once without regressing the last practice time.");
        before = State(progress);
        Check.That(!progress.RecordCompletedSession(session, Now.AddMinutes(8)) && before == State(progress), "Retrying any older recorded session cannot count it again.");
        Check.Throws<ArgumentException>(() => progress.RecordCompletedSession(session, Now), "Progress retries still reject backdated events.");
        var abandoned = Session(203); abandoned.Answer(100, 1, Now); abandoned.Abandon(Now.AddMinutes(1));
        before = State(abandoned); abandoned.Abandon(Now.AddMinutes(2));
        Check.That(State(abandoned) == before, "Repeated abandon is idempotent.");
        Check.Throws<InvalidOperationException>(() => abandoned.Answer(101, 1, Now.AddMinutes(2)), "Abandoned sessions reject new answers.");
        Check.Throws<InvalidOperationException>(() => Progress().RecordCompletedSession(abandoned, Now.AddMinutes(2)), "Abandoned answers do not contribute to completed-session statistics.");
        Check.Throws<InvalidOperationException>(() => Progress().RecordCompletedSession(Session(), Now), "Incomplete sessions cannot contribute to progress.");
        var otherProfile = Session(204, Profile(11)); Complete(otherProfile, Now);
        Check.Throws<ArgumentException>(() => Progress().RecordCompletedSession(otherProfile, Now), "A different profile cannot contribute to another profile's summary.");
        foreach (var owner in new[] { "root", "item" })
        {
            var current = Session();
            if (owner == "root") typeof(ListeningPracticeSession).GetProperty("Version")!.SetValue(current, long.MaxValue);
            else typeof(ListeningPracticeSessionItem).GetProperty("Version")!.SetValue(current.Items.First(), long.MaxValue);
            before = State(current);
            Check.Throws<OverflowException>(() => current.Answer(100, 1, Now), "Version overflow is checked before mutation.");
            Check.That(before == State(current), "Root/item overflow cannot partially record an answer.");
        }
        foreach (var property in new[] { "Version", "CompletedSessionCount", "AnsweredQuestionCount" })
        {
            var current = Progress(); var completed = Session(); Complete(completed, Now);
            typeof(ListeningTopicProgress).GetProperty(property)!.SetValue(current, long.MaxValue);
            before = State(current); recorded = State(completed);
            Check.Throws<OverflowException>(() => current.RecordCompletedSession(completed, Now), "Progress version/counter overflow is checked.");
            Check.That(State(current) == before && State(completed) == recorded, "Progress overflow preserves both aggregates.");
        }
        var rootOverflow = Session(); Complete(rootOverflow, Now);
        typeof(ListeningPracticeSession).GetProperty("Version")!.SetValue(rootOverflow, long.MaxValue);
        var pending = Progress(); before = State(pending); recorded = State(rootOverflow);
        Check.Throws<OverflowException>(() => pending.RecordCompletedSession(rootOverflow, Now), "Receipt version overflow is checked.");
        Check.That(before == State(pending) && recorded == State(rootOverflow), "Receipt overflow preserves both aggregates.");
        var partial = Session();
        ((List<ListeningPracticeSessionItem>)typeof(ListeningPracticeSession).GetField("_items", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(partial)!).RemoveAt(0);
        Check.Throws<InvalidOperationException>(() => partial.Answer(101, 1, Now), "Partially loaded navigations cannot answer or finish a session.");
        Check.Throws<InvalidOperationException>(() => { _ = partial.AnsweredCount; }, "Partial collections cannot report misleading counts.");
        foreach (var type in new[] { typeof(ListeningPracticeSession), typeof(ListeningPracticeSessionItem), typeof(ListeningTopicProgress) })
            Check.That(type.GetConstructors().Length == 0 && type.GetProperties().All(property => property.SetMethod is null || !property.SetMethod.IsPublic), "Entities use controlled creation and mutation.");
    }
}
