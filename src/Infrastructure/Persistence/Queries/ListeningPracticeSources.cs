using Domain.LearningTopics;
using Domain.Vocabulary;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Queries;

internal static class ListeningPracticeSources
{
    internal sealed record Source
    {
        public required LearningTopicItem Item { get; init; }
        public required VocabularyEntry Entry { get; init; }
    }

    internal static IQueryable<Source> Catalog(ApplicationDbContext db) =>
        from item in db.LearningTopicItems.AsNoTracking()
        join topic in db.LearningTopics.AsNoTracking() on item.LearningTopicId equals topic.Id
        join entry in db.VocabularyEntries.AsNoTracking() on item.VocabularyEntryId equals entry.Id
        where topic.IsPublished && entry.IsPublished && entry.AudioUrl != null && entry.LanguageId == topic.LanguageId
        select new Source { Item = item, Entry = entry };

    internal static IQueryable<Source> Eligible(ApplicationDbContext db)
    {
        var sources = Catalog(db);
        // A written option is eligible only if another item in the SAME topic sounds different.
        // Alias overlap is symmetric; a second spelling of the same heard word is not a distractor.
        return sources.Where(question => sources.Any(other => other.Item.LearningTopicId == question.Item.LearningTopicId &&
            other.Item.DisplayText.ToLower() != question.Item.DisplayText.ToLower() && other.Entry.AudioUrl != question.Entry.AudioUrl &&
            (other.Entry.Reading ?? other.Entry.Term).ToLower() != (question.Entry.Reading ?? question.Entry.Term).ToLower() &&
            !question.Item.AcceptedAnswers.Any(alias => alias.ToLower() == (other.Entry.Reading ?? other.Entry.Term).ToLower()) &&
            !other.Item.AcceptedAnswers.Any(alias => alias.ToLower() == (question.Entry.Reading ?? question.Entry.Term).ToLower() ||
                question.Item.AcceptedAnswers.Any(sourceAlias => sourceAlias.ToLower() == alias.ToLower()))));
    }
}
