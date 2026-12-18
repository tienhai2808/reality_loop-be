using Domain.Languages;
using Domain.LearningProfiles;
using Domain.LearningTopics;

namespace Domain.LearningTopicPractice;

internal static class LearningTopicPracticeScope
{
    internal static void Validate(LearningProfile profile, LearningTopic topic, Language language, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(topic);
        ArgumentNullException.ThrowIfNull(language);
        if (profile.TargetLanguage != language.Code || topic.LanguageId != language.Id)
            throw new ArgumentException("The topic and language must match the learning profile's target language.");
        if (!language.IsEnabled || !topic.IsPublished)
            throw new ArgumentException("Starting practice requires a published topic and an enabled language.");
        if (now < profile.UpdatedAt || now < topic.UpdatedAt || now < language.UpdatedAt)
            throw new ArgumentException("Practice cannot precede its profile or catalog sources.", nameof(now));
    }
}
