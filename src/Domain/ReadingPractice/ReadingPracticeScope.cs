using Domain.Languages;
using Domain.LearningProfiles;
using Domain.Reading;

namespace Domain.ReadingPractice;

internal static class ReadingPracticeScope
{
    internal static bool SupportsLocale(string requested, string actual) => actual == requested || actual == "en";

    internal static void Validate(LearningProfile profile, ReadingPassage passage, Language language, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(passage);
        ArgumentNullException.ThrowIfNull(language);
        if (profile.TargetLanguage != language.Code || passage.LanguageId != language.Id)
            throw new ArgumentException("The passage and language must match the learning profile's target language.");
        if (!language.IsEnabled || !passage.IsPublished)
            throw new ArgumentException("Starting practice requires a published passage and an enabled language.");
        if (now < profile.UpdatedAt || now < passage.UpdatedAt || now < language.UpdatedAt)
            throw new ArgumentException("Practice cannot precede its profile or catalog sources.", nameof(now));
    }
}
