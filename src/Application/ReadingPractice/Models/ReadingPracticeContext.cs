using Domain.Languages;
using Domain.LearningProfiles;
using Domain.Reading;

namespace Application.ReadingPractice.Models;

public sealed record ReadingPracticeContext(LearningProfile Profile, Language Language, ReadingPassage Passage,
    ReadingPassageTranslation? Translation);
