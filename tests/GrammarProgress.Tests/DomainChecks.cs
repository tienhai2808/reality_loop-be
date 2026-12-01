using System.Reflection;
using Domain.Grammar;
using Domain.Languages;
using Domain.LearningProfiles;
using Domain.LearningProgress;

namespace GrammarProgress.Tests;

internal static class DomainChecks
{
    internal static readonly DateTimeOffset Now = new(2026, 11, 17, 19, 0, 0, TimeSpan.FromHours(7));
    private static LearningProfile Profile(string code = "ja") => LearningProfile.Create(10, 1, code, "vi", "vi",
        ProficiencyLevel.Beginner, LearningGoal.Study, null, Now);
    private static Language Language(string code = "ja", bool enabled = true) =>
        Domain.Languages.Language.Create(20, code, code, enabled, 0, Now);
    private static GrammarPoint Point(long languageId = 20, bool published = true) =>
        GrammarPoint.Create(30, languageId, "point", "Point", "Nです", published, 0, Now);
    private static GrammarPointProgress Create() => GrammarPointProgress.Create(40, Profile(), Point(), Language(), Now);

    public static void Run()
    {
        var progress = Create();
        Check.That(progress.Id == 40 && progress.LearningProfileId == 10 && progress.GrammarPointId == 30,
            "Progress retains caller ID and immutable ownership references.");
        Check.That(progress.Status == GrammarPointProgressStatus.Learning && progress.Version == 1 && progress.CompletedAt is null,
            "A new progress row starts Learning at version one.");
        Check.That(progress.CreatedAt == Now && progress.LastStudiedAt == Now && progress.UpdatedAt == Now &&
            progress.CreatedAt.Offset == TimeSpan.Zero && progress.LastStudiedAt.Offset == TimeSpan.Zero,
            "Initial study timestamps are equal and normalized to UTC.");
        foreach (var id in new long[] { 0, -1 })
            Check.Throws<ArgumentOutOfRangeException>(() => GrammarPointProgress.Create(id, Profile(), Point(), Language(), Now), "Positive IDs are required.");
        Check.Throws<ArgumentNullException>(() => GrammarPointProgress.Create(40, null!, Point(), Language(), Now), "Profile is required.");
        Check.Throws<ArgumentNullException>(() => GrammarPointProgress.Create(40, Profile(), null!, Language(), Now), "Point is required.");
        Check.Throws<ArgumentNullException>(() => GrammarPointProgress.Create(40, Profile(), Point(), null!, Now), "Language is required.");
        Check.Throws<ArgumentException>(() => GrammarPointProgress.Create(40, Profile(), Point(21), Language(), Now), "Point must belong to the language.");
        Check.Throws<ArgumentException>(() => GrammarPointProgress.Create(40, Profile("de"), Point(), Language(), Now), "Profile target language must match.");
        Check.Throws<ArgumentException>(() => GrammarPointProgress.Create(40, Profile(), Point(published: false), Language(), Now), "Starting requires a published point.");
        Check.Throws<ArgumentException>(() => GrammarPointProgress.Create(40, Profile(), Point(), Language(enabled: false), Now), "Starting requires an enabled language.");
        var german = GrammarPointProgress.Create(41, Profile("de"), Point(), Language("de"), Now);
        Check.That(german.GrammarPointId == 30 && german.Status == GrammarPointProgressStatus.Learning,
            "Progress behavior is independent of the target language.");
        var normalized = GrammarPointProgress.Create(42, Profile("JA"), Point(), Language(), Now);
        Check.That(normalized.LearningProfileId == 10, "Normalized profile language tags are accepted.");

        var initial = State(progress);
        progress.RecordStudy(Now);
        Check.That(State(progress) == initial, "Repeating the same study timestamp is a no-op.");
        progress.RestartLearning(Now.AddMinutes(1));
        Check.That(State(progress) == initial, "Restarting Learning is a no-op.");
        progress.RecordStudy(Now.AddMinutes(1));
        Check.That(progress.Version == 2 && progress.Status == GrammarPointProgressStatus.Learning &&
            progress.LastStudiedAt == Now.AddMinutes(1) && progress.UpdatedAt == progress.LastStudiedAt && progress.CreatedAt == Now,
            "A new study updates the last study and version, retaining the first start.");
        progress.MarkCompleted(Now.AddMinutes(2));
        Check.That(progress.Version == 3 && progress.Status == GrammarPointProgressStatus.Completed &&
            progress.CompletedAt == Now.AddMinutes(2) && progress.LastStudiedAt == progress.CompletedAt,
            "Completing records the completion and study time atomically.");
        var completed = State(progress);
        progress.MarkCompleted(Now.AddMinutes(3));
        Check.That(State(progress) == completed, "Repeated completion retains its original timestamp and version.");
        progress.RecordStudy(Now.AddMinutes(4));
        Check.That(progress.Status == GrammarPointProgressStatus.Completed && progress.CompletedAt == completed.Completed &&
            progress.LastStudiedAt == Now.AddMinutes(4) && progress.Version == 4,
            "Studying completed content preserves completion.");
        progress.RestartLearning(Now.AddMinutes(5));
        Check.That(progress.Status == GrammarPointProgressStatus.Learning && progress.CompletedAt is null &&
            progress.Version == 5 && progress.LastStudiedAt == Now.AddMinutes(5) && progress.CreatedAt == Now,
            "Restart clears completion and retains the first start.");
        progress.MarkCompleted(Now.AddMinutes(6));
        Check.That(progress.Version == 6 && progress.CompletedAt == Now.AddMinutes(6), "A restarted point can be completed again.");

        foreach (var isCompleted in new[] { false, true })
        {
            var current = Create();
            if (isCompleted) current.MarkCompleted(Now.AddMinutes(1));
            var before = State(current);
            var past = current.UpdatedAt.AddTicks(-1);
            Check.Throws<ArgumentException>(() => current.RecordStudy(past), "Study time cannot move backwards.");
            Check.That(State(current) == before, "Invalid study preserves all state.");
            Check.Throws<ArgumentException>(() => current.MarkCompleted(past), "Completion time cannot move backwards, including retries.");
            Check.That(State(current) == before, "Invalid completion preserves all state.");
            Check.Throws<ArgumentException>(() => current.RestartLearning(past), "Restart time cannot move backwards, including retries.");
            Check.That(State(current) == before, "Invalid restart preserves all state.");
        }
        foreach (var action in new[] { "study", "complete", "restart" })
        {
            var current = Create();
            if (action == "restart") current.MarkCompleted(Now);
            typeof(GrammarPointProgress).GetProperty(nameof(GrammarPointProgress.Version))!.SetValue(current, long.MaxValue);
            var before = State(current);
            Check.Throws<OverflowException>(() =>
            {
                if (action == "study") current.RecordStudy(Now.AddMinutes(1));
                else if (action == "complete") current.MarkCompleted(Now.AddMinutes(1));
                else current.RestartLearning(Now.AddMinutes(1));
            }, "Version increments are checked for overflow.");
            Check.That(State(current) == before, "An overflow cannot partially mutate progress.");
        }
        Check.That(Enum.GetNames<GrammarPointProgressStatus>().SequenceEqual(new[] { "Learning", "Completed" }), "Only persisted states are in the enum.");
        Check.That(typeof(GrammarPointProgress).GetConstructors(BindingFlags.Public | BindingFlags.Instance).Length == 0 &&
            typeof(GrammarPointProgress).GetProperties().All(property => property.SetMethod?.IsPublic != true),
            "Construction and mutation are controlled by Domain behavior.");
    }

    private static (GrammarPointProgressStatus Status, DateTimeOffset LastStudied, DateTimeOffset? Completed,
        long Version, DateTimeOffset Created, DateTimeOffset Updated) State(GrammarPointProgress progress) =>
        (progress.Status, progress.LastStudiedAt, progress.CompletedAt, progress.Version, progress.CreatedAt, progress.UpdatedAt);
}
