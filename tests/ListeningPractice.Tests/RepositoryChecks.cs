using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.LearningProgress;
using Domain.ListeningPractice;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ListeningPractice.Tests;

internal static class RepositoryChecks
{
    public static async Task RunAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = scope.ServiceProvider.GetRequiredService<IListeningPracticeRepository>();
        var ids = scope.ServiceProvider.GetRequiredService<IIdGenerator>();
        var now = services.GetRequiredService<TestClock>().GetUtcNow();
        async Task<(ListeningPracticeSession Session, ListeningTopicProgress Progress)> New(long? firstId = null)
        {
            var context = (await repository.GetContextAsync(7000, 7002, "phone-numbers", default))!;
            var candidates = await repository.SampleAsync(context.Topic.Id, 5, default);
            var questions = candidates.Select((candidate, index) => ListeningPracticeQuestion.Create(
                index == 0 && firstId.HasValue ? firstId.Value : ids.NewId(), context.Topic, candidate.Item, candidate.Entry,
                context.Language, candidate.Distractors.Distinct(StringComparer.OrdinalIgnoreCase).Take(3)
                    .Append(candidate.Item.DisplayText).ToArray())).ToArray();
            return (ListeningPracticeSession.Create(ids.NewId(), Guid.NewGuid(), context.Profile, context.Topic, context.Language, questions, now),
                ListeningTopicProgress.Create(ids.NewId(), context.Profile, context.Topic, context.Language, now));
        }
        Task<ListeningPracticeSession> Insert((ListeningPracticeSession Session, ListeningTopicProgress Progress) value, long user = 7000) =>
            repository.CreateAsync(user, "phone-numbers", value.Session, value.Progress, default);
        async Task Absent(ListeningPracticeSession session)
        {
            db.ChangeTracker.Clear();
            Check.That(!await db.ListeningPracticeSessions.AnyAsync(row => row.Id == session.Id) &&
                !await db.ListeningPracticeSessionItems.AnyAsync(row => row.SessionId == session.Id), "Failed creation rolls back root and child batch.");
        }
        async Task Reject(Func<Task> action, string reason)
        {
            try { await action(); }
            catch (ConflictException) { Check.That(true, reason); return; }
            throw new InvalidOperationException(reason);
        }
        var forbidden = await New();
        await Reject(() => Insert(forbidden, 8000), "Create must recheck owner at the write.");
        await Absent(forbidden.Session);
        var staleItem = await New();
        var itemId = staleItem.Session.Items.First().LearningTopicItemId;
        await db.LearningTopicItems.Where(row => row.Id == itemId).ExecuteUpdateAsync(set => set.SetProperty(row => row.Version, row => row.Version + 1));
        await Reject(() => Insert(staleItem), "Revised topic item after sampling must reject creation.");
        await Absent(staleItem.Session);
        var staleWord = await New();
        var entryId = staleWord.Session.Items.First().VocabularyEntryId;
        await db.VocabularyEntries.Where(row => row.Id == entryId).ExecuteUpdateAsync(set => set.SetProperty(row => row.Version, row => row.Version + 1));
        await Reject(() => Insert(staleWord), "Revised vocabulary after sampling must reject creation.");
        await Absent(staleWord.Session);
        var unpublished = await New();
        entryId = unpublished.Session.Items.First().VocabularyEntryId;
        await db.VocabularyEntries.Where(row => row.Id == entryId).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, false));
        await Reject(() => Insert(unpublished), "Unpublished vocabulary after sampling must reject creation.");
        await Absent(unpublished.Session);
        await db.VocabularyEntries.Where(row => row.Id == entryId).ExecuteUpdateAsync(set => set.SetProperty(row => row.IsPublished, true));
        var missingAudio = await New();
        entryId = missingAudio.Session.Items.First().VocabularyEntryId;
        var originalAudio = missingAudio.Session.Items.First().AudioUrl;
        // Deliberately bypass revision discipline to prove audio itself is rechecked at the INSERT.
        await db.VocabularyEntries.Where(row => row.Id == entryId).ExecuteUpdateAsync(set => set.SetProperty(row => row.AudioUrl, (string?)null));
        await Reject(() => Insert(missingAudio), "Audio removed after sampling must reject creation even if a writer forgot to increment revision.");
        await Absent(missingAudio.Session);
        await db.VocabularyEntries.Where(row => row.Id == entryId).ExecuteUpdateAsync(set => set.SetProperty(row => row.AudioUrl, "https://audio.test.invalid/replaced.mp3"));
        await Reject(() => Insert(missingAudio), "Changed audio URL must reject a stale issued snapshot.");
        await Absent(missingAudio.Session);
        await db.VocabularyEntries.Where(row => row.Id == entryId).ExecuteUpdateAsync(set => set.SetProperty(row => row.AudioUrl, originalAudio));
        var staleTopic = await New();
        var topicId = staleTopic.Session.LearningTopicId;
        await db.LearningTopics.Where(row => row.Id == topicId).ExecuteUpdateAsync(set => set.SetProperty(row => row.Version, row => row.Version + 1));
        await Reject(() => Insert(staleTopic), "Topic revision after sampling must reject creation.");
        await Absent(staleTopic.Session);
        var locale = await New();
        await db.LearningProfiles.Where(row => row.Id == 7002).ExecuteUpdateAsync(set => set.SetProperty(row => row.ExplanationLanguage, "en"));
        await Reject(() => Insert(locale), "Profile explanation locale must be rechecked at creation.");
        await Absent(locale.Session);
        await db.LearningProfiles.Where(row => row.Id == 7002).ExecuteUpdateAsync(set => set.SetProperty(row => row.ExplanationLanguage, "vi"));
        var disabled = await New();
        await db.Languages.Where(row => row.Code == "de").ExecuteUpdateAsync(set => set.SetProperty(row => row.IsEnabled, false));
        await Reject(() => Insert(disabled), "Language disabled after sampling must reject creation.");
        await Absent(disabled.Session);
        await db.Languages.Where(row => row.Code == "de").ExecuteUpdateAsync(set => set.SetProperty(row => row.IsEnabled, true));
        var good = await New();
        await Insert(good); db.ChangeTracker.Clear();
        var broken = await New(good.Session.Items.First().Id);
        await Reject(() => Insert(broken), "A child identifier collision must reject the whole insert batch.");
        await Absent(broken.Session);
        Check.That(await db.ListeningPracticeSessionItems.CountAsync(row => row.SessionId == good.Session.Id) == 5, "Rejected batch preserves pre-existing children.");
        var snapshot = (await repository.FindOwnedAsync(7000, 7002, good.Session.Id, default))!;
        var first = snapshot.Items.First(); snapshot.Answer(first.Id, first.CorrectOptionIndex, now);
        await Reject(() => repository.SaveAnswerAsync(8000, snapshot, first, 1, default), "Answer rechecks ownership in root CAS.");
        await repository.SaveAnswerAsync(7000, snapshot, first, 1, default);
        await Reject(() => repository.SaveAnswerAsync(7000, snapshot, first, 1, default), "Already consumed root version rejects a second write.");
        var terminal = (await repository.FindOwnedAsync(7000, 7002, good.Session.Id, default))!;
        terminal.Abandon(now);
        await Reject(() => repository.SaveAbandonAsync(8000, terminal, 2, default), "Abandon rechecks ownership at its conditional write.");
        // Exercise the child-CAS failure AFTER Domain has prepared completion and progress receipt.
        var final = (await repository.FindOwnedAsync(7000, 7002, good.Session.Id, default))!;
        foreach (var question in final.Items.Where(row => row.AnsweredAt == null).Take(3))
        {
            var version = final.Version;
            final.Answer(question.Id, question.CorrectOptionIndex, now);
            await repository.SaveAnswerAsync(7000, final, question, version, default);
        }
        var last = final.Items.Single(row => row.AnsweredAt == null);
        var expected = final.Version;
        final.Answer(last.Id, last.CorrectOptionIndex, now);
        var before = await db.ListeningTopicProgress.AsNoTracking().SingleAsync(row => row.LearningProfileId == 7002 && row.LearningTopicId == topicId);
        await db.ListeningPracticeSessionItems.Where(row => row.Id == last.Id).ExecuteUpdateAsync(set => set
            .SetProperty(row => row.SelectedOptionIndex, (int?)last.CorrectOptionIndex).SetProperty(row => row.AnsweredAt, (DateTimeOffset?)now)
            .SetProperty(row => row.UpdatedAt, now).SetProperty(row => row.Version, 2L));
        await Reject(() => repository.SaveAnswerAsync(7000, final, last, expected, default), "Failed final child CAS must roll back completion and receipt.");
        var after = await db.ListeningTopicProgress.AsNoTracking().SingleAsync(row => row.Id == before.Id);
        var root = await db.ListeningPracticeSessions.AsNoTracking().SingleAsync(row => row.Id == final.Id);
        Check.That(root.Status == ListeningPracticeSessionStatus.InProgress && root.Version == expected && root.ProgressRecordedAt == null &&
            after.Version == before.Version && after.CompletedSessionCount == before.CompletedSessionCount, "Failed final write rolls back root, receipt and summary.");
        // Repair the simulated out-of-band child writer and verify a fresh aggregate can complete exactly once.
        await db.ListeningPracticeSessionItems.Where(row => row.Id == last.Id).ExecuteUpdateAsync(set => set
            .SetProperty(row => row.SelectedOptionIndex, (int?)null).SetProperty(row => row.AnsweredAt, (DateTimeOffset?)null)
            .SetProperty(row => row.UpdatedAt, row => row.CreatedAt).SetProperty(row => row.Version, 1L));
        var fresh = (await repository.FindOwnedAsync(7000, 7002, good.Session.Id, default))!;
        var freshLast = fresh.Items.Single(row => row.AnsweredAt == null);
        fresh.Answer(freshLast.Id, freshLast.CorrectOptionIndex, now);
        await repository.SaveAnswerAsync(7000, fresh, freshLast, expected, default);
        after = await db.ListeningTopicProgress.AsNoTracking().SingleAsync(row => row.Id == before.Id);
        Check.That(after.CompletedSessionCount == before.CompletedSessionCount + 1 && fresh.ProgressRecordedAt != null, "Reload after rollback records exactly one successful completion.");
    }
}
