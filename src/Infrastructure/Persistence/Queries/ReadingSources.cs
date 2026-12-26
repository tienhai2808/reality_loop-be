using Domain.Reading;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Queries;

internal sealed class ReadingQuestionSource
{
    public required ReadingQuestion Question { get; init; }
    public required ReadingQuestionTranslation Translation { get; init; }
}

internal static class ReadingSources
{
    private static IQueryable<ReadingQuestionSource> Candidates(ApplicationDbContext db) =>
        from question in db.ReadingQuestions.AsNoTracking()
        join passage in db.ReadingPassages.AsNoTracking() on question.ReadingPassageId equals passage.Id
        join language in db.Languages.AsNoTracking() on passage.LanguageId equals language.Id
        join translation in db.ReadingQuestionTranslations.AsNoTracking() on question.Id equals translation.ReadingQuestionId
        where language.IsEnabled && passage.IsPublished && question.IsPublished && question.PassageVersion == passage.Version &&
            translation.QuestionVersion == question.Version && translation.Options.Length == question.Options.Length
        select new ReadingQuestionSource { Question = question, Translation = translation };

    public static IQueryable<ReadingQuestionSource> CurrentQuestions(ApplicationDbContext db, string locale)
    {
        var candidates = Candidates(db);
        return candidates.Where(source => source.Translation.Locale == locale || (source.Translation.Locale == "en" &&
            !candidates.Any(preferred => preferred.Question.Id == source.Question.Id && preferred.Translation.Locale == locale)));
    }

    public static IQueryable<ReadingQuestionSource> CurrentQuestionsForProfile(ApplicationDbContext db, long userId, long profileId)
    {
        var candidates = Candidates(db);
        return from profile in db.LearningProfiles.AsNoTracking()
            from source in candidates
            where profile.Id == profileId && profile.UserId == userId &&
                (source.Translation.Locale == profile.ExplanationLanguage || (source.Translation.Locale == "en" &&
                    !candidates.Any(preferred => preferred.Question.Id == source.Question.Id && preferred.Translation.Locale == profile.ExplanationLanguage)))
            select source;
    }
}
