using Domain.ListeningPractice;

namespace Application.ListeningPractice.Models;

public sealed record ListeningPracticeQuestionDto(string Id, string LearningTopicItemId, string VocabularyEntryId,
    int Position, string AudioUrl, IReadOnlyList<string> Options, int? SelectedOptionIndex, int? CorrectOptionIndex,
    bool? IsCorrect, string? DisplayText, string? Term, string? Reading, DateTimeOffset? AnsweredAt)
{
    public static ListeningPracticeQuestionDto From(ListeningPracticeSessionItem item) => new(
        item.Id.ToString(), item.LearningTopicItemId.ToString(), item.VocabularyEntryId.ToString(), item.Position,
        item.AudioUrl, item.Options, item.SelectedOptionIndex, item.AnsweredAt.HasValue ? item.CorrectOptionIndex : null,
        item.IsCorrect, item.AnsweredAt.HasValue ? item.DisplayText : null, item.AnsweredAt.HasValue ? item.Term : null,
        item.AnsweredAt.HasValue ? item.Reading : null, item.AnsweredAt);
}
