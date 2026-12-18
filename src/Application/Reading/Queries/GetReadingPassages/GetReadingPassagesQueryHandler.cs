using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.Reading.Models;

namespace Application.Reading.Queries.GetReadingPassages;

public sealed class GetReadingPassagesQueryHandler(IReadingReadRepository repository)
{
    public async Task<ReadingPassagePage> Handle(GetReadingPassagesQuery query, CancellationToken ct)
    {
        var language = CatalogQueryValidation.Language(query.LanguageCode);
        var locale = CatalogQueryValidation.Locale(query.Locale);
        var cursor = CatalogQueryValidation.Page(query.PageSize, query.After);
        return await repository.GetPageAsync(language, locale, query.PageSize, cursor, ct);
    }
}
