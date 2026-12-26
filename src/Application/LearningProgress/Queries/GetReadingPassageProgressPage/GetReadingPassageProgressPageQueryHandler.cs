using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningProgress.Models;
using Application.ReadingPractice.Validation;

namespace Application.LearningProgress.Queries.GetReadingPassageProgressPage;

public sealed class GetReadingPassageProgressPageQueryHandler(ICurrentUser current, IReadingPassageProgressRepository repository)
{
    public async Task<ReadingPassageProgressPage> Handle(GetReadingPassageProgressPageQuery query, CancellationToken ct)
    {
        ReadingPracticeValidation.Id(query.ProfileId);
        var cursor = CatalogQueryValidation.Page(query.PageSize, query.After);
        return await repository.GetPageAsync(current.UserId, query.ProfileId, query.PageSize, cursor, ct);
    }
}
