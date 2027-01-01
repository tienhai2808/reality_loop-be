using Application.LearningProfiles.Models;
using Application.VocabularyLearning.Models;

namespace Application.Today.Models;

public sealed record TodayOverviewDto(LearningProfileDto Profile, bool IsLanguageEnabled, DateTimeOffset AsOf,
    VocabularyLearningSummaryDto VocabularyReview, TodayProgressDto Progress,
    IReadOnlyList<TodayPracticeSessionDto> ContinueLearning, bool HasMoreContinueLearning, Application.LearningLessons.Models.LearningLessonNextDto? NextLesson = null);
