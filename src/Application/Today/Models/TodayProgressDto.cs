using Application.LearningProgress.Models;

namespace Application.Today.Models;

public sealed record TodayProgressDto(TodayCatalogProgressDto WritingSystems, TodayCatalogProgressDto Grammar,
    LearningTopicProgressSummaryDto LearningTopics, ListeningTopicProgressSummaryDto Listening, ReadingPassageProgressSummaryDto Reading);
