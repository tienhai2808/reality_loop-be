using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningProgress.Models;
using Application.ListeningPractice.Validation;

namespace Application.LearningProgress.Queries.GetListeningTopicProgress;

public sealed class GetListeningTopicProgressQueryHandler(ICurrentUser current, IListeningTopicProgressRepository repository)
{
    public async Task<ListeningTopicProgressDto> Handle(GetListeningTopicProgressQuery query, CancellationToken ct)
    {
        ListeningPracticeValidation.Id(query.ProfileId);
        ListeningPracticeValidation.Id(query.TopicId);
        return await repository.GetTopicAsync(current.UserId, query.ProfileId, query.TopicId, ct)
            ?? throw new NotFoundException("Learning profile or topic was not found.");
    }
}
