namespace Application.Reading.Models;

public sealed record ReadingAnswerResultDto(string QuestionId, string Code, int SelectedOptionIndex,
    int CorrectOptionIndex, bool IsCorrect, string SelectedAnswer, string CorrectAnswer, string Explanation,
    string TranslationLocale, long Version, long TranslationVersion);
