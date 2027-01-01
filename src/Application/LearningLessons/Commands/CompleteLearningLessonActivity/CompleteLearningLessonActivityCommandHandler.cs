using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningLessons.Models;
using Application.LearningLessons.Validation;
using Domain.Curriculum;
using Domain.LearningLessons;

namespace Application.LearningLessons.Commands.CompleteLearningLessonActivity;

public sealed class CompleteLearningLessonActivityCommandHandler(ICurrentUser current, ILearningLessonRepository repository, TimeProvider clock)
{
    public async Task<LearningLessonSessionDto> Handle(CompleteLearningLessonActivityCommand command, CancellationToken ct)
    {
        LearningLessonValidation.Id(command.ProfileId); LearningLessonValidation.Id(command.SessionId); LearningLessonValidation.Id(command.ItemId);
        LearningLessonValidation.Version(command.Version); LearningLessonValidation.OptionalId(command.ResultId); LearningLessonValidation.OptionalId(command.CharacterId);
        var session = await repository.FindOwnedAsync(current.UserId, command.ProfileId, command.SessionId, ct)
            ?? throw new NotFoundException("Lesson session was not found.");
        if (session.Version != command.Version) throw new ConflictException("The lesson session changed. Reload before retrying.");
        var item = session.Items.SingleOrDefault(row => row.Id == command.ItemId) ?? throw new NotFoundException("Activity was not found in this lesson session.");
        var study = item.Kind is LearningActivityKind.WritingSystemStudy or LearningActivityKind.PronunciationStudy or LearningActivityKind.VocabularyStudy
            or LearningActivityKind.GrammarStudy or LearningActivityKind.LearningTopicStudy or LearningActivityKind.ReadingStudy;
        if (study && (command.ResultId.HasValue || command.CharacterId.HasValue)) throw new RequestValidationException("Study acknowledgement has no practice result.");
        if (!study && !command.ResultId.HasValue) throw new RequestValidationException("A practice result ID is required.");
        if ((item.Kind == LearningActivityKind.HandwritingPractice) != command.CharacterId.HasValue && !study)
            throw new RequestValidationException("Only handwriting requires its graded character ID.");
        LearningLessonPracticeEvidence? evidence = null;
        try
        {
            if (!study) evidence = await repository.GetEvidenceAsync(current.UserId, item, command.ResultId!.Value, command.CharacterId, ct)
                ?? throw new NotFoundException("A module result owned by this profile was not found.");
            var now = clock.GetUtcNow(); if (now < session.UpdatedAt) now = session.UpdatedAt;
            if (study) session.AcknowledgeStudy(item.Id, now); else session.CompletePractice(item.Id, evidence!, now);
        }
        catch (ArgumentException error) { throw new RequestValidationException(error.Message); }
        catch (InvalidOperationException error) { throw new ConflictException(error.Message); }
        catch (OverflowException) { throw new ConflictException("The lesson version cannot be incremented."); }
        var plan = await repository.SaveCompletionAsync(current.UserId, session, item, command.Version, ct);
        return LearningLessonSessionDto.From(session, plan);
    }
}
