using Domain.ListeningPractice;

namespace Application.ListeningPractice.Models;

public sealed record ListeningPracticeSessionDto(ListeningPracticeSessionSummaryDto Session,
    IReadOnlyList<ListeningPracticeQuestionDto> Items)
{
    public static ListeningPracticeSessionDto From(ListeningPracticeSession session) => new(
        ListeningPracticeSessionSummaryDto.From(session), session.Items.OrderBy(item => item.Position)
            .Select(item => ListeningPracticeQuestionDto.From(item)).ToArray());
}
