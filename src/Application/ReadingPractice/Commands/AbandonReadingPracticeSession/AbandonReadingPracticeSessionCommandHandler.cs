using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.ReadingPractice.Models;
using Application.ReadingPractice.Validation;

namespace Application.ReadingPractice.Commands.AbandonReadingPracticeSession;

public sealed class AbandonReadingPracticeSessionCommandHandler(ICurrentUser current,
    IReadingPracticeRepository repository, TimeProvider clock)
{
    public async Task<ReadingPracticeSessionDto> Handle(AbandonReadingPracticeSessionCommand command, CancellationToken ct)
    {
        ReadingPracticeValidation.Id(command.ProfileId);
        ReadingPracticeValidation.Id(command.SessionId);
        ReadingPracticeValidation.Version(command.Version);
        var session = await repository.FindOwnedAsync(current.UserId, command.ProfileId, command.SessionId, ct)
            ?? throw new NotFoundException("Practice session was not found.");
        if (session.Version != command.Version)
            throw new ConflictException("The practice session changed. Reload it before retrying.");
        var now = clock.GetUtcNow();
        if (now < session.UpdatedAt) now = session.UpdatedAt;
        try { session.Abandon(now); }
        catch (InvalidOperationException ex) { throw new ConflictException(ex.Message); }
        catch (OverflowException) { throw new ConflictException("The practice session version cannot be incremented."); }
        await repository.SaveAbandonAsync(current.UserId, session, command.Version, ct);
        return ReadingPracticeSessionDto.From(session);
    }
}
