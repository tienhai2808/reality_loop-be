using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningTopics.Models;

namespace Application.LearningTopics.Commands.CreateLearningTopicPractice;

public sealed class CreateLearningTopicPracticeCommandHandler(ILearningTopicRepository repository)
{
    public async Task<LearningTopicPracticeDto> Handle(CreateLearningTopicPracticeCommand command, CancellationToken ct)
    {
        if (command.QuestionCount is < 5 or > 10)
            throw new RequestValidationException("Question count must be between 5 and 10.");
        var candidates = await repository.SampleAsync(CatalogQueryValidation.Language(command.LanguageCode),
            CatalogQueryValidation.Code(command.TopicCode), command.QuestionCount, ct);
        if (candidates.Count < command.QuestionCount)
            throw new RequestValidationException("This topic does not have enough published items for the requested practice.");
        var questions = candidates.Select(candidate =>
        {
            var primary = candidate.Entry.Reading ?? candidate.Entry.Term;
            var distractors = candidates.Select(other => other.Entry.Reading ?? other.Entry.Term)
                .Where(answer => !candidate.Item.Accepts(answer, candidate.Entry)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
            if (distractors.Length == 0) throw new RequestValidationException("This topic has insufficient distinct readings for practice.");
            Random.Shared.Shuffle(distractors);
            var options = distractors.Take(3).Append(primary).ToArray();
            Random.Shared.Shuffle(options);
            return new LearningTopicPracticeQuestionDto(candidate.Item.Id.ToString(), candidate.Item.DisplayText,
                options, candidate.Item.Version, candidate.Entry.Version);
        }).ToArray();
        return new LearningTopicPracticeDto(questions);
    }
}
