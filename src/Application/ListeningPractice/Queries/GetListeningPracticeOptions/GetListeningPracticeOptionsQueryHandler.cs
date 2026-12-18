using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.ListeningPractice.Models;
using Application.ListeningPractice.Validation;

namespace Application.ListeningPractice.Queries.GetListeningPracticeOptions;

public sealed class GetListeningPracticeOptionsQueryHandler(ICurrentUser current, IListeningPracticeRepository repository)
{
    public async Task<ListeningPracticeOptionsDto> Handle(GetListeningPracticeOptionsQuery query, CancellationToken ct)
    {
        ListeningPracticeValidation.Id(query.ProfileId);
        return await repository.GetOptionsAsync(current.UserId, query.ProfileId, ct)
            ?? throw new NotFoundException("Learning profile or enabled language was not found.");
    }
}
