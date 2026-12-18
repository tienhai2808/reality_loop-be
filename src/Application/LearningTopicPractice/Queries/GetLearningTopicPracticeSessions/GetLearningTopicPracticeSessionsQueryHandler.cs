using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.Common.Validation;
using Application.LearningTopicPractice.Models;
using Application.LearningTopicPractice.Validation;

namespace Application.LearningTopicPractice.Queries.GetLearningTopicPracticeSessions;

public sealed class GetLearningTopicPracticeSessionsQueryHandler(ICurrentUser current, ILearningTopicPracticeRepository repository)
{
    public Task<LearningTopicPracticeSessionPage> Handle(GetLearningTopicPracticeSessionsQuery query, CancellationToken ct)
    {
        LearningTopicPracticeValidation.Id(query.ProfileId);
        if (query.Status is { } status && !Enum.IsDefined(status))
            throw new RequestValidationException("Unknown learning topic practice session status.");
        var before = LearningTopicPracticeValidation.Page(query.PageSize, query.Before);
        var code = query.TopicCode is null ? null : CatalogQueryValidation.Code(query.TopicCode);
        return repository.GetPageAsync(current.UserId, query.ProfileId, code, query.Status, query.PageSize, before, ct);
    }
}
