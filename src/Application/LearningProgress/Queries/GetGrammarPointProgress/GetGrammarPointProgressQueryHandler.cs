using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningProgress.Models;
using Application.LearningProgress.Validation;

namespace Application.LearningProgress.Queries.GetGrammarPointProgress;

public sealed class GetGrammarPointProgressQueryHandler(ICurrentUser current, IGrammarPointProgressRepository repository)
{
    public async Task<GrammarPointProgressDto> Handle(GetGrammarPointProgressQuery query, CancellationToken ct)
    {
        LearningProgressValidation.Id(query.ProfileId);
        LearningProgressValidation.Id(query.PointId);
        return await repository.GetPointAsync(current.UserId, query.ProfileId, query.PointId, ct)
            ?? throw new NotFoundException("Learning profile or published grammar point was not found.");
    }
}
