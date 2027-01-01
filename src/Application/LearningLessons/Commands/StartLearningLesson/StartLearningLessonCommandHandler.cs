using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningLessons.Models;
using Application.LearningLessons.Validation;
using Domain.LearningLessons;
using Domain.LearningProgress;

namespace Application.LearningLessons.Commands.StartLearningLesson;

public sealed class StartLearningLessonCommandHandler(ICurrentUser current, ILearningLessonRepository repository, IIdGenerator ids, TimeProvider clock)
{
    public async Task<StartLearningLessonResult> Handle(StartLearningLessonCommand command, CancellationToken ct)
    {
        LearningLessonValidation.Id(command.ProfileId); LearningLessonValidation.Id(command.LessonId);
        LearningLessonValidation.Version(command.LessonVersion);
        if (command.RequestId == Guid.Empty) throw new RequestValidationException("A nonempty request ID is required.");
        var existing = await repository.FindRequestAsync(current.UserId, command.ProfileId, command.RequestId, ct);
        if (existing is not null)
        {
            if (existing.LearningLessonId != command.LessonId || existing.LessonVersion != command.LessonVersion)
                throw new ConflictException("This request ID was already used for another lesson edition.");
            var presentation = await repository.GetPlanAsync(current.UserId, command.ProfileId, existing.LearningLessonId, existing.ExplanationLanguage, ct);
            return new(LearningLessonSessionDto.From(existing, presentation), false);
        }
        var plan = await repository.GetPlanAsync(current.UserId, command.ProfileId, command.LessonId, null, ct)
            ?? throw new NotFoundException("Learning profile or published lesson hierarchy was not found.");
        if (plan.Lesson.Version != command.LessonVersion) throw new ConflictException("The lesson changed. Reload it before starting.");
        if (!plan.CanStart) throw new ConflictException("The lesson needs 1–100 published activities with available sources and matching handwriting templates.");
        var now = new[] { clock.GetUtcNow(), plan.Profile.UpdatedAt, plan.Language.UpdatedAt, plan.Course.UpdatedAt,
            plan.Unit.UpdatedAt, plan.Lesson.UpdatedAt, plan.Translation?.UpdatedAt ?? plan.Lesson.UpdatedAt, plan.Snapshots.Max(row => row.SourceUpdatedAt) }.Max();
        var session = LearningLessonSession.Create(ids.NewId(), command.RequestId, plan.Profile, plan.Language, plan.Course,
            plan.Unit, plan.Lesson, plan.Translation, plan.Snapshots.Select(row => row.WithId(ids.NewId())).ToArray(), now);
        var progress = LearningLessonProgress.Create(ids.NewId(), plan.Profile, plan.Language, plan.Course, plan.Unit, plan.Lesson, now);
        var saved = await repository.CreateAsync(current.UserId, session, progress, ct);
        return new(LearningLessonSessionDto.From(saved, plan), saved.Id == session.Id);
    }
}
