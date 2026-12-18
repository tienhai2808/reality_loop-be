using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Models;
using Application.Reading.Models;
using Domain.Reading;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

internal sealed class ReadingReadRepository(ApplicationDbContext db) : IReadingReadRepository
{
    private sealed class QuestionSource
    {
        public required ReadingQuestion Question { get; init; }
        public required ReadingQuestionTranslation Translation { get; init; }
    }

    private IQueryable<ReadingPassage> Passages(string language) =>
        from passage in db.ReadingPassages.AsNoTracking()
        join source in db.Languages.AsNoTracking() on passage.LanguageId equals source.Id
        where source.Code == language && source.IsEnabled && passage.IsPublished
        select passage;

    private IQueryable<QuestionSource> CurrentQuestions(string locale) =>
        from question in db.ReadingQuestions.AsNoTracking()
        join passage in db.ReadingPassages.AsNoTracking() on question.ReadingPassageId equals passage.Id
        from translation in db.ReadingQuestionTranslations.AsNoTracking()
            .Where(translation => translation.ReadingQuestionId == question.Id && translation.QuestionVersion == question.Version &&
                translation.Options.Length == question.Options.Length && (translation.Locale == locale || translation.Locale == "en"))
            .OrderBy(translation => translation.Locale == locale ? 0 : 1).Take(1)
        where passage.IsPublished && question.IsPublished && question.PassageVersion == passage.Version
        select new QuestionSource { Question = question, Translation = translation };

    public async Task<ReadingPassagePage> GetPageAsync(string language, string locale, int pageSize, CatalogCursor? cursor, CancellationToken ct)
    {
        var query = Passages(language);
        if (cursor is not null) query = query.Where(passage => passage.SortOrder > cursor.SortOrder ||
            (passage.SortOrder == cursor.SortOrder && passage.Id > cursor.Id));
        var questions = CurrentQuestions(locale);
        var items = await (
            from passage in query.OrderBy(passage => passage.SortOrder).ThenBy(passage => passage.Id).Take(pageSize + 1)
            from translation in db.ReadingPassageTranslations.AsNoTracking()
                .Where(translation => translation.ReadingPassageId == passage.Id && translation.PassageVersion == passage.Version &&
                    (translation.Locale == locale || translation.Locale == "en"))
                .OrderBy(translation => translation.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
            orderby passage.SortOrder, passage.Id
            select new ReadingPassageSummaryDto(passage.Id.ToString(), language, passage.Code, passage.Title,
                translation == null ? passage.Title : translation.Title, translation == null ? null : translation.Locale,
                translation == null || translation.Locale != locale, questions.Count(source => source.Question.ReadingPassageId == passage.Id),
                passage.SortOrder, passage.Version, passage.UpdatedAt)).ToListAsync(ct);
        if (items.Count == 0 && !await db.Languages.AnyAsync(source => source.Code == language && source.IsEnabled, ct))
            throw new NotFoundException("Language was not found.");
        var hasNext = items.Count > pageSize;
        if (hasNext) items.RemoveAt(items.Count - 1);
        return new ReadingPassagePage(items, hasNext ? CatalogCursor.Encode(items[^1].SortOrder, items[^1].Id) : null);
    }

    public Task<ReadingPassageDto?> GetPassageAsync(string language, string code, string locale, CancellationToken ct)
    {
        var questions = CurrentQuestions(locale);
        return (
            from passage in Passages(language).Where(passage => passage.Code == code)
            from translation in db.ReadingPassageTranslations.AsNoTracking()
                .Where(translation => translation.ReadingPassageId == passage.Id && translation.PassageVersion == passage.Version &&
                    (translation.Locale == locale || translation.Locale == "en"))
                .OrderBy(translation => translation.Locale == locale ? 0 : 1).Take(1).DefaultIfEmpty()
            select new ReadingPassageDto(new ReadingPassageSummaryDto(passage.Id.ToString(), language, passage.Code, passage.Title,
                translation == null ? passage.Title : translation.Title, translation == null ? null : translation.Locale,
                translation == null || translation.Locale != locale, questions.Count(source => source.Question.ReadingPassageId == passage.Id),
                passage.SortOrder, passage.Version, passage.UpdatedAt), passage.Body, translation == null ? null : translation.Body,
                translation == null ? null : translation.Notes, translation == null ? null : (long?)translation.Version)).SingleOrDefaultAsync(ct);
    }

    public async Task<ReadingQuestionPage?> GetQuestionsAsync(string language, string code, string locale, long passageVersion,
        int pageSize, CatalogCursor? cursor, CancellationToken ct)
    {
        var questions = CurrentQuestions(locale);
        if (cursor is not null) questions = questions.Where(source => source.Question.SortOrder > cursor.SortOrder ||
            (source.Question.SortOrder == cursor.SortOrder && source.Question.Id > cursor.Id));
        // Retain the passage anchor for an empty/end page and for a revision precondition failure.
        var rows = await (
            from passage in Passages(language).Where(passage => passage.Code == code)
            from source in questions.Where(source => source.Question.ReadingPassageId == passage.Id && passage.Version == passageVersion)
                .OrderBy(source => source.Question.SortOrder).ThenBy(source => source.Question.Id).Take(pageSize + 1).DefaultIfEmpty()
            orderby source.Question.SortOrder, source.Question.Id
            select new
            {
                PassageId = passage.Id, PassageVersion = passage.Version, QuestionId = (long?)source.Question.Id,
                source.Question.Code, source.Translation.Prompt, Options = (string[]?)source.Translation.Options,
                source.Translation.Locale, SortOrder = (int?)source.Question.SortOrder,
                Version = (long?)source.Question.Version, TranslationVersion = (long?)source.Translation.Version
            }).ToListAsync(ct);
        if (rows.Count == 0) return null;
        var items = rows.Where(row => row.QuestionId.HasValue).Select(row => new ReadingQuestionDto(row.QuestionId!.Value.ToString(),
            row.Code, row.Prompt, row.Options!, row.Locale, row.Locale != locale, row.SortOrder!.Value, row.Version!.Value, row.TranslationVersion!.Value)).ToList();
        var hasNext = items.Count > pageSize;
        if (hasNext) items.RemoveAt(items.Count - 1);
        return new ReadingQuestionPage(rows[0].PassageId.ToString(), rows[0].PassageVersion, locale, items,
            hasNext ? CatalogCursor.Encode(items[^1].SortOrder, items[^1].Id) : null);
    }

    public async Task<ReadingAnswerContext?> GetAnswerContextAsync(string language, string code, long[] questionIds, string[] locales, CancellationToken ct)
    {
        // One statement reads the passage, canonical answers and exact issued locale revisions together.
        // Stale rows remain visible here so the application can distinguish a conflict from a missing source.
        var rows = await (
            from passage in Passages(language).Where(passage => passage.Code == code)
            from question in db.ReadingQuestions.AsNoTracking()
                .Where(question => question.ReadingPassageId == passage.Id && question.IsPublished && questionIds.Contains(question.Id)).DefaultIfEmpty()
            from translation in db.ReadingQuestionTranslations.AsNoTracking()
                .Where(translation => translation.ReadingQuestionId == (long?)question.Id && locales.Contains(translation.Locale)).DefaultIfEmpty()
            select new { PassageId = passage.Id, PassageVersion = passage.Version, Question = question, Translation = translation }).ToListAsync(ct);
        if (rows.Count == 0) return null;
        return new ReadingAnswerContext(rows[0].PassageId, rows[0].PassageVersion,
            rows.Where(row => row.Question != null).Select(row => new ReadingAnswerSource(row.Question, row.Translation)).ToArray());
    }
}
