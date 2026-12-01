using Application.LearningProgress.Models;

namespace Application.LearningProgress.Queries.GetGrammarPointProgressPage;

public sealed record GetGrammarPointProgressPageQuery(long ProfileId, GrammarPointLearningState? Status = null,
    int PageSize = 100, string? After = null);
