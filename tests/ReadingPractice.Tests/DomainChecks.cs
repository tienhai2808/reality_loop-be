using System.Reflection;
using System.Text.Json;
using Domain.Languages;
using Domain.LearningProfiles;
using Domain.LearningProgress;
using Domain.Reading;
using Domain.ReadingPractice;

namespace ReadingPractice.Tests;

internal static class DomainChecks
{
    internal static readonly DateTimeOffset Now = new(2026, 12, 20, 8, 0, 0, TimeSpan.FromHours(7));
    internal static Language Language(string code = "de", bool enabled = true) => Domain.Languages.Language.Create(20, code, code, enabled, 0, Now);
    internal static LearningProfile Profile(long id = 10, string code = "de", string locale = "vi") =>
        LearningProfile.Create(id, 1, code, "vi", locale, ProficiencyLevel.Beginner, LearningGoal.Study, null, Now);
    internal static ReadingPassage Passage(long id = 30, long languageId = 20, bool published = true) =>
        ReadingPassage.Create(id, languageId, "school", "Schule", "Anna lernt Deutsch.\nSie wohnt in Berlin.", published, 0, Now);
    internal static ReadingQuestion Question(int index = 0, ReadingPassage? passage = null, bool published = true) =>
        ReadingQuestion.Create(40 + index, passage ?? Passage(), "question-" + index, "Wo wohnt Anna?", ["Berlin", "Bonn", "Köln"], 0, published, index, Now);
    internal static ReadingQuestionTranslation Translation(ReadingQuestion? question = null, string locale = "vi") =>
        ReadingQuestionTranslation.Create(60, question ?? Question(), locale, "Anna sống ở đâu?", ["Berlin", "Bonn", "Köln"], "Anna sống ở Berlin.", Now);
    internal static ReadingPassageTranslation PassageTranslation(ReadingPassage? passage = null, string locale = "vi") =>
        ReadingPassageTranslation.Create(70, passage ?? Passage(), locale, "Trường học", "Anna học tiếng Đức.\nCô ấy sống ở Berlin.", "Chú ý động từ wohnen.", Now);
    internal static ReadingPracticeQuestion[] Questions(int count = 5, ReadingPassage? passage = null, string locale = "vi") =>
        Enumerable.Range(0, count).Select(index =>
        {
            var source = Question(index, passage);
            return ReadingPracticeQuestion.Create(1000 + index, passage ?? Passage(), source, Translation(source, locale));
        }).ToArray();
    internal static ReadingPracticeSession Session(long id = 2000, int count = 5, LearningProfile? profile = null) =>
        ReadingPracticeSession.Create(id, Guid.NewGuid(), profile ?? Profile(), Passage(), Language(), PassageTranslation(), Questions(count), Now);
    internal static ReadingPassageProgress Progress() => ReadingPassageProgress.Create(3000, Profile(), Passage(), Language(), Now);
    internal static void Complete(ReadingPracticeSession session, DateTimeOffset now, int incorrect = 0)
    {
        foreach (var item in session.Items)
            session.Answer(item.Id, item.Position < incorrect ? (item.CorrectOptionIndex + 1) % item.Options.Length : item.CorrectOptionIndex, now);
    }
    private static string State(ReadingPracticeSession session) => JsonSerializer.Serialize(new
    {
        session.Id, session.Status, session.EndedAt, session.ProgressRecordedAt, session.Version, session.UpdatedAt,
        Items = session.Items.Select(item => new { item.Id, item.SelectedOptionIndex, item.AnsweredAt, item.Version, item.UpdatedAt })
    });
    private static void Set(object entity, string name, object value) => entity.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance)!.SetValue(entity, value);

    internal static void Run()
    {
        var passage = Passage(); var question = Question(); var translation = Translation(question);
        var input = ReadingPracticeQuestion.Create(1000, passage, question, translation);
        Check.That(input.Prompt == translation.Prompt && input.Explanation == translation.Explanation && input.CorrectOptionIndex == question.CorrectOptionIndex &&
            input.QuestionCode == question.Code && input.QuestionVersion == 1 && input.TranslationVersion == 1, "Question input captures the localized edition and canonical answer.");
        var copy = translation.Options; copy[0] = "tampered";
        Check.That(input.Options[0] == "Berlin", "Snapshot input owns an independent array.");
        Check.Throws<NotSupportedException>(() => ((IList<string>)input.Options)[0] = "tampered", "Question options expose a read-only view.");
        Check.Throws<ArgumentException>(() => ReadingPracticeQuestion.Create(1, Passage(31), question, translation), "A question must belong to the passage.");
        Check.Throws<ArgumentException>(() => ReadingPracticeQuestion.Create(1, passage, question, Translation(Question(1))), "A translation must belong to its question.");
        Check.Throws<ArgumentException>(() => ReadingPracticeQuestion.Create(1, Passage(published: false), question, translation), "Hidden passages cannot issue questions.");
        Check.Throws<ArgumentException>(() => ReadingPracticeQuestion.Create(1, passage, Question(published: false), translation), "Hidden questions cannot issue snapshots.");
        Check.Throws<ArgumentOutOfRangeException>(() => ReadingPracticeQuestion.Create(0, passage, question, translation), "Caller supplies a positive item ID.");
        question.Update(passage, "New prompt", ["Berlin", "Bonn"], 1, true, 0, Now.AddMinutes(1));
        Check.Throws<ArgumentException>(() => ReadingPracticeQuestion.Create(1, passage, question, translation), "Stale translation revision is rejected.");
        Check.That(input.Options.Count == 3 && input.CorrectOptionIndex == 0 && input.Prompt == "Anna sống ở đâu?", "Source edits preserve previously captured choices and answer.");
        translation.Update(question, "Mới", ["Berlin", "Bonn"], "Ở Bonn.", Now.AddMinutes(1));
        Set(translation, "QuestionVersion", question.Version - 1);
        Check.Throws<ArgumentException>(() => ReadingPracticeQuestion.Create(1, passage, question, translation), "A stale question translation cannot become a new input.");
        Set(translation, "QuestionVersion", question.Version);
        typeof(ReadingQuestionTranslation).GetField("_options", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(translation, new[] { "a", "b", "c" });
        Check.Throws<ArgumentException>(() => ReadingPracticeQuestion.Create(1, passage, question, translation), "Matching versions also require matching option arity.");
        passage.Update("Neu", "Neuer Text.", true, 0, Now.AddMinutes(2));
        Check.Throws<ArgumentException>(() => ReadingPracticeQuestion.Create(1, passage, question, Translation()), "Stale passage revision is rejected.");

        passage = Passage(); var questions = Questions();
        ReadingPracticeSession Create(ReadingPracticeQuestion[]? items = null, ReadingPassageTranslation? text = null, LearningProfile? profile = null,
            Language? language = null, DateTimeOffset? now = null, long id = 2000, Guid? request = null) =>
            ReadingPracticeSession.Create(id, request ?? Guid.NewGuid(), profile ?? Profile(), passage, language ?? Language(), text, items ?? questions, now ?? Now);
        foreach (var count in new[] { 0, 101 }) Check.Throws<ArgumentException>(() => Create(Questions(count)), "Session count must be 1–100.");
        foreach (var count in new[] { 1, 100 }) Check.That(Create(Questions(count)).QuestionCount == count, "Both question count boundaries are supported.");
        Check.Throws<ArgumentException>(() => Create(request: Guid.Empty), "Creation request ID must be nonempty.");
        Check.Throws<ArgumentOutOfRangeException>(() => Create(id: 0), "Root ID must be positive.");
        Check.Throws<ArgumentException>(() => Create(id: questions[0].Id), "Root and item IDs cannot collide.");
        Check.Throws<ArgumentException>(() => Create([questions[0], questions[0]]), "Duplicate item IDs are rejected.");
        var sameSource = ReadingPracticeQuestion.Create(999, passage, Question(), Translation());
        Check.Throws<ArgumentException>(() => Create([questions[0], sameSource]), "Different item IDs cannot duplicate a source question.");
        Check.Throws<ArgumentException>(() => Create([null!]), "Null questions are rejected.");
        Check.Throws<ArgumentException>(() => Create(Questions(passage: Passage(31))), "Input must share the root passage.");
        Check.Throws<ArgumentException>(() => Create(profile: Profile(code: "ja")), "Target language is validated against the profile.");
        Check.Throws<ArgumentException>(() => Create(language: Language(enabled: false)), "Disabled languages cannot start sessions.");
        Check.Throws<ArgumentException>(() => Create(now: Now.AddTicks(-1)), "Creation cannot precede profile or sources.");
        Check.Throws<ArgumentException>(() => Create(Questions(locale: "fr")), "Question locale must match requested locale or English.");
        Check.Throws<ArgumentException>(() => Create(text: PassageTranslation(locale: "fr")), "Passage translation locale follows the same rule.");
        Check.Throws<ArgumentException>(() => Create(text: PassageTranslation(Passage(31))), "Passage translation ownership is checked.");
        var futureTranslation = PassageTranslation();
        futureTranslation.Update(passage, "Mới", "Đoạn mới.", null, Now.AddMinutes(1));
        Check.Throws<ArgumentException>(() => Create(text: futureTranslation), "Creation cannot predate the passage translation.");
        var futureQuestion = Question();
        futureQuestion.Update(passage, "New", ["a", "b"], 0, true, 0, Now.AddMinutes(1));
        var futureQuestionTranslation = ReadingQuestionTranslation.Create(71, futureQuestion, "vi", "Mới", ["a", "b"], "a", Now.AddMinutes(1));
        Check.Throws<ArgumentException>(() => Create([ReadingPracticeQuestion.Create(1, passage, futureQuestion, futureQuestionTranslation)]), "Creation cannot predate question sources.");
        var staleTranslation = PassageTranslation();
        passage.Update("Neu", "Neuer Text.", true, 0, Now.AddMinutes(1));
        Check.Throws<ArgumentException>(() => Create(text: staleTranslation, now: Now.AddMinutes(1)), "Stale passage translations are rejected.");
        Check.Throws<ArgumentException>(() => Create(now: Now.AddMinutes(1)), "A root cannot combine questions from an old passage edition.");
        passage = Passage();
        var native = Create();
        Check.That(native.Title == passage.Title && native.Body == passage.Body && native.TranslatedBody is null && native.TranslationVersion is null && native.TranslationLocale is null, "Native-only passage snapshot remains usable.");
        var fallback = Create(Questions(locale: "en"), PassageTranslation(locale: "en"));
        Check.That(fallback.ExplanationLanguage == "vi" && fallback.TranslationLocale == "en" && fallback.Items.All(item => item.TranslationLocale == "en"), "English fallback retains actual locales independently of the requested language.");
        var spanish = Domain.Languages.Language.Create(21, "es", "Español", true, 0, Now);
        var spanishPassage = ReadingPassage.Create(31, spanish.Id, "school", "Escuela", "Ana estudia español.", true, 0, Now);
        var spanishQuestion = ReadingQuestion.Create(41, spanishPassage, "who", "¿Quién estudia?", ["Ana", "Juan"], 0, true, 0, Now);
        var spanishText = ReadingQuestionTranslation.Create(61, spanishQuestion, "vi", "Ai học tiếng Tây Ban Nha?", ["Ana", "Juan"], "Ana học tiếng Tây Ban Nha.", Now);
        var spanishSession = ReadingPracticeSession.Create(2000, Guid.NewGuid(), Profile(code: "es"), spanishPassage, spanish, null,
            [ReadingPracticeQuestion.Create(1000, spanishPassage, spanishQuestion, spanishText)], Now);
        Check.That(spanishSession.TargetLanguage == "es" && spanishSession.LanguageId == spanish.Id && spanishSession.QuestionCount == 1, "New languages use the same reading aggregate without language-specific branching.");
        var mixed = Create([Questions(locale: "en")[0], Questions(locale: "vi")[1]]);
        Check.That(mixed.Items.Select(item => item.TranslationLocale).SequenceEqual(new[] { "en", "vi" }), "Each item retains its actual locale when a batch mixes preferred and fallback translations.");
        var otherPassage = Passage(31);
        var foreignPassageSession = ReadingPracticeSession.Create(2000, Guid.NewGuid(), Profile(), otherPassage, Language(), null, Questions(passage: otherPassage), Now);
        Complete(foreignPassageSession, Now);
        Check.Throws<ArgumentException>(() => Progress().RecordCompletedSession(foreignPassageSession, Now), "A completed session cannot contribute to another passage's progress.");
        var session = Session();
        Check.That(session.Version == 1 && session.Status == ReadingPracticeSessionStatus.InProgress && session.AnsweredCount == 0 && session.CorrectCount == 0 &&
            session.CreatedAt.Offset == TimeSpan.Zero && session.TranslatedBody == PassageTranslation().Body && session.Items.All(item => item.Version == 1), "Creation captures complete passage and question state with UTC timestamps.");
        var options = session.Items.First().Options; options[0] = "tampered";
        Check.That(session.Items.First().Options[0] == "Berlin", "Persisted items expose defensive copies.");
        var before = State(session);
        Check.Throws<ArgumentOutOfRangeException>(() => session.Answer(1000, 3, Now), "Index must fit the actual question choices.");
        Check.Throws<ArgumentException>(() => session.Answer(999, 0, Now), "Only items in this session can be answered.");
        Check.Throws<ArgumentException>(() => session.Answer(1000, 0, Now.AddTicks(-1)), "Answer timestamps cannot move backward.");
        Check.That(before == State(session), "Rejected answers leave the complete aggregate unchanged.");
        session.Answer(1000, 0, Now.AddMinutes(1));
        Check.That(session.Version == 2 && session.AnsweredCount == 1 && session.CorrectCount == 1 && session.Items.First().Version == 2, "Root and child versions advance together.");
        before = State(session);
        session.Answer(1000, 0, Now.AddMinutes(2));
        Check.That(before == State(session), "Same-answer retries leave versions and timestamps unchanged.");
        Check.Throws<InvalidOperationException>(() => session.Answer(1000, 1, Now.AddMinutes(2)), "A committed answer is immutable.");
        session.Abandon(Now.AddMinutes(2));
        before = State(session); session.Abandon(Now.AddMinutes(3));
        session.Answer(1000, 0, Now.AddMinutes(3));
        Check.That(before == State(session) && session.AnsweredCount == 1, "Abandon is idempotent and answered-item retries preserve history.");
        Check.Throws<InvalidOperationException>(() => session.Answer(1001, 0, Now.AddMinutes(3)), "Terminal sessions cannot receive new answers.");
        var progress = Progress();
        Check.Throws<InvalidOperationException>(() => progress.RecordCompletedSession(session, Now.AddMinutes(3)), "Abandoned sessions do not contribute to progress.");
        var completed = Session(); Complete(completed, Now.AddMinutes(1), incorrect: 2);
        Check.That(completed.Status == ReadingPracticeSessionStatus.Completed && completed.EndedAt == Now.AddMinutes(1) && completed.Version == 6, "Last answer automatically completes the session.");
        Check.Throws<InvalidOperationException>(() => completed.Abandon(Now.AddMinutes(1)), "Completed sessions cannot be abandoned.");
        Check.That(progress.RecordCompletedSession(completed, Now.AddMinutes(2)) && completed.ProgressRecordedAt.HasValue && completed.Version == 7 &&
            progress.CompletedSessionCount == 1 && progress.AnsweredQuestionCount == 5 && progress.CorrectAnswerCount == 3 && progress.IncorrectAnswerCount == 2,
            "Completed result updates counters and session receipt together in memory.");
        var progressState = JsonSerializer.Serialize(progress); before = State(completed);
        Check.That(!progress.RecordCompletedSession(completed, Now.AddMinutes(3)) && before == State(completed) && progressState == JsonSerializer.Serialize(progress), "Receipt prevents replay from incrementing counters.");
        var earlier = Session(2001); Complete(earlier, Now);
        Check.That(progress.RecordCompletedSession(earlier, Now.AddMinutes(4)) && progress.LastPracticedAt == Now.AddMinutes(1), "Delayed recording does not move last practice backward.");
        var foreign = Session(2002, profile: Profile(11)); Complete(foreign, Now);
        Check.Throws<ArgumentException>(() => progress.RecordCompletedSession(foreign, Now.AddMinutes(4)), "Progress ownership includes the learning profile.");
        var loaded = Session();
        ((List<ReadingPracticeSessionItem>)typeof(ReadingPracticeSession).GetField("_items", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(loaded)!).RemoveAt(0);
        Check.Throws<InvalidOperationException>(() => _ = loaded.CorrectCount, "Partial item loading cannot silently undercount results.");
        Check.Throws<InvalidOperationException>(() => loaded.Answer(1000, 0, Now), "Answer requires a fully loaded aggregate.");
        var overflow = Session(); Set(overflow, "Version", long.MaxValue); before = State(overflow);
        Check.Throws<OverflowException>(() => overflow.Answer(1000, 0, Now), "Root version increments are checked.");
        Check.That(before == State(overflow), "Root overflow does not mutate its child.");
        overflow = Session(); Set(overflow.Items.First(), "Version", long.MaxValue); before = State(overflow);
        Check.Throws<OverflowException>(() => overflow.Answer(1000, 0, Now), "Child version increments are checked.");
        Check.That(before == State(overflow), "Child overflow does not mutate the root.");
        foreach (var field in new[] { "CompletedSessionCount", "AnsweredQuestionCount", "CorrectAnswerCount", "Version" })
        {
            var aggregate = Progress(); var result = Session(); Complete(result, Now);
            Set(aggregate, field, long.MaxValue); var old = JsonSerializer.Serialize(aggregate); before = State(result);
            Check.Throws<OverflowException>(() => aggregate.RecordCompletedSession(result, Now), "Counter and progress version overflow is checked.");
            Check.That(old == JsonSerializer.Serialize(aggregate) && before == State(result), "Overflow leaves both aggregates untouched.");
        }
        var receiptOverflow = Session(); Complete(receiptOverflow, Now); Set(receiptOverflow, "Version", long.MaxValue);
        var emptyProgress = Progress(); before = State(receiptOverflow); progressState = JsonSerializer.Serialize(emptyProgress);
        Check.Throws<OverflowException>(() => emptyProgress.RecordCompletedSession(receiptOverflow, Now), "Receipt version overflow is checked before either aggregate changes.");
        Check.That(before == State(receiptOverflow) && progressState == JsonSerializer.Serialize(emptyProgress), "Receipt overflow is atomic in memory.");
    }
}
