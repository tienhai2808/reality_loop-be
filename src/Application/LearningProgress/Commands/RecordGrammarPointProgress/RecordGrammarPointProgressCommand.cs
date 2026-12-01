using Application.LearningProgress.Models;

namespace Application.LearningProgress.Commands.RecordGrammarPointProgress;

public sealed record RecordGrammarPointProgressCommand(long ProfileId, long PointId,
    GrammarPointProgressAction Action, long Version);
