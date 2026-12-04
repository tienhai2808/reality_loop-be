using System.Globalization;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningTopics.Models;
using Domain.LearningTopics;

namespace Application.LearningTopics.Commands.CheckLearningTopicPractice;

public sealed class CheckLearningTopicPracticeCommandHandler(ILearningTopicRepository repository)
{
    public async Task<LearningTopicPracticeResultDto> Handle(CheckLearningTopicPracticeCommand command, CancellationToken ct)
    {
        var language = CatalogQueryValidation.Language(command.LanguageCode);
        var code = CatalogQueryValidation.Code(command.TopicCode);
        if (command.Answers is null || command.Answers.Count is < 5 or > 10)
            throw new RequestValidationException("Submit between 5 and 10 answers.");
        var ids = new List<long>(command.Answers.Count);
        foreach (var answer in command.Answers)
        {
            if (answer is null || answer.ItemId is null || answer.ItemId.Length > 19 ||
                !long.TryParse(answer.ItemId, NumberStyles.None, CultureInfo.InvariantCulture, out var id) || id <= 0 ||
                answer.Version <= 0 || answer.VocabularyVersion <= 0 || string.IsNullOrWhiteSpace(answer.Answer) ||
                answer.Answer.Length > LearningTopicItem.AnswerMaxLength || answer.Answer.Contains('\0'))
                throw new RequestValidationException("Answers require a positive item ID and revisions, with 1 to 200 characters of text.");
            ids.Add(id);
        }
        if (ids.Distinct().Count() != ids.Count)
            throw new RequestValidationException("Each item can appear only once in a practice submission.");
        var candidates = (await repository.GetAnswersAsync(language, code, ids.ToArray(), ct)).ToDictionary(row => row.Item.Id);
        if (candidates.Count != ids.Count) throw new NotFoundException("One or more practice items are no longer available in this topic.");
        var results = new List<LearningTopicAnswerDto>(ids.Count);
        for (var index = 0; index < ids.Count; index++)
        {
            var candidate = candidates[ids[index]];
            var answer = command.Answers[index];
            if (candidate.Item.Version != answer.Version || candidate.Entry.Version != answer.VocabularyVersion)
                throw new ConflictException("The learning content changed. Reload the topic before practicing again.");
            results.Add(new LearningTopicAnswerDto(candidate.Item.Id.ToString(), candidate.Item.DisplayText, answer.Answer.Trim(),
                candidate.Item.Accepts(answer.Answer, candidate.Entry), candidate.Entry.Reading ?? candidate.Entry.Term,
                candidate.Item.AcceptedAnswers, candidate.Entry.Term));
        }
        return new LearningTopicPracticeResultDto(results);
    }
}
