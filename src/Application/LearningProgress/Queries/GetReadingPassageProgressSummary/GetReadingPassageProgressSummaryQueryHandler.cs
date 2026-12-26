using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningProgress.Models;
using Application.ReadingPractice.Validation;

namespace Application.LearningProgress.Queries.GetReadingPassageProgressSummary;

public sealed class GetReadingPassageProgressSummaryQueryHandler(ICurrentUser current, IReadingPassageProgressRepository repository)
{
    public async Task<ReadingPassageProgressSummaryDto> Handle(GetReadingPassageProgressSummaryQuery query, CancellationToken ct)
    {
        ReadingPracticeValidation.Id(query.ProfileId);
        return await repository.GetSummaryAsync(current.UserId, query.ProfileId, ct);
    }
}
