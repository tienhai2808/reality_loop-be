using Application.Common.Validation;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.ReadingPractice.Models;
using Application.ReadingPractice.Validation;

namespace Application.ReadingPractice.Queries.GetReadingPracticeOptions;

public sealed class GetReadingPracticeOptionsQueryHandler(ICurrentUser current, IReadingPracticeRepository repository)
{
    public async Task<ReadingPracticeOptionsDto> Handle(GetReadingPracticeOptionsQuery query, CancellationToken ct)
    {
        ReadingPracticeValidation.Id(query.ProfileId);
        var cursor = CatalogQueryValidation.Page(query.PageSize, query.After);
        return await repository.GetOptionsAsync(current.UserId, query.ProfileId, query.PageSize, cursor, ct)
            ?? throw new NotFoundException("Learning profile or enabled language was not found.");
    }
}
