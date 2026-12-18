using Domain.LearningTopicPractice;

namespace Application.LearningTopicPractice.Models;

public sealed record LearningTopicPracticeSessionDto(LearningTopicPracticeSessionSummaryDto Session,
    IReadOnlyList<LearningTopicPracticeQuestionDto> Items)
{
    public static LearningTopicPracticeSessionDto From(LearningTopicPracticeSession session) => new(
        LearningTopicPracticeSessionSummaryDto.From(session), session.Items.OrderBy(item => item.Position)
            .Select(item => LearningTopicPracticeQuestionDto.From(item)).ToArray());
}
