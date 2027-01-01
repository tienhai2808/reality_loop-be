using Domain.Curriculum;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Queries;

internal sealed class CurriculumActivitySourceRow
{
    public long ActivityId { get; init; }
    public string Code { get; init; } = null!;
    public string? RelatedCode { get; init; }
    public string NativeTitle { get; init; } = null!;
    public string Title { get; init; } = null!;
    public string? Locale { get; init; }
    public long Version { get; init; }
    public long? RelatedVersion { get; init; }
    public long? TemplateId { get; init; }
    public int? TemplateRevision { get; init; }
    public long? TemplateVersion { get; init; }
    public int? QuestionCount { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}

internal static class CurriculumActivitySources
{
    public static async Task<IReadOnlyList<CurriculumActivitySourceRow>> GetAsync(ApplicationDbContext db, long[] activityIds,
        string locale, CancellationToken ct) => await Query(db,
            db.LearningLessonActivities.AsNoTracking().Where(activity => activityIds.Contains(activity.Id)), locale).ToListAsync(ct);

    internal static IQueryable<CurriculumActivitySourceRow> Query(ApplicationDbContext db,
        IQueryable<LearningLessonActivity> activities, string locale, bool withCounts = true)
    {
        var readings = from reading in db.WritingSystemItemReadings.AsNoTracking()
            join item in db.WritingSystemItems.AsNoTracking() on reading.WritingSystemItemId equals item.Id
            where activities.Any(activity => activity.WritingSystemId == item.WritingSystemId && activity.Kind == LearningActivityKind.WritingSystemPractice)
            select new { ItemId = item.Id, item.WritingSystemId, reading.TranscriptionSystem, reading.Transcription };
        // Match the practice factory's single-transcription-system pool: a target needs a genuinely wrong choice.
        var eligibleReadings = readings.Where(reading => readings.Any(other => other.WritingSystemId == reading.WritingSystemId &&
            other.TranscriptionSystem == reading.TranscriptionSystem && !readings.Any(accepted => accepted.ItemId == reading.ItemId &&
                accepted.TranscriptionSystem == reading.TranscriptionSystem && accepted.Transcription.ToLower() == other.Transcription.ToLower())));
        var writingCounts = from reading in eligibleReadings
            group reading by new { reading.WritingSystemId, reading.TranscriptionSystem } into grouped
            select new { grouped.Key.WritingSystemId, Count = grouped.Select(reading => reading.ItemId).Distinct().Count() };
        var listening = ListeningPracticeSources.Eligible(db);
        var readingQuestions = ReadingSources.CurrentQuestions(db, locale);
        var writing =
            from activity in activities.Where(activity => activity.Kind == LearningActivityKind.WritingSystemStudy || activity.Kind == LearningActivityKind.WritingSystemPractice)
            join system in db.WritingSystems.AsNoTracking() on activity.WritingSystemId equals system.Id
            from text in db.WritingSystemTranslations.AsNoTracking().Where(text => text.WritingSystemId == system.Id &&
                (text.Locale == locale || text.Locale == "en")).OrderBy(text => text.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
            where system.IsPublished && system.LanguageId == activity.LanguageId
            select new CurriculumActivitySourceRow
            {
                ActivityId = activity.Id,
                UpdatedAt = system.UpdatedAt,
                Code = system.Code,
                RelatedCode = null,
                NativeTitle = system.NativeName,
                Title = text == null ? system.NativeName : text.Name,
                Locale = text == null ? null : text.Locale,
                Version = system.Version,
                RelatedVersion = null,
                TemplateId = null,
                TemplateRevision = null,
                TemplateVersion = null,
                QuestionCount = withCounts && activity.Kind == LearningActivityKind.WritingSystemPractice
                    ? writingCounts.Where(count => count.WritingSystemId == system.Id).OrderByDescending(count => count.Count).Select(count => (int?)count.Count).FirstOrDefault() ?? 0 : null
            };
        var handwriting =
            from activity in activities.Where(activity => activity.Kind == LearningActivityKind.HandwritingPractice)
            join system in db.WritingSystems.AsNoTracking() on activity.WritingSystemId equals system.Id
            join item in db.WritingSystemItems.AsNoTracking() on new { Id = activity.WritingSystemItemId, SystemId = activity.WritingSystemId }
                equals new { Id = (long?)item.Id, SystemId = (long?)item.WritingSystemId }
            from template in db.HandwritingTemplates.AsNoTracking().Where(template => template.WritingSystemItemId == item.Id &&
                template.IsPublished && template.Symbol == item.Symbol).OrderByDescending(template => template.Revision).Take(1).DefaultIfEmpty()
            where system.IsPublished && system.LanguageId == activity.LanguageId
            select new CurriculumActivitySourceRow
            {
                ActivityId = activity.Id,
                UpdatedAt = template != null && template.UpdatedAt > system.UpdatedAt && template.UpdatedAt > item.UpdatedAt ? template.UpdatedAt : (system.UpdatedAt > item.UpdatedAt ? system.UpdatedAt : item.UpdatedAt),
                Code = system.Code,
                RelatedCode = item.Code,
                NativeTitle = item.Symbol,
                Title = item.Symbol,
                Locale = null,
                Version = system.Version,
                RelatedVersion = item.Version,
                TemplateId = template == null ? null : (long?)template.Id,
                TemplateRevision = template == null ? null : (int?)template.Revision,
                TemplateVersion = template == null ? null : (long?)template.Version,
                QuestionCount = null
            };
        var pronunciation =
            from activity in activities.Where(activity => activity.Kind == LearningActivityKind.PronunciationStudy)
            join rule in db.PronunciationRules.AsNoTracking() on activity.PronunciationRuleId equals rule.Id
            from text in db.PronunciationRuleTranslations.AsNoTracking().Where(text => text.PronunciationRuleId == rule.Id &&
                (text.Locale == locale || text.Locale == "en")).OrderBy(text => text.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
            where rule.IsPublished && rule.LanguageId == activity.LanguageId
            select new CurriculumActivitySourceRow
            {
                ActivityId = activity.Id,
                UpdatedAt = rule.UpdatedAt,
                Code = rule.Code,
                RelatedCode = null,
                NativeTitle = rule.NativeName,
                Title = text == null ? rule.NativeName : text.Name,
                Locale = text == null ? null : text.Locale,
                Version = rule.Version,
                RelatedVersion = null,
                TemplateId = null,
                TemplateRevision = null,
                TemplateVersion = null,
                QuestionCount = null
            };
        var vocabulary =
            from activity in activities.Where(activity => activity.Kind == LearningActivityKind.VocabularyStudy)
            join entry in db.VocabularyEntries.AsNoTracking() on activity.VocabularyEntryId equals entry.Id
            join sense in db.VocabularySenses.AsNoTracking() on new { Id = activity.VocabularySenseId, EntryId = activity.VocabularyEntryId }
                equals new { Id = (long?)sense.Id, EntryId = (long?)sense.VocabularyEntryId }
            from text in db.VocabularySenseTranslations.AsNoTracking().Where(text => text.VocabularySenseId == sense.Id &&
                (text.Locale == locale || text.Locale == "en")).OrderBy(text => text.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
            where entry.IsPublished && entry.LanguageId == activity.LanguageId
            select new CurriculumActivitySourceRow
            {
                ActivityId = activity.Id,
                UpdatedAt = entry.UpdatedAt > sense.UpdatedAt ? entry.UpdatedAt : sense.UpdatedAt,
                Code = entry.Code,
                RelatedCode = sense.Code,
                NativeTitle = entry.Term,
                Title = text == null ? entry.Term : text.Meaning,
                Locale = text == null ? null : text.Locale,
                Version = entry.Version,
                RelatedVersion = sense.Version,
                TemplateId = null,
                TemplateRevision = null,
                TemplateVersion = null,
                QuestionCount = null
            };
        var grammar =
            from activity in activities.Where(activity => activity.Kind == LearningActivityKind.GrammarStudy || activity.Kind == LearningActivityKind.GrammarPractice)
            join point in db.GrammarPoints.AsNoTracking() on activity.GrammarPointId equals point.Id
            from text in db.GrammarPointTranslations.AsNoTracking().Where(text => text.GrammarPointId == point.Id &&
                (text.Locale == locale || text.Locale == "en")).OrderBy(text => text.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
            where point.IsPublished && point.LanguageId == activity.LanguageId
            select new CurriculumActivitySourceRow
            {
                ActivityId = activity.Id,
                UpdatedAt = point.UpdatedAt,
                Code = point.Code,
                RelatedCode = null,
                NativeTitle = point.NativeName,
                Title = text == null ? point.NativeName : text.Name,
                Locale = text == null ? null : text.Locale,
                Version = point.Version,
                RelatedVersion = null,
                TemplateId = null,
                TemplateRevision = null,
                TemplateVersion = null,
                QuestionCount = withCounts && activity.Kind == LearningActivityKind.GrammarPractice ? db.GrammarExercises.Count(exercise => exercise.GrammarPointId == point.Id && exercise.IsPublished &&
                    db.GrammarExerciseTranslations.Any(translation => translation.GrammarExerciseId == exercise.Id && (translation.Locale == locale || translation.Locale == "en"))) : null
            };
        var topics =
            from activity in activities.Where(activity => activity.Kind == LearningActivityKind.LearningTopicStudy ||
                activity.Kind == LearningActivityKind.LearningTopicPractice || activity.Kind == LearningActivityKind.ListeningPractice)
            join topic in db.LearningTopics.AsNoTracking() on activity.LearningTopicId equals topic.Id
            from text in db.LearningTopicTranslations.AsNoTracking().Where(text => text.LearningTopicId == topic.Id &&
                (text.Locale == locale || text.Locale == "en")).OrderBy(text => text.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
            where topic.IsPublished && topic.LanguageId == activity.LanguageId
            select new CurriculumActivitySourceRow
            {
                ActivityId = activity.Id,
                UpdatedAt = topic.UpdatedAt,
                Code = topic.Code,
                RelatedCode = null,
                NativeTitle = topic.NativeName,
                Title = text == null ? topic.NativeName : text.Name,
                Locale = text == null ? null : text.Locale,
                Version = topic.Version,
                RelatedVersion = null,
                TemplateId = null,
                TemplateRevision = null,
                TemplateVersion = null,
                QuestionCount = withCounts && activity.Kind == LearningActivityKind.ListeningPractice ? listening.Count(source => source.Item.LearningTopicId == topic.Id)
                    : withCounts && activity.Kind == LearningActivityKind.LearningTopicPractice ? db.LearningTopicItems.Count(item => item.LearningTopicId == topic.Id &&
                        db.VocabularyEntries.Any(entry => entry.Id == item.VocabularyEntryId && entry.LanguageId == topic.LanguageId && entry.IsPublished)) : null
            };
        var passages =
            from activity in activities.Where(activity => activity.Kind == LearningActivityKind.ReadingStudy || activity.Kind == LearningActivityKind.ReadingPractice)
            join passage in db.ReadingPassages.AsNoTracking() on activity.ReadingPassageId equals passage.Id
            from text in db.ReadingPassageTranslations.AsNoTracking().Where(text => text.ReadingPassageId == passage.Id && text.PassageVersion == passage.Version &&
                (text.Locale == locale || text.Locale == "en")).OrderBy(text => text.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
            where passage.IsPublished && passage.LanguageId == activity.LanguageId
            select new CurriculumActivitySourceRow
            {
                ActivityId = activity.Id,
                UpdatedAt = passage.UpdatedAt,
                Code = passage.Code,
                RelatedCode = null,
                NativeTitle = passage.Title,
                Title = text == null ? passage.Title : text.Title,
                Locale = text == null ? null : text.Locale,
                Version = passage.Version,
                RelatedVersion = null,
                TemplateId = null,
                TemplateRevision = null,
                TemplateVersion = null,
                QuestionCount = withCounts && activity.Kind == LearningActivityKind.ReadingPractice ? readingQuestions.Count(source => source.Question.ReadingPassageId == passage.Id) : null
            };
        return writing.Concat(handwriting).Concat(pronunciation).Concat(vocabulary).Concat(grammar).Concat(topics).Concat(passages);
    }
}
