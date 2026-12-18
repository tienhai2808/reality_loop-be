using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.Reading.Models;

namespace Application.Reading.Queries.GetReadingQuestions;

public sealed class GetReadingQuestionsQueryHandler(IReadingReadRepository repository)
{
    public async Task<ReadingQuestionPage> Handle(GetReadingQuestionsQuery query, CancellationToken ct)
    {
        var language = CatalogQueryValidation.Language(query.LanguageCode);
        var code = CatalogQueryValidation.Code(query.PassageCode);
        var locale = CatalogQueryValidation.Locale(query.Locale);
        var cursor = CatalogQueryValidation.Page(query.PageSize, query.After);
        if (query.PassageVersion <= 0) throw new RequestValidationException("A positive passage version is required.");
        var result = await repository.GetQuestionsAsync(language, code, locale, query.PassageVersion, query.PageSize, cursor, ct)
            ?? throw new NotFoundException("Reading passage was not found.");
        if (result.PassageVersion != query.PassageVersion)
            throw new ConflictException("The reading passage changed. Reload the passage before requesting questions.");
        return result;
    }
}
