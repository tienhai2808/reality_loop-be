using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.ListeningPractice.Models;
using Application.ListeningPractice.Validation;
using Domain.LearningProgress;
using Domain.ListeningPractice;

namespace Application.ListeningPractice.Commands.CreateListeningPracticeSession;

public sealed class CreateListeningPracticeSessionCommandHandler(ICurrentUser current,
    IListeningPracticeRepository repository, IIdGenerator ids, TimeProvider clock)
{
    public async Task<ListeningPracticeSessionDto> Handle(CreateListeningPracticeSessionCommand command, CancellationToken ct)
    {
        ListeningPracticeValidation.Id(command.ProfileId);
        ListeningPracticeValidation.QuestionCount(command.QuestionCount);
        if (command.RequestId == Guid.Empty) throw new RequestValidationException("A nonempty request ID is required.");
        var code = CatalogQueryValidation.Code(command.TopicCode);
        var existing = await repository.FindRequestAsync(current.UserId, command.ProfileId, command.RequestId, code, command.QuestionCount, ct);
        if (existing is not null) return ListeningPracticeSessionDto.From(existing);
        var context = await repository.GetContextAsync(current.UserId, command.ProfileId, code, ct)
            ?? throw new NotFoundException("Learning profile, enabled language or published learning topic was not found.");
        var candidates = await repository.SampleAsync(context.Topic.Id, command.QuestionCount, ct);
        if (candidates.Count < command.QuestionCount)
            throw new RequestValidationException("This topic has insufficient audio-backed items with unambiguous written choices for the requested practice.");
        var questions = candidates.Select(candidate =>
        {
            var options = candidate.Distractors.Where(text => !string.Equals(text, candidate.Item.DisplayText, StringComparison.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase).Take(3).Append(candidate.Item.DisplayText).ToArray();
            if (options.Length < ListeningPracticeQuestion.MinOptions)
                throw new RequestValidationException("This topic has insufficient distinct written choices for listening practice.");
            Random.Shared.Shuffle(options);
            return ListeningPracticeQuestion.Create(ids.NewId(), context.Topic, candidate.Item, candidate.Entry, context.Language, options);
        }).ToArray();
        var now = new[] { clock.GetUtcNow(), context.Profile.UpdatedAt, context.Language.UpdatedAt,
            context.Topic.UpdatedAt, questions.Max(question => question.SourceUpdatedAt) }.Max();
        var session = ListeningPracticeSession.Create(ids.NewId(), command.RequestId, context.Profile, context.Topic, context.Language, questions, now);
        var progress = ListeningTopicProgress.Create(ids.NewId(), context.Profile, context.Topic, context.Language, now);
        // Repository resolves the unique-request race by returning the already committed snapshot.
        var saved = await repository.CreateAsync(current.UserId, code, session, progress, ct);
        return ListeningPracticeSessionDto.From(saved);
    }
}
