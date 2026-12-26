using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.ReadingPractice.Models;
using Application.ReadingPractice.Validation;

namespace Application.ReadingPractice.Queries.GetReadingPracticeSessions;

public sealed class GetReadingPracticeSessionsQueryHandler(ICurrentUser current, IReadingPracticeRepository repository)
{
    public Task<ReadingPracticeSessionPage> Handle(GetReadingPracticeSessionsQuery query, CancellationToken ct)
    {
        ReadingPracticeValidation.Id(query.ProfileId);
        if (query.Status is { } status && !Enum.IsDefined(status))
            throw new RequestValidationException("Unknown reading practice session status.");
        var before = ReadingPracticeValidation.Page(query.PageSize, query.Before);
        var code = query.PassageCode is null ? null : CatalogQueryValidation.Code(query.PassageCode);
        return repository.GetPageAsync(current.UserId, query.ProfileId, code, query.Status, query.PageSize, before, ct);
    }
}
