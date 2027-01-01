namespace LearningLessons.Tests;

internal sealed class TestClock : TimeProvider
{
    private DateTimeOffset _now = new(2027, 1, 2, 0, 0, 0, TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow() => _now;
    public void Advance(TimeSpan by) => _now = _now.Add(by);
}
