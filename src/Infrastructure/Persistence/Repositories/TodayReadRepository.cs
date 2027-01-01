using System.Data;
using Application.Common.Interfaces;
using Application.LearningProfiles.Models;
using Application.LearningProgress.Models;
using Application.Today.Models;
using Application.VocabularyLearning.Models;
using Domain.GrammarPractice;
using Domain.LearningProgress;
using Domain.LearningTopicPractice;
using Domain.ListeningPractice;
using Domain.ReadingPractice;
using Domain.VocabularyLearning;
using Domain.WritingSystemPractice;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

internal sealed class TodayReadRepository(ApplicationDbContext db, ILearningLessonReadRepository lessons) : ITodayReadRepository
{
    public async Task<TodayOverviewDto?> GetAsync(long userId, long profileId, int continueLimit, DateTimeOffset asOf, CancellationToken ct)
    {
        // A short snapshot transaction keeps totals, profile preferences and resume candidates coherent.
        // All commands are reads and awaited sequentially on this scoped DbContext.
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, ct);
        var profiles = db.LearningProfiles.AsNoTracking().Where(profile => profile.Id == profileId && profile.UserId == userId);
        var vocabulary =
            from profile in profiles
            join card in db.VocabularyLearningProgress.AsNoTracking() on profile.Id equals card.LearningProfileId
            join sense in db.VocabularySenses.AsNoTracking() on card.VocabularySenseId equals sense.Id
            join entry in db.VocabularyEntries.AsNoTracking() on sense.VocabularyEntryId equals entry.Id
            join language in db.Languages.AsNoTracking() on entry.LanguageId equals language.Id
            where language.Code == profile.TargetLanguage && language.IsEnabled && entry.IsPublished
            group card by profile.Id into cards
            select new { ProfileId = cards.Key, Total = cards.Count(),
                New = cards.Count(card => card.Status == VocabularyLearningStatus.New),
                Learning = cards.Count(card => card.Status == VocabularyLearningStatus.Learning),
                Reviewing = cards.Count(card => card.Status == VocabularyLearningStatus.Reviewing),
                Due = cards.Count(card => card.NextReviewAt <= asOf),
                Next = cards.Min(card => card.NextReviewAt > asOf ? (DateTimeOffset?)card.NextReviewAt : null) };
        var writing =
            from profile in profiles
            join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
            join system in db.WritingSystems.AsNoTracking() on language.Id equals system.LanguageId
            join item in db.WritingSystemItems.AsNoTracking() on system.Id equals item.WritingSystemId
            from progress in db.WritingSystemItemProgress.AsNoTracking()
                .Where(progress => progress.LearningProfileId == profile.Id && progress.WritingSystemItemId == item.Id).DefaultIfEmpty()
            where language.IsEnabled && system.IsPublished
            group progress by profile.Id into items
            select new { ProfileId = items.Key, Total = items.Count(),
                Learning = items.Count(progress => progress != null && progress.Status == WritingSystemItemProgressStatus.Learning),
                Completed = items.Count(progress => progress != null && progress.Status == WritingSystemItemProgressStatus.Completed),
                Last = items.Max(progress => progress == null ? null : (DateTimeOffset?)progress.LastStudiedAt) };
        var grammar =
            from profile in profiles
            join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
            join point in db.GrammarPoints.AsNoTracking() on language.Id equals point.LanguageId
            from progress in db.GrammarPointProgress.AsNoTracking()
                .Where(progress => progress.LearningProfileId == profile.Id && progress.GrammarPointId == point.Id).DefaultIfEmpty()
            where language.IsEnabled && point.IsPublished
            group progress by profile.Id into points
            select new { ProfileId = points.Key, Total = points.Count(),
                Learning = points.Count(progress => progress != null && progress.Status == GrammarPointProgressStatus.Learning),
                Completed = points.Count(progress => progress != null && progress.Status == GrammarPointProgressStatus.Completed),
                Last = points.Max(progress => progress == null ? null : (DateTimeOffset?)progress.LastStudiedAt) };
        var topics =
            from profile in profiles
            join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
            join topic in db.LearningTopics.AsNoTracking() on language.Id equals topic.LanguageId
            from progress in db.LearningTopicProgress.AsNoTracking().Where(progress => progress.LearningProfileId == profile.Id &&
                progress.TargetLanguage == profile.TargetLanguage && progress.LearningTopicId == topic.Id).DefaultIfEmpty()
            where topic.IsPublished || progress != null
            group new { topic, progress } by profile.Id into scope
            select new { ProfileId = scope.Key, Total = scope.Count(),
                Practiced = scope.Count(row => row.progress != null && row.progress.CompletedSessionCount > 0),
                Sessions = scope.Sum(row => row.progress == null ? 0 : row.progress.CompletedSessionCount),
                Answered = scope.Sum(row => row.progress == null ? 0 : row.progress.AnsweredQuestionCount),
                Correct = scope.Sum(row => row.progress == null ? 0 : row.progress.CorrectAnswerCount),
                Last = scope.Max(row => row.progress == null ? null : row.progress.LastPracticedAt) };
        var listening =
            from profile in profiles
            join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
            join topic in db.LearningTopics.AsNoTracking() on language.Id equals topic.LanguageId
            from progress in db.ListeningTopicProgress.AsNoTracking().Where(progress => progress.LearningProfileId == profile.Id &&
                progress.TargetLanguage == profile.TargetLanguage && progress.LearningTopicId == topic.Id).DefaultIfEmpty()
            where topic.IsPublished || progress != null
            group new { topic, progress } by profile.Id into scope
            select new { ProfileId = scope.Key, Total = scope.Count(),
                Practiced = scope.Count(row => row.progress != null && row.progress.CompletedSessionCount > 0),
                Sessions = scope.Sum(row => row.progress == null ? 0 : row.progress.CompletedSessionCount),
                Answered = scope.Sum(row => row.progress == null ? 0 : row.progress.AnsweredQuestionCount),
                Correct = scope.Sum(row => row.progress == null ? 0 : row.progress.CorrectAnswerCount),
                Last = scope.Max(row => row.progress == null ? null : row.progress.LastPracticedAt) };
        var reading =
            from profile in profiles
            join language in db.Languages.AsNoTracking() on profile.TargetLanguage equals language.Code
            join passage in db.ReadingPassages.AsNoTracking() on language.Id equals passage.LanguageId
            from progress in db.ReadingPassageProgress.AsNoTracking().Where(progress => progress.LearningProfileId == profile.Id &&
                progress.TargetLanguage == profile.TargetLanguage && progress.ReadingPassageId == passage.Id).DefaultIfEmpty()
            where passage.IsPublished || progress != null
            group new { passage, progress } by profile.Id into scope
            select new { ProfileId = scope.Key, Total = scope.Count(),
                Practiced = scope.Count(row => row.progress != null && row.progress.CompletedSessionCount > 0),
                Sessions = scope.Sum(row => row.progress == null ? 0 : row.progress.CompletedSessionCount),
                Answered = scope.Sum(row => row.progress == null ? 0 : row.progress.AnsweredQuestionCount),
                Correct = scope.Sum(row => row.progress == null ? 0 : row.progress.CorrectAnswerCount),
                Last = scope.Max(row => row.progress == null ? null : row.progress.LastPracticedAt) };
        var row = await (
            from profile in profiles
            from language in db.Languages.AsNoTracking().Where(language => language.Code == profile.TargetLanguage).DefaultIfEmpty()
            from cards in vocabulary.Where(stats => stats.ProfileId == profile.Id).DefaultIfEmpty()
            from symbols in writing.Where(stats => stats.ProfileId == profile.Id).DefaultIfEmpty()
            from points in grammar.Where(stats => stats.ProfileId == profile.Id).DefaultIfEmpty()
            from topic in topics.Where(stats => stats.ProfileId == profile.Id).DefaultIfEmpty()
            from audio in listening.Where(stats => stats.ProfileId == profile.Id).DefaultIfEmpty()
            from reader in reading.Where(stats => stats.ProfileId == profile.Id).DefaultIfEmpty()
            select new
            {
                Profile = profile, LanguageId = (long?)language.Id, Enabled = (bool?)language.IsEnabled ?? false,
                Vocabulary = new VocabularyLearningSummaryDto(profile.Id.ToString(), (int?)cards.Total ?? 0,
                    (int?)cards.New ?? 0, (int?)cards.Learning ?? 0, (int?)cards.Reviewing ?? 0, (int?)cards.Due ?? 0, cards.Next, asOf),
                Writing = new TodayCatalogProgressDto((int?)symbols.Total ?? 0, (int?)symbols.Learning ?? 0, (int?)symbols.Completed ?? 0, symbols.Last),
                Grammar = new TodayCatalogProgressDto((int?)points.Total ?? 0, (int?)points.Learning ?? 0, (int?)points.Completed ?? 0, points.Last),
                Topics = new LearningTopicProgressSummaryDto(profile.Id.ToString(), profile.TargetLanguage, (int?)topic.Total ?? 0,
                    (int?)topic.Practiced ?? 0, (long?)topic.Sessions ?? 0, (long?)topic.Answered ?? 0, (long?)topic.Correct ?? 0, topic.Last),
                Listening = new ListeningTopicProgressSummaryDto(profile.Id.ToString(), profile.TargetLanguage, (int?)audio.Total ?? 0,
                    (int?)audio.Practiced ?? 0, (long?)audio.Sessions ?? 0, (long?)audio.Answered ?? 0, (long?)audio.Correct ?? 0, audio.Last),
                Reading = new ReadingPassageProgressSummaryDto(profile.Id.ToString(), profile.TargetLanguage, (int?)reader.Total ?? 0,
                    (int?)reader.Practiced ?? 0, (long?)reader.Sessions ?? 0, (long?)reader.Answered ?? 0, (long?)reader.Correct ?? 0, reader.Last)
            }).TagWith("Today/Overview").SingleOrDefaultAsync(ct);
        if (row is null) return null;
        var sessions = await GetContinueAsync(userId, profileId, row.LanguageId ?? 0, row.Profile.TargetLanguage,
            row.Profile.ExplanationLanguage, continueLimit, ct);
        var hasMore = sessions.Count > continueLimit;
        if (hasMore) sessions.RemoveAt(sessions.Count - 1);
        var nextLesson = await lessons.GetNextAsync(userId, profileId, null, ct);
        await transaction.CommitAsync(ct);
        return new TodayOverviewDto(LearningProfileDto.From(row.Profile), row.Enabled, asOf, row.Vocabulary,
            new TodayProgressDto(row.Writing, row.Grammar, row.Topics, row.Listening, row.Reading), sessions, hasMore, nextLesson);
    }

    private sealed class SessionHead
    {
        public TodayPracticeKind Kind { get; init; }
        public long Id { get; init; }
        public long? ScopeId { get; init; }
        public string? ScopeCode { get; init; }
        public string? NativeName { get; init; }
        public int QuestionCount { get; init; }
        public long Version { get; init; }
        public DateTimeOffset CreatedAt { get; init; }
        public DateTimeOffset UpdatedAt { get; init; }
    }

    private async Task<List<TodayPracticeSessionDto>> GetContinueAsync(long userId, long profileId, long languageId,
        string targetLanguage, string locale, int limit, CancellationToken ct)
    {
        var profiles = db.LearningProfiles.AsNoTracking().Where(profile => profile.Id == profileId && profile.UserId == userId &&
            profile.TargetLanguage == targetLanguage);
        var writing =
            from session in db.WritingSystemPracticeSessions.AsNoTracking()
            join profile in profiles on session.LearningProfileId equals profile.Id
            join system in db.WritingSystems.AsNoTracking() on session.WritingSystemId equals system.Id
            where session.Status == WritingSystemPracticeSessionStatus.InProgress && system.LanguageId == languageId
            select new SessionHead { Kind = TodayPracticeKind.WritingSystem, Id = session.Id, ScopeId = system.Id,
                ScopeCode = system.Code, NativeName = system.NativeName, QuestionCount = session.QuestionCount,
                Version = session.Version, CreatedAt = session.CreatedAt, UpdatedAt = session.UpdatedAt };
        var grammar =
            from session in db.GrammarPracticeSessions.AsNoTracking()
            join profile in profiles on session.LearningProfileId equals profile.Id
            from point in db.GrammarPoints.AsNoTracking().Where(point => point.Id == session.GrammarPointId && point.LanguageId == languageId).DefaultIfEmpty()
            where session.Status == GrammarPracticeSessionStatus.InProgress && session.LanguageId == languageId &&
                (session.GrammarPointId == null || point != null)
            select new SessionHead { Kind = TodayPracticeKind.Grammar, Id = session.Id, ScopeId = session.GrammarPointId,
                ScopeCode = point == null ? null : point.Code, NativeName = point == null ? null : point.NativeName,
                QuestionCount = session.QuestionCount, Version = session.Version, CreatedAt = session.CreatedAt, UpdatedAt = session.UpdatedAt };
        var topics =
            from session in db.LearningTopicPracticeSessions.AsNoTracking()
            join profile in profiles on new { Id = session.LearningProfileId, Language = session.TargetLanguage }
                equals new { Id = profile.Id, Language = profile.TargetLanguage }
            join topic in db.LearningTopics.AsNoTracking() on session.LearningTopicId equals topic.Id
            where session.Status == LearningTopicPracticeSessionStatus.InProgress && session.LanguageId == languageId
            select new SessionHead { Kind = TodayPracticeKind.LearningTopic, Id = session.Id, ScopeId = topic.Id,
                ScopeCode = topic.Code, NativeName = topic.NativeName, QuestionCount = session.QuestionCount,
                Version = session.Version, CreatedAt = session.CreatedAt, UpdatedAt = session.UpdatedAt };
        var listening =
            from session in db.ListeningPracticeSessions.AsNoTracking()
            join profile in profiles on new { Id = session.LearningProfileId, Language = session.TargetLanguage }
                equals new { Id = profile.Id, Language = profile.TargetLanguage }
            join topic in db.LearningTopics.AsNoTracking() on session.LearningTopicId equals topic.Id
            where session.Status == ListeningPracticeSessionStatus.InProgress && session.LanguageId == languageId
            select new SessionHead { Kind = TodayPracticeKind.Listening, Id = session.Id, ScopeId = topic.Id,
                ScopeCode = topic.Code, NativeName = topic.NativeName, QuestionCount = session.QuestionCount,
                Version = session.Version, CreatedAt = session.CreatedAt, UpdatedAt = session.UpdatedAt };
        var reading =
            from session in db.ReadingPracticeSessions.AsNoTracking()
            join profile in profiles on new { Id = session.LearningProfileId, Language = session.TargetLanguage }
                equals new { Id = profile.Id, Language = profile.TargetLanguage }
            where session.Status == ReadingPracticeSessionStatus.InProgress && session.LanguageId == languageId
            select new SessionHead { Kind = TodayPracticeKind.Reading, Id = session.Id, ScopeId = session.ReadingPassageId,
                ScopeCode = session.PassageCode, NativeName = session.Title, QuestionCount = session.QuestionCount,
                Version = session.Version, CreatedAt = session.CreatedAt, UpdatedAt = session.UpdatedAt };
        // Bound each branch BEFORE UNION ALL; counts and translations are projected only AFTER global TOP.
        var heads = writing.OrderByDescending(row => row.UpdatedAt).ThenByDescending(row => row.Id).Take(limit + 1)
            .Concat(grammar.OrderByDescending(row => row.UpdatedAt).ThenByDescending(row => row.Id).Take(limit + 1))
            .Concat(topics.OrderByDescending(row => row.UpdatedAt).ThenByDescending(row => row.Id).Take(limit + 1))
            .Concat(listening.OrderByDescending(row => row.UpdatedAt).ThenByDescending(row => row.Id).Take(limit + 1))
            .Concat(reading.OrderByDescending(row => row.UpdatedAt).ThenByDescending(row => row.Id).Take(limit + 1))
            .OrderByDescending(row => row.UpdatedAt).ThenByDescending(row => row.Id).ThenBy(row => row.Kind).Take(limit + 1);
        var rows = await heads.Select(head => new
        {
            Head = head,
            Answered = head.Kind == TodayPracticeKind.WritingSystem
                ? db.WritingSystemPracticeSessionItems.Count(item => item.SessionId == head.Id && item.AnsweredAt != null)
                : head.Kind == TodayPracticeKind.Grammar
                    ? db.GrammarPracticeSessionItems.Count(item => item.SessionId == head.Id && item.AnsweredAt != null)
                    : head.Kind == TodayPracticeKind.LearningTopic
                        ? db.LearningTopicPracticeSessionItems.Count(item => item.SessionId == head.Id && item.AnsweredAt != null)
                        : head.Kind == TodayPracticeKind.Listening
                            ? db.ListeningPracticeSessionItems.Count(item => item.SessionId == head.Id && item.AnsweredAt != null)
                            : db.ReadingPracticeSessionItems.Count(item => item.SessionId == head.Id && item.AnsweredAt != null),
            Name = head.Kind == TodayPracticeKind.Reading ? head.NativeName : head.Kind == TodayPracticeKind.WritingSystem
                ? db.WritingSystemTranslations.Where(name => name.WritingSystemId == head.ScopeId && (name.Locale == locale || name.Locale == "en"))
                    .OrderBy(name => name.Locale == locale ? 0 : 1).Select(name => name.Name).FirstOrDefault() ?? head.NativeName
                : head.Kind == TodayPracticeKind.Grammar
                    ? db.GrammarPointTranslations.Where(name => name.GrammarPointId == head.ScopeId && (name.Locale == locale || name.Locale == "en"))
                        .OrderBy(name => name.Locale == locale ? 0 : 1).Select(name => name.Name).FirstOrDefault() ?? head.NativeName
                    : db.LearningTopicTranslations.Where(name => name.LearningTopicId == head.ScopeId && (name.Locale == locale || name.Locale == "en"))
                        .OrderBy(name => name.Locale == locale ? 0 : 1).Select(name => name.Name).FirstOrDefault() ?? head.NativeName
        }).TagWith("Today/ContinueLearning").ToListAsync(ct);
        return rows.Select(row => new TodayPracticeSessionDto(row.Head.Kind, row.Head.Id.ToString(), row.Head.ScopeId?.ToString(),
            row.Head.ScopeCode, row.Name, row.Head.QuestionCount, row.Answered, row.Head.Version, row.Head.CreatedAt, row.Head.UpdatedAt)).ToList();
    }
}
