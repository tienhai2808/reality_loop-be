using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.ListeningPractice.Models;
using Application.ListeningPractice.Validation;

namespace Application.ListeningPractice.Commands.AbandonListeningPracticeSession;

public sealed class AbandonListeningPracticeSessionCommandHandler(ICurrentUser current,
    IListeningPracticeRepository repository, TimeProvider clock)
{
    public async Task<ListeningPracticeSessionDto> Handle(AbandonListeningPracticeSessionCommand command, CancellationToken ct)
    {
        ListeningPracticeValidation.Id(command.ProfileId);
        ListeningPracticeValidation.Id(command.SessionId);
        ListeningPracticeValidation.Version(command.Version);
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
        return ListeningPracticeSessionDto.From(session);
    }
}
