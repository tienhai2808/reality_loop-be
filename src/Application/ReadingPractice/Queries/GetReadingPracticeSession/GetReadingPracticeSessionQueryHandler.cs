using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.ReadingPractice.Models;
using Application.ReadingPractice.Validation;

namespace Application.ReadingPractice.Queries.GetReadingPracticeSession;

public sealed class GetReadingPracticeSessionQueryHandler(ICurrentUser current, IReadingPracticeRepository repository)
{
    public async Task<ReadingPracticeSessionDto> Handle(GetReadingPracticeSessionQuery query, CancellationToken ct)
    {
        ReadingPracticeValidation.Id(query.ProfileId);
        ReadingPracticeValidation.Id(query.SessionId);
        var session = await repository.FindOwnedAsync(current.UserId, query.ProfileId, query.SessionId, ct)
            ?? throw new NotFoundException("Practice session was not found.");
        return ReadingPracticeSessionDto.From(session);
    }
}
