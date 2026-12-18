using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningTopicPractice.Models;
using Application.LearningTopicPractice.Validation;
using Domain.LearningProgress;
using Domain.LearningTopicPractice;

namespace Application.LearningTopicPractice.Commands.CreateLearningTopicPracticeSession;

public sealed class CreateLearningTopicPracticeSessionCommandHandler(ICurrentUser current,
    ILearningTopicPracticeRepository repository, IIdGenerator ids, TimeProvider clock)
{
    public async Task<LearningTopicPracticeSessionDto> Handle(CreateLearningTopicPracticeSessionCommand command, CancellationToken ct)
    {
        LearningTopicPracticeValidation.Id(command.ProfileId);
        LearningTopicPracticeValidation.QuestionCount(command.QuestionCount);
        if (command.RequestId == Guid.Empty) throw new RequestValidationException("A nonempty request ID is required.");
        var code = CatalogQueryValidation.Code(command.TopicCode);
        var existing = await repository.FindRequestAsync(current.UserId, command.ProfileId, command.RequestId, code, command.QuestionCount, ct);
        if (existing is not null) return LearningTopicPracticeSessionDto.From(existing);
        var context = await repository.GetContextAsync(current.UserId, command.ProfileId, code, ct)
            ?? throw new NotFoundException("Learning profile, enabled language or published learning topic was not found.");
        var candidates = await repository.SampleAsync(context.Topic.Id, command.QuestionCount, ct);
        if (candidates.Count < command.QuestionCount)
            throw new RequestValidationException("This topic has insufficient published items with distinct readings for the requested practice.");
        var questions = candidates.Select(candidate =>
        {
            var options = candidate.Distractors.Distinct(StringComparer.OrdinalIgnoreCase).Take(3)
                .Append(candidate.Entry.Reading ?? candidate.Entry.Term).ToArray();
            Random.Shared.Shuffle(options);
            return LearningTopicPracticeQuestion.Create(ids.NewId(), context.Topic, candidate.Item, candidate.Entry, context.Language, options);
        }).ToArray();
        var now = new[] { clock.GetUtcNow(), context.Profile.UpdatedAt, context.Language.UpdatedAt,
            context.Topic.UpdatedAt, questions.Max(question => question.SourceUpdatedAt) }.Max();
        var session = LearningTopicPracticeSession.Create(ids.NewId(), command.RequestId, context.Profile, context.Topic, context.Language, questions, now);
        var progress = LearningTopicProgress.Create(ids.NewId(), context.Profile, context.Topic, context.Language, now);
        // Repository resolves the unique-request race by returning the already committed snapshot.
        var saved = await repository.CreateAsync(current.UserId, code, session, progress, ct);
        return LearningTopicPracticeSessionDto.From(saved);
    }
}
