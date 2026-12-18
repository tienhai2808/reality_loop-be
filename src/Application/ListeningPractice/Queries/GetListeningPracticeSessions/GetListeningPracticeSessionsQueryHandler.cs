using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.ListeningPractice.Models;
using Application.ListeningPractice.Validation;

namespace Application.ListeningPractice.Queries.GetListeningPracticeSessions;

public sealed class GetListeningPracticeSessionsQueryHandler(ICurrentUser current, IListeningPracticeRepository repository)
{
    public Task<ListeningPracticeSessionPage> Handle(GetListeningPracticeSessionsQuery query, CancellationToken ct)
    {
        ListeningPracticeValidation.Id(query.ProfileId);
        if (query.Status is { } status && !Enum.IsDefined(status))
            throw new RequestValidationException("Unknown learning topic practice session status.");
        var before = ListeningPracticeValidation.Page(query.PageSize, query.Before);
        var code = query.TopicCode is null ? null : CatalogQueryValidation.Code(query.TopicCode);
        return repository.GetPageAsync(current.UserId, query.ProfileId, code, query.Status, query.PageSize, before, ct);
    }
}
