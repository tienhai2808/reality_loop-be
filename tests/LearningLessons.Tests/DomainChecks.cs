using System.Reflection;
using System.Text.Json;
using Domain.Curriculum;
using Domain.Languages;
using Domain.LearningLessons;
using Domain.LearningProfiles;

namespace LearningLessons.Tests;

internal static class DomainChecks
{
    private static string State(object value) => JsonSerializer.Serialize(value, value.GetType());
    private static void Set(object value, string name, object contents) => value.GetType().GetProperty(name)!.SetValue(value, contents);
    internal static void Run()
    {
        var f = new Fixture(); var now = Fixture.Now.AddMinutes(1);
        var session = f.Session(now: Fixture.Now.AddSeconds(10));
        Check.That(session.ActivityCount == 12 && session.Items.Count == 12 && session.Version == 1 && session.ContentRevision.Length == 64 &&
            session.Status == LearningLessonSessionStatus.InProgress && session.CreatedAt.Offset == TimeSpan.Zero && session.Title == f.Translation.Title,
            "A lesson captures every ordered activity, current translation, UTC times and a stable content revision.");
        Check.That(session.ContentRevision == f.Session(73001).ContentRevision, "Revision excludes per-attempt IDs and request IDs.");
        Check.Throws<ArgumentException>(() => f.Session(request: Guid.Empty), "Request IDs are required.");
        Check.Throws<ArgumentOutOfRangeException>(() => f.Session(0), "Snowflake IDs must be positive.");
        Check.Throws<ArgumentException>(() => f.Session(items: []), "Empty lessons cannot start.");
        Check.Throws<ArgumentException>(() => f.Session(items: [f.Snapshots()[0], f.Snapshots()[0]]), "Duplicate activities and item IDs cannot start.");
        Check.Throws<ArgumentException>(() => f.Session(now: Fixture.Now.AddTicks(-1)), "Creation cannot precede sources.");
        var otherProfile = LearningProfile.Create(77001, 77000, "es", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, Fixture.Now);
        var mismatch = LearningProfile.Create(77002, 77000, "de", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, Fixture.Now);
        Check.Throws<ArgumentException>(() => f.Session(profile: mismatch), "A profile cannot start another target language.");
        Check.Throws<ArgumentException>(() => LearningLessonActivitySnapshot.Create(1, f.Activities[0], f.Sources[1]), "Activity kind must match source kind.");
        Check.Throws<ArgumentException>(() => LearningLessonActivitySnapshot.Create(1, f.Activities[2], f.Sources[2]), "Handwriting needs a matching published reference.");
        Check.Throws<ArgumentException>(() => LearningLessonActivitySnapshot.Create(1, f.Activities[0], f.Sources[0], f.Template), "Only handwriting accepts a reference template.");
        var before = State(session);
        Check.Throws<ArgumentException>(() => session.AcknowledgeStudy(session.Items.Last().Id, now), "Practice cannot be acknowledged as theory.");
        Check.That(before == State(session), "Rejected activity mutation is atomic.");
        foreach (var item in session.Items.OrderBy(row => row.Position))
        {
            var step = now.AddSeconds(item.Position * 5);
            if (item.Kind is LearningActivityKind.WritingSystemPractice or LearningActivityKind.HandwritingPractice or LearningActivityKind.GrammarPractice
                or LearningActivityKind.LearningTopicPractice or LearningActivityKind.ListeningPractice or LearningActivityKind.ReadingPractice)
            {
                Check.Throws<ArgumentException>(() => session.AcknowledgeStudy(item.Id, step), "Every practice kind needs module evidence.");
                var foreign = f.Practice(item.Kind, 100000 + item.Position * 1000, otherProfile, step.AddSeconds(-2)).Evidence;
                Check.Throws<ArgumentException>(() => session.CompletePractice(item.Id, foreign, step), "Another profile's result cannot complete an activity.");
                var historical = f.Practice(item.Kind, 120000 + item.Position * 1000, started: Fixture.Now).Evidence;
                Check.Throws<ArgumentException>(() => session.CompletePractice(item.Id, historical, step), "Historical module results cannot be replayed into a new lesson.");
                var result = f.Practice(item.Kind, 140000 + item.Position * 1000, started: step).Evidence;
                Check.Throws<ArgumentException>(() => session.CompletePractice(item.Id, result, step.AddTicks(-1)), "Future module completions cannot be recorded.");
                session.CompletePractice(item.Id, result, step.AddSeconds(2));
                var saved = State(session); session.CompletePractice(item.Id, result, step.AddSeconds(3));
                Check.That(saved == State(session), "Retrying the same result is idempotent.");
                var replacement = f.Practice(item.Kind, 160000 + item.Position * 1000, started: step).Evidence;
                Check.Throws<InvalidOperationException>(() => session.CompletePractice(item.Id, replacement, step.AddSeconds(3)), "A result cannot replace a completed activity.");
            }
            else
            {
                session.AcknowledgeStudy(item.Id, step);
                var saved = State(session); session.AcknowledgeStudy(item.Id, step.AddSeconds(1));
                Check.That(saved == State(session), "Theory acknowledgement retries leave version and timestamps unchanged.");
            }
        }
        Check.That(session.Status == LearningLessonSessionStatus.Completed && session.NextItemId is null && session.CompletedActivityCount == 12 && session.EndedAt.HasValue,
            "A lesson completes only after all twelve ordered activity kinds are completed.");
        var progress = f.Progress();
        Check.That(progress.RecordCompletedSession(session, now.AddMinutes(5)) && progress.CompletedSessionCount == 1 && progress.FirstCompletedAt == session.EndedAt &&
            progress.LastCompletedContentRevision == session.ContentRevision && session.ProgressRecordedAt.HasValue, "A completed lesson adds one aggregate count and one receipt.");
        before = State(progress);
        Check.That(!progress.RecordCompletedSession(session, now.AddMinutes(6)) && before == State(progress), "The same receipt never increments progress twice.");
        Check.Throws<InvalidOperationException>(() => session.Abandon(now.AddMinutes(7)), "Completed lessons cannot be abandoned.");
        var abandoned = f.Session(items: f.Snapshots(LearningActivityKind.WritingSystemStudy, LearningActivityKind.PronunciationStudy));
        Check.Throws<InvalidOperationException>(() => abandoned.AcknowledgeStudy(abandoned.Items.Last().Id, now), "Activities cannot be completed out of order.");
        abandoned.AcknowledgeStudy(abandoned.Items.First().Id, now);
        abandoned.Abandon(now.AddSeconds(1)); before = State(abandoned); abandoned.Abandon(now.AddSeconds(2));
        Check.That(before == State(abandoned) && abandoned.NextItemId is null, "Abandonment is idempotent and stops continuation.");
        Check.Throws<InvalidOperationException>(() => abandoned.AcknowledgeStudy(abandoned.Items.Last().Id, now.AddSeconds(3)), "Abandoned sessions reject new completion.");
        Check.Throws<InvalidOperationException>(() => f.Progress().RecordCompletedSession(abandoned, now.AddSeconds(4)), "Partial/abandoned lessons do not affect completion progress.");
        foreach (var target in new[] { "session", "item", "progress", "receipt" })
        {
            var one = f.Session(items: f.Snapshots(LearningActivityKind.WritingSystemStudy)); var summary = f.Progress();
            if (target is "progress" or "receipt") one.AcknowledgeStudy(one.Items.Single().Id, now);
            var overflow = target switch { "session" or "receipt" => (object)one, "item" => one.Items.Single(), _ => summary };
            Set(overflow, "Version", long.MaxValue); var a = State(one); var b = State(summary);
            Check.Throws<OverflowException>(() => { if (target is "progress" or "receipt") summary.RecordCompletedSession(one, now.AddSeconds(1)); else one.AcknowledgeStudy(one.Items.Single().Id, now); }, "Overflow is checked before either aggregate mutates.");
            Check.That(a == State(one) && b == State(summary), "Version overflow cannot leave partial completion or receipt.");
        }
        var partial = f.Session();
        ((System.Collections.IList)typeof(LearningLessonSession).GetField("_items", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(partial)!).RemoveAt(0);
        Check.Throws<InvalidOperationException>(() => partial.AcknowledgeStudy(partial.Items.First().Id, now), "Partially loaded EF navigation cannot prematurely complete a lesson.");
        var history = new Fixture();
        var older = history.Session(items: history.Snapshots(LearningActivityKind.WritingSystemStudy));
        older.AcknowledgeStudy(older.Items.Single().Id, now);
        history.Lesson.Update("Nuevo", "Objetivo nuevo.", true, 0, now.AddSeconds(1));
        history.Translation.Update(history.Lesson, "Bài mới", "Mục tiêu mới.", now.AddSeconds(1));
        var newer = history.Session(73002, history.Snapshots(LearningActivityKind.WritingSystemStudy), now: now.AddSeconds(2));
        newer.AcknowledgeStudy(newer.Items.Single().Id, now.AddSeconds(3));
        var historyProgress = history.Progress(now: now.AddSeconds(3));
        historyProgress.RecordCompletedSession(newer, now.AddSeconds(4));
        historyProgress.RecordCompletedSession(older, now.AddSeconds(5));
        Check.That(historyProgress.CompletedSessionCount == 2 && historyProgress.FirstCompletedAt == older.EndedAt &&
            historyProgress.LastCompletedAt == newer.EndedAt && historyProgress.LastCompletedLessonVersion == 2 && historyProgress.LastCompletedContentRevision == newer.ContentRevision,
            "Delayed receipts retain the earliest completion and do not regress the latest completed edition.");
        var changed = new Fixture();
        var oldTopic = changed.Session(items: changed.Snapshots(LearningActivityKind.LearningTopicPractice));
        changed.Topic.Update("Nuevo", true, 0, now);
        var wrongEdition = changed.Practice(LearningActivityKind.LearningTopicPractice, 190000, started: now).Evidence;
        Check.Throws<ArgumentException>(() => oldTopic.CompletePractice(oldTopic.Items.Single().Id, wrongEdition, now.AddSeconds(2)),
            "A result for another recorded source edition cannot complete an old activity snapshot.");
        var oldRevision = f.Session().ContentRevision;
        f.Activities[0].Update(true, 30, now);
        Check.That(f.Session(now: now).ContentRevision != oldRevision && f.Session(now: now).LessonVersion == 1,
            "A child change changes the plan revision even when the lesson version stays unchanged.");
        var captured = f.Snapshots(LearningActivityKind.ReadingStudy).Single();
        f.Passage.Update("Nuevo", "Texto nuevo.", true, 0, now);
        Check.That(captured.Source.Version == 1 && f.Sources[(int)LearningActivityKind.ReadingStudy].Version == 1,
            "Snapshot input owns captured source metadata rather than live mutable entities.");
        f.Course.Update("Oculto", "No publicado.", false, 0, now);
        Check.Throws<ArgumentException>(() => f.Session(now: now), "A hidden ancestor cannot start a lesson.");
    }
}
