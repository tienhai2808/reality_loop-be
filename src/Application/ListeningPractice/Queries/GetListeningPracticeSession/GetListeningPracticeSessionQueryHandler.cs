using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.ListeningPractice.Models;
using Application.ListeningPractice.Validation;

namespace Application.ListeningPractice.Queries.GetListeningPracticeSession;

public sealed class GetListeningPracticeSessionQueryHandler(ICurrentUser current, IListeningPracticeRepository repository)
{
    public async Task<ListeningPracticeSessionDto> Handle(GetListeningPracticeSessionQuery query, CancellationToken ct)
    {
        ListeningPracticeValidation.Id(query.ProfileId);
        ListeningPracticeValidation.Id(query.SessionId);
        var session = await repository.FindOwnedAsync(current.UserId, query.ProfileId, query.SessionId, ct)
            ?? throw new NotFoundException("Practice session was not found.");
        return ListeningPracticeSessionDto.From(session);
    }
}
