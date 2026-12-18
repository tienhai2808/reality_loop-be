using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Application.ListeningPractice.Models;
using Application.ListeningPractice.Validation;
using Domain.ListeningPractice;

namespace Application.ListeningPractice.Commands.AnswerListeningPracticeQuestion;

public sealed class AnswerListeningPracticeQuestionCommandHandler(ICurrentUser current,
    IListeningPracticeRepository repository, TimeProvider clock)
{
    public async Task<ListeningPracticeSessionDto> Handle(AnswerListeningPracticeQuestionCommand command, CancellationToken ct)
    {
        ListeningPracticeValidation.Id(command.ProfileId);
        ListeningPracticeValidation.Id(command.SessionId);
        ListeningPracticeValidation.Id(command.SessionItemId);
        ListeningPracticeValidation.Version(command.Version);
        if (command.SelectedOptionIndex is < 0 or >= ListeningPracticeQuestion.MaxOptions)
            throw new RequestValidationException("Selected option index must be between 0 and 3.");
        var session = await repository.FindOwnedAsync(current.UserId, command.ProfileId, command.SessionId, ct)
            ?? throw new NotFoundException("Practice session was not found.");
        if (session.Version != command.Version)
            throw new ConflictException("The practice session changed. Reload it before retrying.");
        var item = session.Items.SingleOrDefault(x => x.Id == command.SessionItemId)
            ?? throw new NotFoundException("Practice question was not found in this session.");
        var now = clock.GetUtcNow();
        if (now < session.UpdatedAt) now = session.UpdatedAt;
        try { session.Answer(item.Id, command.SelectedOptionIndex, now); }
        catch (ArgumentException ex) { throw new RequestValidationException(ex.Message); }
        catch (InvalidOperationException ex) { throw new ConflictException(ex.Message); }
        catch (OverflowException) { throw new ConflictException("The practice session version cannot be incremented."); }
        await repository.SaveAnswerAsync(current.UserId, session, item, command.Version, ct);
        return ListeningPracticeSessionDto.From(session);
    }
}
