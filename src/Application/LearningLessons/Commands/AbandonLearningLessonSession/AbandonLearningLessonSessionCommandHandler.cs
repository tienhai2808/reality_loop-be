using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningLessons.Models;
using Application.LearningLessons.Validation;

namespace Application.LearningLessons.Commands.AbandonLearningLessonSession;

public sealed class AbandonLearningLessonSessionCommandHandler(ICurrentUser current, ILearningLessonRepository repository, TimeProvider clock)
{
    public async Task<LearningLessonSessionSummaryDto> Handle(AbandonLearningLessonSessionCommand command, CancellationToken ct)
    {
        LearningLessonValidation.Id(command.ProfileId); LearningLessonValidation.Id(command.SessionId); LearningLessonValidation.Version(command.Version);
        var session = await repository.FindOwnedAsync(current.UserId, command.ProfileId, command.SessionId, ct)
            ?? throw new NotFoundException("Lesson session was not found.");
        if (session.Version != command.Version) throw new ConflictException("The lesson session changed. Reload before retrying.");
        var now = clock.GetUtcNow(); if (now < session.UpdatedAt) now = session.UpdatedAt;
        try { session.Abandon(now); }
        catch (InvalidOperationException error) { throw new ConflictException(error.Message); }
        catch (OverflowException) { throw new ConflictException("The lesson version cannot be incremented."); }
        await repository.SaveAbandonAsync(current.UserId, session, command.Version, ct);
        return LearningLessonSessionSummaryDto.From(session);
    }
}
