using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.Reading.Models;

namespace Application.Reading.Queries.GetReadingPassage;

public sealed class GetReadingPassageQueryHandler(IReadingReadRepository repository)
{
    public async Task<ReadingPassageDto> Handle(GetReadingPassageQuery query, CancellationToken ct)
    {
        var language = CatalogQueryValidation.Language(query.LanguageCode);
        var code = CatalogQueryValidation.Code(query.PassageCode);
        var locale = CatalogQueryValidation.Locale(query.Locale);
        return await repository.GetPassageAsync(language, code, locale, ct)
            ?? throw new NotFoundException("Reading passage was not found.");
    }
}
