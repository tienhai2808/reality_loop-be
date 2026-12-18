using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningTopicPractice.Models;
using Application.LearningTopicPractice.Validation;

namespace Application.LearningTopicPractice.Commands.AbandonLearningTopicPracticeSession;

public sealed class AbandonLearningTopicPracticeSessionCommandHandler(ICurrentUser current,
    ILearningTopicPracticeRepository repository, TimeProvider clock)
{
    public async Task<LearningTopicPracticeSessionDto> Handle(AbandonLearningTopicPracticeSessionCommand command, CancellationToken ct)
    {
        LearningTopicPracticeValidation.Id(command.ProfileId);
        LearningTopicPracticeValidation.Id(command.SessionId);
        LearningTopicPracticeValidation.Version(command.Version);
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
        return LearningTopicPracticeSessionDto.From(session);
    }
}
