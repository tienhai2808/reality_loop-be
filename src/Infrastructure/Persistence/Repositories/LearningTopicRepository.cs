using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Models;
using Application.LearningTopics.Models;
using Domain.LearningTopics;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

internal sealed class LearningTopicRepository(ApplicationDbContext db) : ILearningTopicRepository
{
    private IQueryable<LearningTopic> Topics(string language) =>
        from topic in db.LearningTopics.AsNoTracking()
        join source in db.Languages.AsNoTracking() on topic.LanguageId equals source.Id
        where source.Code == language && source.IsEnabled && topic.IsPublished
        select topic;

    private IQueryable<LearningTopicPracticeCandidate> Candidates(string language, string code) =>
        from topic in Topics(language).Where(topic => topic.Code == code)
        join item in db.LearningTopicItems.AsNoTracking() on topic.Id equals item.LearningTopicId
        join entry in db.VocabularyEntries.AsNoTracking() on item.VocabularyEntryId equals entry.Id
        where entry.IsPublished && entry.LanguageId == topic.LanguageId
        select new LearningTopicPracticeCandidate { Item = item, Entry = entry };

    public async Task<IReadOnlyList<LearningTopicSummaryDto>> GetTopicsAsync(string language, string locale, CancellationToken ct)
    {
        var items = await (
            from topic in Topics(language)
            from translation in db.LearningTopicTranslations.AsNoTracking()
                .Where(translation => translation.LearningTopicId == topic.Id && (translation.Locale == locale || translation.Locale == "en"))
                .OrderBy(translation => translation.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
            orderby topic.SortOrder, topic.Id
            select new LearningTopicSummaryDto(topic.Id.ToString(), language, topic.Code,
                translation == null ? topic.NativeName : translation.Name, translation == null ? null : translation.Locale,
                translation == null || translation.Locale != locale, topic.SortOrder, topic.Version)).ToListAsync(ct);
        if (items.Count == 0 && !await db.Languages.AnyAsync(source => source.Code == language && source.IsEnabled, ct))
            throw new NotFoundException("Language was not found.");
        return items;
    }

    public async Task<LearningTopicDto?> GetTopicAsync(string language, string code, string locale, CancellationToken ct)
    {
        var rows = await (
            from topic in Topics(language).Where(topic => topic.Code == code)
            from translation in db.LearningTopicTranslations.AsNoTracking()
                .Where(translation => translation.LearningTopicId == topic.Id && (translation.Locale == locale || translation.Locale == "en"))
                .OrderBy(translation => translation.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
            from link in db.LearningTopicRules.AsNoTracking().Where(link => link.LearningTopicId == topic.Id &&
                db.PronunciationRules.Any(rule => rule.Id == link.PronunciationRuleId && rule.IsPublished && rule.LanguageId == topic.LanguageId)).DefaultIfEmpty()
            from rule in db.PronunciationRules.AsNoTracking().Where(rule => rule.Id == (long?)link.PronunciationRuleId).DefaultIfEmpty()
            from localized in db.PronunciationRuleTranslations.AsNoTracking()
                .Where(localized => localized.PronunciationRuleId == (long?)rule.Id && (localized.Locale == locale || localized.Locale == "en"))
                .OrderBy(localized => localized.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
            orderby link.SortOrder, link.Id
            select new
            {
                Topic = new LearningTopicSummaryDto(topic.Id.ToString(), language, topic.Code,
                    translation == null ? topic.NativeName : translation.Name, translation == null ? null : translation.Locale,
                    translation == null || translation.Locale != locale, topic.SortOrder, topic.Version),
                Introduction = translation == null ? null : translation.Introduction,
                RuleId = (long?)rule.Id, RuleCode = rule.Code, NativeName = rule.NativeName,
                Name = localized == null ? rule.NativeName : localized.Name,
                Explanation = localized == null ? null : localized.Explanation,
                UsageNote = localized == null ? null : localized.UsageNote,
                Locale = localized == null ? null : localized.Locale,
                Order = (int?)link.SortOrder, Version = (long?)rule.Version
            }).ToListAsync(ct);
        if (rows.Count == 0) return null;
        return new LearningTopicDto(rows[0].Topic, rows[0].Introduction, rows.Where(row => row.RuleId.HasValue).Select(row =>
            new LearningTopicRuleDto(row.RuleId!.Value.ToString(), row.RuleCode, row.Name, row.Explanation, row.UsageNote,
                row.Locale, row.Locale != locale, row.Order!.Value, row.Version!.Value)).ToArray());
    }

    public async Task<LearningTopicItemPage> GetItemsAsync(string language, string code, int pageSize, CatalogCursor? cursor, CancellationToken ct)
    {
        var query = Candidates(language, code);
        if (cursor is not null) query = query.Where(row => row.Item.SortOrder > cursor.SortOrder ||
            (row.Item.SortOrder == cursor.SortOrder && row.Item.Id > cursor.Id));
        var items = await query.OrderBy(row => row.Item.SortOrder).ThenBy(row => row.Item.Id).Take(pageSize + 1)
            .Select(row => new LearningTopicItemDto(row.Item.Id.ToString(), row.Entry.Id.ToString(), row.Item.DisplayText,
                row.Entry.Term, row.Entry.Reading ?? row.Entry.Term, row.Entry.AudioUrl, row.Item.AcceptedAnswers,
                row.Item.SortOrder, row.Item.Version, row.Entry.Version)).ToListAsync(ct);
        if (items.Count == 0 && !await Topics(language).AnyAsync(topic => topic.Code == code, ct))
            throw new NotFoundException("Learning topic was not found.");
        var hasNext = items.Count > pageSize;
        if (hasNext) items.RemoveAt(items.Count - 1);
        return new LearningTopicItemPage(items, hasNext ? CatalogCursor.Encode(items[^1].SortOrder, items[^1].Id) : null);
    }

    public async Task<IReadOnlyList<LearningTopicPracticeCandidate>> SampleAsync(string language, string code, int count, CancellationToken ct)
    {
        var items = await Candidates(language, code).OrderBy(row => EF.Functions.Random()).Take(count).ToArrayAsync(ct);
        if (items.Length == 0 && !await Topics(language).AnyAsync(topic => topic.Code == code, ct))
            throw new NotFoundException("Learning topic was not found.");
        return items;
    }

    public async Task<IReadOnlyList<LearningTopicPracticeCandidate>> GetAnswersAsync(string language, string code, long[] itemIds, CancellationToken ct) =>
        await Candidates(language, code).Where(row => itemIds.Contains(row.Item.Id)).ToArrayAsync(ct);
}
