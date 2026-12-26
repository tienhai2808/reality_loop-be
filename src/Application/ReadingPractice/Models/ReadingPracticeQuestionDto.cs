using Domain.ReadingPractice;

namespace Application.ReadingPractice.Models;

public sealed record ReadingPracticeQuestionDto(string Id, string ReadingQuestionId, string QuestionCode,
    int Position, string Prompt, IReadOnlyList<string> Options, string TranslationLocale, long QuestionVersion,
    long TranslationVersion, int? SelectedOptionIndex, int? CorrectOptionIndex, bool? IsCorrect,
    string? Explanation, DateTimeOffset? AnsweredAt)
{
    public static ReadingPracticeQuestionDto From(ReadingPracticeSessionItem item) => new(
        item.Id.ToString(), item.ReadingQuestionId.ToString(), item.QuestionCode, item.Position, item.Prompt,
        item.Options, item.TranslationLocale, item.QuestionVersion, item.TranslationVersion, item.SelectedOptionIndex,
        item.AnsweredAt.HasValue ? item.CorrectOptionIndex : null, item.IsCorrect,
        item.AnsweredAt.HasValue ? item.Explanation : null, item.AnsweredAt);
}
