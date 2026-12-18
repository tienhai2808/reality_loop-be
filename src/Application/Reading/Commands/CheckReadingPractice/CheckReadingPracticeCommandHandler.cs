using System.Globalization;
using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.Reading.Models;
using Domain.Reading;

namespace Application.Reading.Commands.CheckReadingPractice;

public sealed class CheckReadingPracticeCommandHandler(IReadingReadRepository repository)
{
    public async Task<ReadingPracticeResultDto> Handle(CheckReadingPracticeCommand command, CancellationToken ct)
    {
        var language = CatalogQueryValidation.Language(command.LanguageCode);
        var code = CatalogQueryValidation.Code(command.PassageCode);
        var locale = CatalogQueryValidation.Locale(command.Locale);
        if (command.PassageVersion <= 0) throw new RequestValidationException("A positive passage version is required.");
        if (command.Answers is null || command.Answers.Count is < 1 or > ReadingPracticeLimits.MaxAnswers)
            throw new RequestValidationException($"Submit between 1 and {ReadingPracticeLimits.MaxAnswers} answers.");
        var ids = new long[command.Answers.Count];
        var locales = new string[command.Answers.Count];
        for (var index = 0; index < command.Answers.Count; index++)
        {
            var answer = command.Answers[index];
            if (answer is null || answer.QuestionId is null || answer.QuestionId.Length > 19 ||
                !long.TryParse(answer.QuestionId, NumberStyles.None, CultureInfo.InvariantCulture, out ids[index]) || ids[index] <= 0 ||
                answer.Version <= 0 || answer.TranslationVersion <= 0 || answer.SelectedOptionIndex is < 0 or >= ReadingQuestion.MaxOptions)
                throw new RequestValidationException("Answers require a positive question ID, revisions and a valid selected option index.");
            locales[index] = CatalogQueryValidation.Language(answer.TranslationLocale);
            if (locales[index] != locale && locales[index] != "en")
                throw new RequestValidationException("The answer translation locale must match the requested locale or its English fallback.");
        }
        if (ids.Distinct().Count() != ids.Length)
            throw new RequestValidationException("Each reading question can be submitted only once in a batch.");
        var context = await repository.GetAnswerContextAsync(language, code, ids, locales.Distinct(StringComparer.Ordinal).ToArray(), ct)
            ?? throw new NotFoundException("Reading passage was not found.");
        if (context.PassageVersion != command.PassageVersion)
            throw Changed();
        var sources = context.Sources.Where(source => source.Translation != null)
            .ToDictionary(source => (source.Question.Id, source.Translation!.Locale));
        var results = new List<ReadingAnswerResultDto>(ids.Length);
        for (var index = 0; index < ids.Length; index++)
        {
            var input = command.Answers[index];
            if (!sources.TryGetValue((ids[index], locales[index]), out var source))
                throw new NotFoundException("A reading question or issued translation is no longer available in this passage.");
            var question = source.Question;
            var translation = source.Translation!;
            var choices = translation.Options;
            if (question.PassageVersion != context.PassageVersion || question.Version != input.Version ||
                translation.QuestionVersion != question.Version || translation.Version != input.TranslationVersion || choices.Length != question.Options.Length)
                throw Changed();
            if (input.SelectedOptionIndex >= choices.Length)
                throw new RequestValidationException("Selected option index is outside this question's choice list.");
            results.Add(new ReadingAnswerResultDto(question.Id.ToString(CultureInfo.InvariantCulture), question.Code,
                input.SelectedOptionIndex, question.CorrectOptionIndex, input.SelectedOptionIndex == question.CorrectOptionIndex,
                choices[input.SelectedOptionIndex], choices[question.CorrectOptionIndex], translation.Explanation, translation.Locale,
                question.Version, translation.Version));
        }
        return new ReadingPracticeResultDto(context.PassageId.ToString(CultureInfo.InvariantCulture), context.PassageVersion, locale, results);
    }

    private static ConflictException Changed() => new("The reading content changed. Reload the passage and questions before submitting again.");
}
