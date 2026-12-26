using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.ReadingPractice.Models;
using Application.ReadingPractice.Validation;
using Domain.LearningProgress;
using Domain.ReadingPractice;

namespace Application.ReadingPractice.Commands.CreateReadingPracticeSession;

public sealed class CreateReadingPracticeSessionCommandHandler(ICurrentUser current,
    IReadingPracticeRepository repository, IIdGenerator ids, TimeProvider clock)
{
    public async Task<ReadingPracticeSessionDto> Handle(CreateReadingPracticeSessionCommand command, CancellationToken ct)
    {
        ReadingPracticeValidation.Id(command.ProfileId);
        ReadingPracticeValidation.Version(command.PassageVersion);
        ReadingPracticeValidation.QuestionCount(command.QuestionCount);
        if (command.RequestId == Guid.Empty) throw new RequestValidationException("A nonempty request ID is required.");
        var code = CatalogQueryValidation.Code(command.PassageCode);
        var existing = await repository.FindRequestAsync(current.UserId, command.ProfileId, command.RequestId,
            code, command.PassageVersion, command.QuestionCount, ct);
        if (existing is not null) return ReadingPracticeSessionDto.From(existing);
        var context = await repository.GetContextAsync(current.UserId, command.ProfileId, code, ct)
            ?? throw new NotFoundException("Learning profile, enabled language or published reading passage was not found.");
        if (context.Passage.Version != command.PassageVersion)
            throw new ConflictException("The reading passage changed. Reload it before starting practice.");
        var candidates = await repository.SampleAsync(context.Passage.Id, context.Profile.ExplanationLanguage, command.QuestionCount, ct);
        if (candidates.Count < command.QuestionCount)
            throw new RequestValidationException("This passage has insufficient current, translated questions for the requested practice.");
        ReadingPracticeQuestion[] questions;
        try
        {
            questions = candidates.Select(candidate => ReadingPracticeQuestion.Create(ids.NewId(), context.Passage,
                candidate.Question, candidate.Translation)).ToArray();
        }
        catch (ArgumentException) { throw new ConflictException("The reading content changed. Reload it before starting practice."); }
        var now = new[] { clock.GetUtcNow(), context.Profile.UpdatedAt, context.Language.UpdatedAt,
            context.Passage.UpdatedAt, context.Translation?.UpdatedAt ?? context.Passage.UpdatedAt,
            questions.Max(question => question.SourceUpdatedAt) }.Max();
        var session = ReadingPracticeSession.Create(ids.NewId(), command.RequestId, context.Profile, context.Passage,
            context.Language, context.Translation, questions, now);
        var progress = ReadingPassageProgress.Create(ids.NewId(), context.Profile, context.Passage, context.Language, now);
        var saved = await repository.CreateAsync(current.UserId, code, session, progress, ct);
        return ReadingPracticeSessionDto.From(saved);
    }
}
