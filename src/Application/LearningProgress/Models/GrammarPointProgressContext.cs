using Domain.Grammar;
using Domain.Languages;
using Domain.LearningProfiles;
using Domain.LearningProgress;

namespace Application.LearningProgress.Models;

public sealed record GrammarPointProgressContext(LearningProfile Profile, Language Language,
    GrammarPoint Point, GrammarPointProgress? Progress);
