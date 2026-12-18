using Domain.GrammarPractice;
using Domain.LearningProfiles;
using Domain.LearningProgress;
using Domain.LearningTopicPractice;
using Domain.ListeningPractice;
using Domain.Users;
using Domain.VocabularyLearning;
using Domain.WritingSystemPractice;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Today.Tests;

internal sealed class Fixture
{
    private long _next = 97000000000;
    private long Next() => _next++;
    public long ListeningId { get; private set; }
    public long TopicId { get; private set; }
    public long WritingId { get; private set; }
    public long MixedGrammarId { get; private set; }
    public long GrammarId { get; private set; }
    public long OlderId { get; private set; }
    public long HiddenWordId { get; private set; }

    public async Task Seed(ApplicationDbContext db, DateTimeOffset now)
    {
        var earlier = now.AddHours(-3);
        db.Users.AddRange(User.Create(7000, "today-a@test.invalid", "A", "Test", null, earlier),
            User.Create(8000, "today-b@test.invalid", "B", "Test", null, earlier));
        db.Languages.Add(Domain.Languages.Language.Create(7600, "fr", "Français", true, 99, earlier));
        var ja = LearningProfile.Create(7001, 7000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, earlier);
        var de = LearningProfile.Create(7002, 7000, "de", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Work, null, earlier);
        var other = LearningProfile.Create(8001, 8000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, earlier);
        db.LearningProfiles.AddRange(ja, de, other,
            LearningProfile.Create(7003, 7000, "fr", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Travel, null, earlier),
            LearningProfile.Create(7004, 7000, "es", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Travel, null, earlier));
        await db.SaveChangesAsync();
        // Test URLs only. Today itself never initializes media or makes HTTP/storage calls.
        await db.VocabularyEntries.ExecuteUpdateAsync(set => set.SetProperty(row => row.AudioUrl, row => "https://audio.test.invalid/" + row.Id + ".mp3"));
        var languages = await db.Languages.AsNoTracking().ToDictionaryAsync(row => row.Code);
        var words = await db.VocabularyEntries.AsNoTracking().ToDictionaryAsync(row => row.Id);
        var senses = await db.VocabularySenses.AsNoTracking().OrderBy(row => row.Id).ToArrayAsync();
        var japanese = senses.Where(sense => words[sense.VocabularyEntryId].LanguageId == languages["ja"].Id).GroupBy(sense => sense.VocabularyEntryId).Select(group => group.First()).Take(6).ToArray();
        for (var index = 0; index < japanese.Length; index++)
        {
            var at = index == 1 ? now : now.AddHours(-2);
            var card = VocabularyLearningProgress.Create(Next(), ja, japanese[index], words[japanese[index].VocabularyEntryId], languages["ja"], at);
            if (index is 2 or 3 or 4)
            {
                var rating = index == 4 ? VocabularyReviewRating.Again : VocabularyReviewRating.Good;
                var minutes = index == 3 ? 180 : index == 4 ? 10 : 120;
                var state = index == 4 ? VocabularyLearningStatus.Learning : VocabularyLearningStatus.Reviewing;
                db.VocabularyReviews.Add(card.RecordReview(Next(), Guid.NewGuid(), rating, new VocabularyReviewSchedule(state, minutes, "simple-v1"), at));
            }
            db.VocabularyLearningProgress.Add(card);
            if (index == 5) HiddenWordId = japanese[index].VocabularyEntryId;
        }
        var germanSense = senses.First(sense => words[sense.VocabularyEntryId].LanguageId == languages["de"].Id);
        db.VocabularyLearningProgress.Add(VocabularyLearningProgress.Create(Next(), de, germanSense, words[germanSense.VocabularyEntryId], languages["de"], earlier));
        db.VocabularyLearningProgress.Add(VocabularyLearningProgress.Create(Next(), other, japanese[0], words[japanese[0].VocabularyEntryId], languages["ja"], earlier));

        var system = await db.WritingSystems.AsNoTracking().Where(row => row.LanguageId == languages["ja"].Id && row.IsPublished).OrderBy(row => row.SortOrder).FirstAsync();
        var letters = await db.WritingSystemItems.AsNoTracking().Where(row => row.WritingSystemId == system.Id).OrderBy(row => row.Id).Take(5).ToArrayAsync();
        var letterIds = letters.Select(row => row.Id).ToArray();
        var readings = await db.WritingSystemItemReadings.AsNoTracking().Where(row => letterIds.Contains(row.WritingSystemItemId)).ToArrayAsync();
        WritingSystemPracticeSession Writing(DateTimeOffset at)
        {
            var questions = letters.Select(letter =>
            {
                var accepted = readings.Where(reading => reading.WritingSystemItemId == letter.Id).ToArray();
                return WritingSystemPracticeQuestion.Create(Next(), letter, accepted[0], accepted, ["test-wrong", accepted[0].Transcription]);
            }).ToArray();
            return WritingSystemPracticeSession.Create(Next(), ja, system, languages["ja"], questions, at);
        }
        var writing = Writing(now.AddMinutes(-90)); writing.Answer(writing.Items.First().Id, 0, now.AddMinutes(-89));
        WritingId = writing.Id; db.WritingSystemPracticeSessions.Add(writing);
        for (var index = 0; index < 2; index++)
        {
            var progress = WritingSystemItemProgress.Create(Next(), ja, letters[index], system, languages["ja"], earlier);
            if (index == 1) progress.MarkCompleted(now.AddHours(-1));
            db.WritingSystemItemProgress.Add(progress);
        }

        var points = await db.GrammarPoints.AsNoTracking().Where(row => row.LanguageId == languages["ja"].Id && row.IsPublished).OrderBy(row => row.Id).ToArrayAsync();
        var point = points[0];
        var exercises = await db.GrammarExercises.AsNoTracking().Where(row => row.GrammarPointId == point.Id && row.IsPublished).OrderBy(row => row.Id).Take(5).ToArrayAsync();
        var exerciseIds = exercises.Select(row => row.Id).ToArray();
        var translations = await db.GrammarExerciseTranslations.AsNoTracking().Where(row => exerciseIds.Contains(row.GrammarExerciseId) && row.Locale == "vi").ToArrayAsync();
        GrammarPracticeSession Grammar(DateTimeOffset at, bool mixed = false)
        {
            var questions = exercises.Select(exercise => GrammarPracticeQuestion.Create(Next(), exercise,
                translations.Single(row => row.GrammarExerciseId == exercise.Id), point, languages["ja"], Enumerable.Range(0, exercise.Options.Length).ToArray())).ToArray();
            return GrammarPracticeSession.Create(Next(), ja, languages["ja"], questions, at, mixed ? null : point);
        }
        var grammar = Grammar(now.AddMinutes(-70));
        foreach (var item in grammar.Items.Take(2)) grammar.Answer(item.Id, 0, now.AddMinutes(-68));
        GrammarId = grammar.Id; db.GrammarPracticeSessions.Add(grammar);
        var mixed = Grammar(now.AddMinutes(-50), true); MixedGrammarId = mixed.Id; db.GrammarPracticeSessions.Add(mixed);
        var abandoned = Grammar(now.AddMinutes(-10)); abandoned.Abandon(now.AddMinutes(-9)); db.GrammarPracticeSessions.Add(abandoned);
        for (var index = 0; index < 2; index++)
        {
            var progress = GrammarPointProgress.Create(Next(), ja, points[index], languages["ja"], earlier);
            if (index == 1) progress.MarkCompleted(now.AddHours(-1));
            db.GrammarPointProgress.Add(progress);
        }
        var topics = await db.LearningTopics.AsNoTracking().ToArrayAsync();
        var topicItems = await db.LearningTopicItems.AsNoTracking().ToArrayAsync();
        var numbers = topics.Single(row => row.LanguageId == languages["ja"].Id && row.Code == "numbers");
        LearningTopicPracticeSession Topic(LearningProfile profile, DateTimeOffset at)
        {
            var questions = topicItems.Where(row => row.LearningTopicId == numbers.Id).Take(5).Select(item => LearningTopicPracticeQuestion.Create(
                Next(), numbers, item, words[item.VocabularyEntryId], languages["ja"], ["test-wrong", words[item.VocabularyEntryId].Reading ?? words[item.VocabularyEntryId].Term])).ToArray();
            return LearningTopicPracticeSession.Create(Next(), Guid.NewGuid(), profile, numbers, languages["ja"], questions, at);
        }
        var topic = Topic(ja, now.AddMinutes(-30));
        foreach (var item in topic.Items.Take(3)) topic.Answer(item.Id, 0, now.AddMinutes(-29));
        TopicId = topic.Id; db.LearningTopicPracticeSessions.Add(topic);
        var older = Topic(ja, now.AddMinutes(-110)); OlderId = older.Id; db.LearningTopicPracticeSessions.Add(older);
        var completed = Topic(ja, now.AddMinutes(-5));
        foreach (var item in completed.Items) completed.Answer(item.Id, item.Position == 0 ? 0 : 1, now.AddMinutes(-4));
        var topicProgress = LearningTopicProgress.Create(Next(), ja, numbers, languages["ja"], earlier);
        topicProgress.RecordCompletedSession(completed, now.AddMinutes(-4));
        db.LearningTopicProgress.Add(topicProgress); db.LearningTopicPracticeSessions.Add(completed);
        db.LearningTopicPracticeSessions.Add(Topic(other, now.AddMinutes(-1)));
        ListeningPracticeSession Listening(LearningProfile profile, DateTimeOffset at)
        {
            var language = languages[profile.TargetLanguage];
            var selected = topics.Single(row => row.LanguageId == language.Id && row.Code == "calendar");
            var questions = topicItems.Where(row => row.LearningTopicId == selected.Id).Take(5).Select(item => ListeningPracticeQuestion.Create(
                Next(), selected, item, words[item.VocabularyEntryId], language, ["test-wrong", item.DisplayText])).ToArray();
            db.ListeningTopicProgress.Add(ListeningTopicProgress.Create(Next(), profile, selected, language, earlier));
            return ListeningPracticeSession.Create(Next(), Guid.NewGuid(), profile, selected, language, questions, at);
        }
        var listening = Listening(ja, now.AddMinutes(-20));
        foreach (var item in listening.Items.Take(4)) listening.Answer(item.Id, 0, now.AddMinutes(-19));
        ListeningId = listening.Id; db.ListeningPracticeSessions.Add(listening);
        db.ListeningPracticeSessions.Add(Listening(de, now.AddMinutes(-1)));
        await db.SaveChangesAsync();
        await db.VocabularyEntries.Where(word => word.Id == HiddenWordId).ExecuteUpdateAsync(set => set.SetProperty(word => word.IsPublished, false));
        db.ChangeTracker.Clear();
    }
}
