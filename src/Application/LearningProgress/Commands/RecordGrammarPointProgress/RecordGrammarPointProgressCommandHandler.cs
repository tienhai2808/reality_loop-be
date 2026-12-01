using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningProgress.Models;
using Application.LearningProgress.Validation;
using Domain.LearningProgress;

namespace Application.LearningProgress.Commands.RecordGrammarPointProgress;

public sealed class RecordGrammarPointProgressCommandHandler(ICurrentUser current,
    IGrammarPointProgressRepository repository, IIdGenerator ids, TimeProvider clock)
{
    public async Task<GrammarPointProgressDto> Handle(RecordGrammarPointProgressCommand command, CancellationToken ct)
    {
        LearningProgressValidation.Id(command.ProfileId);
        LearningProgressValidation.Id(command.PointId);
        LearningProgressValidation.Version(command.Version);
        if (!Enum.IsDefined(command.Action)) throw new RequestValidationException("Unknown learning progress action.");
        var context = await repository.FindContextAsync(current.UserId, command.ProfileId, command.PointId, ct)
            ?? throw new NotFoundException("Learning profile or published grammar point was not found.");
        if ((context.Progress?.Version ?? 0) != command.Version)
            throw new ConflictException("The learning progress changed. Reload this point before retrying.");
        if (context.Progress is null && command.Action == GrammarPointProgressAction.Restart)
            throw new RequestValidationException("A grammar point that has not been started cannot be restarted.");

        var now = clock.GetUtcNow();
        if (context.Progress is { } existing && now < existing.UpdatedAt) now = existing.UpdatedAt;
        GrammarPointProgress progress;
        try
        {
            progress = context.Progress ?? GrammarPointProgress.Create(ids.NewId(), context.Profile,
                context.Point, context.Language, now);
            switch (command.Action)
            {
                case GrammarPointProgressAction.Study: progress.RecordStudy(now); break;
                case GrammarPointProgressAction.Complete: progress.MarkCompleted(now); break;
                case GrammarPointProgressAction.Restart: progress.RestartLearning(now); break;
            }
        }
        catch (ArgumentException ex) { throw new RequestValidationException(ex.Message); }
        catch (OverflowException) { throw new ConflictException("The learning progress version cannot be advanced."); }

        await repository.SaveAsync(current.UserId, progress, command.Version, ct);
        return GrammarPointProgressDto.From(progress, context.Point.Code, context.Point.SortOrder);
    }
}
