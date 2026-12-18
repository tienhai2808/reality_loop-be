using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.LearningTopicPractice.Models;
using Application.LearningTopicPractice.Validation;

namespace Application.LearningTopicPractice.Queries.GetLearningTopicPracticeOptions;

public sealed class GetLearningTopicPracticeOptionsQueryHandler(ICurrentUser current, ILearningTopicPracticeRepository repository)
{
    public async Task<LearningTopicPracticeOptionsDto> Handle(GetLearningTopicPracticeOptionsQuery query, CancellationToken ct)
    {
        LearningTopicPracticeValidation.Id(query.ProfileId);
        return await repository.GetOptionsAsync(current.UserId, query.ProfileId, ct)
            ?? throw new NotFoundException("Learning profile or enabled language was not found.");
    }
}
