using Domain.ReadingPractice;

namespace Application.ReadingPractice.Models;

public sealed record ReadingPracticeSessionDto(ReadingPracticeSessionSummaryDto Session, string Body,
    string? TranslatedBody, string? Notes, string? TranslationLocale, long? TranslationVersion,
    IReadOnlyList<ReadingPracticeQuestionDto> Items)
{
    public static ReadingPracticeSessionDto From(ReadingPracticeSession session) => new(
        ReadingPracticeSessionSummaryDto.From(session), session.Body, session.TranslatedBody, session.Notes,
        session.TranslationLocale, session.TranslationVersion,
        session.Items.OrderBy(item => item.Position).Select(ReadingPracticeQuestionDto.From).ToArray());
}
