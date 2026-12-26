using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningProgress.Models;
using Application.ReadingPractice.Validation;

namespace Application.LearningProgress.Queries.GetReadingPassageProgress;

public sealed class GetReadingPassageProgressQueryHandler(ICurrentUser current, IReadingPassageProgressRepository repository)
{
    public async Task<ReadingPassageProgressDto> Handle(GetReadingPassageProgressQuery query, CancellationToken ct)
    {
        ReadingPracticeValidation.Id(query.ProfileId);
        ReadingPracticeValidation.Id(query.PassageId);
        return await repository.GetPassageAsync(current.UserId, query.ProfileId, query.PassageId, ct)
            ?? throw new NotFoundException("Learning profile or passage was not found.");
    }
}
