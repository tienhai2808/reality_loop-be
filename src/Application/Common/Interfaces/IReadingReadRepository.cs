using Application.Common.Models;
using Application.Reading.Models;

namespace Application.Common.Interfaces;

public interface IReadingReadRepository
{
    Task<ReadingPassagePage> GetPageAsync(string language, string locale, int pageSize, CatalogCursor? cursor, CancellationToken ct);
    Task<ReadingPassageDto?> GetPassageAsync(string language, string code, string locale, CancellationToken ct);
    Task<ReadingQuestionPage?> GetQuestionsAsync(string language, string code, string locale, long passageVersion,
        int pageSize, CatalogCursor? cursor, CancellationToken ct);
    Task<ReadingAnswerContext?> GetAnswerContextAsync(string language, string code, long[] questionIds, string[] locales, CancellationToken ct);
}
