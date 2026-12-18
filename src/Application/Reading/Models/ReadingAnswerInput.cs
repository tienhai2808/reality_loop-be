namespace Application.Reading.Models;

public sealed record ReadingAnswerInput(string QuestionId, int SelectedOptionIndex, long Version,
    string TranslationLocale, long TranslationVersion);
