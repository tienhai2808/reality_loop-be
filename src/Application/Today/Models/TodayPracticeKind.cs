namespace Application.Today.Models;

// Navigation discriminator for the existing practice modules; never persisted.
public enum TodayPracticeKind
{
    WritingSystem,
    Grammar,
    LearningTopic,
    Listening,
    Reading
}
