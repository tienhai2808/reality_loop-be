using Domain.LearningTopicPractice;

namespace Application.LearningTopicPractice.Models;

public sealed record LearningTopicPracticeQuestionDto(string Id, string LearningTopicItemId, string VocabularyEntryId,
    int Position, string DisplayText, IReadOnlyList<string> Options, int? SelectedOptionIndex, int? CorrectOptionIndex,
    bool? IsCorrect, string? Term, string? ExpectedAnswer, IReadOnlyList<string>? AcceptedAnswers, DateTimeOffset? AnsweredAt)
{
    public static LearningTopicPracticeQuestionDto From(LearningTopicPracticeSessionItem item) => new(
        item.Id.ToString(), item.LearningTopicItemId.ToString(), item.VocabularyEntryId.ToString(), item.Position,
        item.DisplayText, item.Options, item.SelectedOptionIndex, item.AnsweredAt.HasValue ? item.CorrectOptionIndex : null,
        item.IsCorrect, item.AnsweredAt.HasValue ? item.Term : null, item.AnsweredAt.HasValue ? item.ExpectedAnswer : null,
        item.AnsweredAt.HasValue ? item.AcceptedAnswers : null, item.AnsweredAt);
}
