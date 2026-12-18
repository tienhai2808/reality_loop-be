namespace Application.Today.Models;

public sealed record TodayPracticeSessionDto(TodayPracticeKind Kind, string Id, string? ScopeId, string? ScopeCode,
    string? ScopeName, int QuestionCount, int AnsweredCount, long Version, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt)
{
    public int UnansweredCount => QuestionCount - AnsweredCount;
}
