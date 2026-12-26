using Application.Common.Exceptions;
using Application.Common.Interfaces;
using Domain.LearningProgress;
using Domain.ReadingPractice;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ReadingPractice.Tests;

internal static class RepositoryChecks
{
    internal static async Task RunAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = scope.ServiceProvider.GetRequiredService<IReadingPracticeRepository>();
        var ids = scope.ServiceProvider.GetRequiredService<IIdGenerator>();
        var now = services.GetRequiredService<TestClock>().GetUtcNow();
        const string code = "work-cafe-shift";
        async Task<(ReadingPracticeSession Session, ReadingPassageProgress Progress)> New(long? firstId = null)
        {
            var context = (await repository.GetContextAsync(7000, 7002, code, default))!;
            var candidates = await repository.SampleAsync(context.Passage.Id, context.Profile.ExplanationLanguage, 5, default);
            var questions = candidates.Select((candidate, index) => ReadingPracticeQuestion.Create(
                index == 0 && firstId.HasValue ? firstId.Value : ids.NewId(), context.Passage, candidate.Question, candidate.Translation)).ToArray();
            return (ReadingPracticeSession.Create(ids.NewId(), Guid.NewGuid(), context.Profile, context.Passage, context.Language, context.Translation, questions, now),
                ReadingPassageProgress.Create(ids.NewId(), context.Profile, context.Passage, context.Language, now));
        }
        async Task Insert((ReadingPracticeSession Session, ReadingPassageProgress Progress) pair, long user = 7000) =>
            await repository.CreateAsync(user, code, pair.Session, pair.Progress, default);
        async Task Reject(Func<Task> operation, string message)
        {
            try { await operation(); }
            catch (ConflictException) { db.ChangeTracker.Clear(); Check.That(true, message); return; }
            throw new InvalidOperationException(message);
        }
        async Task Absent(ReadingPracticeSession root)
        {
            Check.That(!await db.ReadingPracticeSessions.AnyAsync(row => row.Id == root.Id) && !await db.ReadingPracticeSessionItems.AnyAsync(row => row.SessionId == root.Id),
                "Rejected create leaves neither root nor children.");
        }
        var owner = await New();
        await Reject(() => Insert(owner, 8000), "Create rechecks ownership before INSERT."); await Absent(owner.Session);
        var profile = await New();
        await db.LearningProfiles.Where(row => row.Id == 7002).ExecuteUpdateAsync(set => set.SetProperty(row => row.ExplanationLanguage, "en"));
        await Reject(() => Insert(profile), "Changed explanation language rejects the old snapshot."); await Absent(profile.Session);
        await db.LearningProfiles.Where(row => row.Id == 7002).ExecuteUpdateAsync(set => set.SetProperty(row => row.ExplanationLanguage, "vi"));
        var passage = await New(); var passageId = passage.Session.ReadingPassageId;
        await db.ReadingPassages.Where(row => row.Id == passageId).ExecuteUpdateAsync(set => set.SetProperty(row => row.Version, row => row.Version + 1));
        await Reject(() => Insert(passage), "Passage version is checked at the write."); await Absent(passage.Session);
        await db.ReadingPassages.Where(row => row.Id == passageId).ExecuteUpdateAsync(set => set.SetProperty(row => row.Version, passage.Session.PassageVersion));
        var question = await New(); var item = question.Session.Items.First();
        await db.ReadingQuestions.Where(row => row.Id == item.ReadingQuestionId).ExecuteUpdateAsync(set => set.SetProperty(row => row.PassageVersion, row => row.PassageVersion + 1));
        await Reject(() => Insert(question), "Stale source passage reference is checked at the write."); await Absent(question.Session);
        await db.ReadingQuestions.Where(row => row.Id == item.ReadingQuestionId).ExecuteUpdateAsync(set => set.SetProperty(row => row.PassageVersion, question.Session.PassageVersion));
        var translated = await New(); item = translated.Session.Items.First();
        await db.ReadingQuestionTranslations.Where(row => row.ReadingQuestionId == item.ReadingQuestionId && row.Locale == item.TranslationLocale)
            .ExecuteUpdateAsync(set => set.SetProperty(row => row.Version, row => row.Version + 1));
        await Reject(() => Insert(translated), "Question translation version is checked at the write."); await Absent(translated.Session);
        await db.ReadingQuestionTranslations.Where(row => row.ReadingQuestionId == item.ReadingQuestionId && row.Locale == item.TranslationLocale)
            .ExecuteUpdateAsync(set => set.SetProperty(row => row.Version, item.TranslationVersion));
        var arity = await New(); item = arity.Session.Items.First();
        await db.ReadingQuestionTranslations.Where(row => row.ReadingQuestionId == item.ReadingQuestionId && row.Locale == item.TranslationLocale)
            .ExecuteUpdateAsync(set => set.SetProperty(row => row.Options, new[] { "a", "b", "c" }));
        await Reject(() => Insert(arity), "Source translation choice arity is checked even without a version bump."); await Absent(arity.Session);
        await db.ReadingQuestionTranslations.Where(row => row.ReadingQuestionId == item.ReadingQuestionId && row.Locale == item.TranslationLocale)
            .ExecuteUpdateAsync(set => set.SetProperty(row => row.Options, item.Options));
        var text = await New();
        await db.ReadingPassageTranslations.Where(row => row.ReadingPassageId == passageId && row.Locale == text.Session.TranslationLocale)
            .ExecuteUpdateAsync(set => set.SetProperty(row => row.Version, row => row.Version + 1));
        await Reject(() => Insert(text), "Passage translation snapshot is checked before creation."); await Absent(text.Session);
        await db.ReadingPassageTranslations.Where(row => row.ReadingPassageId == passageId && row.Locale == text.Session.TranslationLocale)
            .ExecuteUpdateAsync(set => set.SetProperty(row => row.Version, text.Session.TranslationVersion!.Value));
        Check.That(!await db.ReadingPassageProgress.AnyAsync(row => row.LearningProfileId == 7002 && row.ReadingPassageId == passageId), "Rejected creates leave no empty summary.");
        var good = await New(); await Insert(good); db.ChangeTracker.Clear();
        var collision = await New(good.Session.Items.First().Id);
        await Reject(() => Insert(collision), "A child identifier collision rolls back the inserted root and progress initialization."); await Absent(collision.Session);
        var snapshot = (await repository.FindOwnedAsync(7000, 7002, good.Session.Id, default))!;
        var first = snapshot.Items.First(); snapshot.Answer(first.Id, first.CorrectOptionIndex, now);
        await Reject(() => repository.SaveAnswerAsync(8000, snapshot, first, 1, default), "Answer rechecks ownership in root CAS.");
        await repository.SaveAnswerAsync(7000, snapshot, first, 1, default);
        await Reject(() => repository.SaveAnswerAsync(7000, snapshot, first, 1, default), "A consumed root version rejects a duplicate write.");
        var abandoned = (await repository.FindOwnedAsync(7000, 7002, good.Session.Id, default))!; abandoned.Abandon(now);
        await Reject(() => repository.SaveAbandonAsync(8000, abandoned, 2, default), "Abandon rechecks ownership at the write.");
        var final = (await repository.FindOwnedAsync(7000, 7002, good.Session.Id, default))!;
        foreach (var child in final.Items.Where(row => row.AnsweredAt == null).Take(3))
        {
            var version = final.Version; final.Answer(child.Id, child.CorrectOptionIndex, now);
            await repository.SaveAnswerAsync(7000, final, child, version, default);
        }
        var last = final.Items.Single(row => row.AnsweredAt == null); var expected = final.Version;
        final.Answer(last.Id, last.CorrectOptionIndex, now);
        var before = await db.ReadingPassageProgress.AsNoTracking().SingleAsync(row => row.LearningProfileId == 7002 && row.ReadingPassageId == passageId);
        await db.ReadingPracticeSessionItems.Where(row => row.Id == last.Id).ExecuteUpdateAsync(set => set
            .SetProperty(row => row.SelectedOptionIndex, (int?)last.CorrectOptionIndex).SetProperty(row => row.AnsweredAt, (DateTimeOffset?)now)
            .SetProperty(row => row.UpdatedAt, now).SetProperty(row => row.Version, 2L));
        await Reject(() => repository.SaveAnswerAsync(7000, final, last, expected, default), "Failed final child CAS must roll back completion and receipt.");
        var after = await db.ReadingPassageProgress.AsNoTracking().SingleAsync(row => row.Id == before.Id);
        var root = await db.ReadingPracticeSessions.AsNoTracking().SingleAsync(row => row.Id == final.Id);
        Check.That(root.Status == ReadingPracticeSessionStatus.InProgress && root.Version == expected && root.ProgressRecordedAt == null &&
            after.Version == before.Version && after.CompletedSessionCount == before.CompletedSessionCount, "Final-answer failure rolls back root, receipt and summary.");
        await db.ReadingPracticeSessionItems.Where(row => row.Id == last.Id).ExecuteUpdateAsync(set => set
            .SetProperty(row => row.SelectedOptionIndex, (int?)null).SetProperty(row => row.AnsweredAt, (DateTimeOffset?)null)
            .SetProperty(row => row.UpdatedAt, row => row.CreatedAt).SetProperty(row => row.Version, 1L));
        var fresh = (await repository.FindOwnedAsync(7000, 7002, good.Session.Id, default))!;
        var freshLast = fresh.Items.Single(row => row.AnsweredAt == null);
        fresh.Answer(freshLast.Id, freshLast.CorrectOptionIndex, now);
        await repository.SaveAnswerAsync(7000, fresh, freshLast, expected, default);
        after = await db.ReadingPassageProgress.AsNoTracking().SingleAsync(row => row.Id == before.Id);
        Check.That(after.CompletedSessionCount == before.CompletedSessionCount + 1 && fresh.ProgressRecordedAt != null, "Reload after rollback records exactly one completion.");
    }
}
