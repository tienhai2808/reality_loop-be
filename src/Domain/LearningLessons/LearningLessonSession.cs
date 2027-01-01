using System.Security.Cryptography;
using System.Text.Json;
using Domain.Common;
using Domain.Curriculum;
using Domain.Languages;
using Domain.LearningProfiles;

namespace Domain.LearningLessons;

public sealed class LearningLessonSession : Entity
{
    public const int MaxActivities = 100;
    private readonly List<LearningLessonSessionItem> _items = [];
    private LearningLessonSession() { }

    public Guid RequestId { get; private init; }
    public long LearningProfileId { get; private init; }
    public long LearningLessonId { get; private init; }
    public long LanguageId { get; private init; }
    public string TargetLanguage { get; private init; } = null!;
    public string ExplanationLanguage { get; private init; } = null!;
    public long LessonVersion { get; private init; }
    public long UnitVersion { get; private init; }
    public long CourseVersion { get; private init; }
    public string LessonCode { get; private init; } = null!;
    public string NativeTitle { get; private init; } = null!;
    public string NativeObjective { get; private init; } = null!;
    public string Title { get; private init; } = null!;
    public string Objective { get; private init; } = null!;
    public string? TranslationLocale { get; private init; }
    public long? TranslationVersion { get; private init; }
    public string ContentRevision { get; private init; } = null!;
    public int ActivityCount { get; private init; }
    public LearningLessonSessionStatus Status { get; private set; }
    public DateTimeOffset? EndedAt { get; private set; }
    public DateTimeOffset? ProgressRecordedAt { get; private set; }
    public long Version { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public IReadOnlyCollection<LearningLessonSessionItem> Items => _items.AsReadOnly();
    public int CompletedActivityCount { get { EnsureItemsLoaded(); return _items.Count(row => row.CompletedAt is not null); } }
    public long? NextItemId { get { EnsureItemsLoaded(); return Status == LearningLessonSessionStatus.InProgress ? _items.OrderBy(row => row.Position).FirstOrDefault(row => row.CompletedAt is null)?.Id : null; } }

    public static LearningLessonSession Create(long id, Guid requestId, LearningProfile profile, Language language,
        LearningCourse course, LearningUnit unit, LearningLesson lesson, LearningLessonTranslation? translation,
        IReadOnlyList<LearningLessonActivitySnapshot> activities, DateTimeOffset now)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        if (requestId == Guid.Empty) throw new ArgumentException("Request ID must not be empty.", nameof(requestId));
        ValidateScope(profile, language, course, unit, lesson, now);
        ArgumentNullException.ThrowIfNull(activities);
        if (activities.Count is < 1 or > MaxActivities || activities.Any(row => row is null || row.LearningLessonId != lesson.Id || row.LanguageId != language.Id) ||
            activities.Select(row => row.Id).Append(id).Distinct().Count() != activities.Count + 1 ||
            activities.Select(row => row.LearningLessonActivityId).Distinct().Count() != activities.Count)
            throw new ArgumentException("A lesson needs distinct items for its complete published activity set, within the supported limit.", nameof(activities));
        if (activities.Any(row => now < row.SourceUpdatedAt)) throw new ArgumentException("A session cannot precede its source snapshot.", nameof(now));
        if (translation is not null && (translation.LearningLessonId != lesson.Id || translation.LessonVersion != lesson.Version ||
            (translation.Locale != profile.ExplanationLanguage && translation.Locale != "en") || now < translation.UpdatedAt))
            throw new ArgumentException("Lesson translation must be current and use the profile locale or English fallback.", nameof(translation));
        var ordered = activities.OrderBy(row => row.SortOrder).ThenBy(row => row.LearningLessonActivityId).ToArray();
        var timestamp = now.ToUniversalTime();
        var session = new LearningLessonSession
        {
            Id = id, RequestId = requestId, LearningProfileId = profile.Id, LearningLessonId = lesson.Id,
            LanguageId = language.Id, TargetLanguage = profile.TargetLanguage, ExplanationLanguage = profile.ExplanationLanguage,
            LessonVersion = lesson.Version, UnitVersion = unit.Version, CourseVersion = course.Version,
            LessonCode = lesson.Code, NativeTitle = lesson.NativeTitle, NativeObjective = lesson.NativeObjective,
            Title = translation?.Title ?? lesson.NativeTitle, Objective = translation?.Objective ?? lesson.NativeObjective,
            TranslationLocale = translation?.Locale, TranslationVersion = translation?.Version,
            ContentRevision = ComputeContentRevision(course, unit, lesson, ordered), ActivityCount = ordered.Length,
            Status = LearningLessonSessionStatus.InProgress, Version = 1, CreatedAt = timestamp, UpdatedAt = timestamp
        };
        for (var position = 0; position < ordered.Length; position++)
            session._items.Add(LearningLessonSessionItem.Create(session, position, ordered[position], timestamp));
        return session;
    }

    public static string ComputeContentRevision(LearningCourse course, LearningUnit unit, LearningLesson lesson,
        IReadOnlyList<LearningLessonActivitySnapshot> activities)
    {
        ArgumentNullException.ThrowIfNull(course); ArgumentNullException.ThrowIfNull(unit);
        ArgumentNullException.ThrowIfNull(lesson); ArgumentNullException.ThrowIfNull(activities);
        var ordered = activities.OrderBy(row => row.SortOrder).ThenBy(row => row.LearningLessonActivityId).ToArray();
        // Exclude generated session/item IDs and locale: this identifies the catalog plan, not one attempt.
        var manifest = JsonSerializer.SerializeToUtf8Bytes(new
        {
            lesson.Id, LessonVersion = lesson.Version, UnitVersion = unit.Version, CourseVersion = course.Version,
            Activities = ordered.Select(row => new { row.LearningLessonActivityId, row.ActivityVersion, Kind = row.Kind.ToString(),
                row.Source.Version, row.Source.RelatedVersion, row.TemplateId, row.TemplateVersion })
        });
        return Convert.ToHexStringLower(SHA256.HashData(manifest));
    }

    public void AcknowledgeStudy(long itemId, DateTimeOffset now) => Complete(itemId, null, now);

    public void CompletePractice(long itemId, LearningLessonPracticeEvidence evidence, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(evidence);
        Complete(itemId, evidence, now);
    }

    private void Complete(long itemId, LearningLessonPracticeEvidence? evidence, DateTimeOffset now)
    {
        EnsureItemsLoaded();
        var item = _items.SingleOrDefault(row => row.Id == itemId) ?? throw new ArgumentException("Item does not belong to the session.", nameof(itemId));
        if (now < UpdatedAt) throw new ArgumentException("Completion cannot be backdated.", nameof(now));
        if (!item.ValidateCompletion(evidence, CreatedAt, now)) return;
        if (Status != LearningLessonSessionStatus.InProgress || NextItemId != itemId)
            throw new InvalidOperationException("Only the next activity of an in-progress lesson can be completed.");
        if (evidence is not null && _items.Any(row => row.CompletedAt.HasValue && row.Uses(evidence)))
            throw new InvalidOperationException("A module result cannot complete two activities in one lesson.");
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        item.RecordCompletion(evidence, change.UpdatedAt);
        if (_items.All(row => row.CompletedAt is not null))
        {
            Status = LearningLessonSessionStatus.Completed;
            EndedAt = change.UpdatedAt;
        }
        Version = change.Version; UpdatedAt = change.UpdatedAt;
    }

    public void Abandon(DateTimeOffset now)
    {
        if (now < UpdatedAt) throw new ArgumentException("Abandonment cannot be backdated.", nameof(now));
        if (Status == LearningLessonSessionStatus.Abandoned) return;
        if (Status == LearningLessonSessionStatus.Completed) throw new InvalidOperationException("A completed lesson cannot be abandoned.");
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        Status = LearningLessonSessionStatus.Abandoned; EndedAt = change.UpdatedAt;
        Version = change.Version; UpdatedAt = change.UpdatedAt;
    }

    internal void RecordProgress(DateTimeOffset now)
    {
        EnsureItemsLoaded();
        if (Status != LearningLessonSessionStatus.Completed || _items.Any(row => row.CompletedAt is null) || ProgressRecordedAt is not null)
            throw new InvalidOperationException("Only a fully completed, unrecorded lesson contributes progress.");
        var change = FoundationContentValidation.Next(Version, UpdatedAt, now);
        ProgressRecordedAt = change.UpdatedAt; Version = change.Version; UpdatedAt = change.UpdatedAt;
    }

    private void EnsureItemsLoaded()
    {
        if (_items.Count != ActivityCount) throw new InvalidOperationException("All lesson activities must be loaded.");
    }

    internal static void ValidateScope(LearningProfile profile, Language language, LearningCourse course,
        LearningUnit unit, LearningLesson lesson, DateTimeOffset now)
    {
        ArgumentNullException.ThrowIfNull(profile); ArgumentNullException.ThrowIfNull(language);
        ArgumentNullException.ThrowIfNull(course); ArgumentNullException.ThrowIfNull(unit); ArgumentNullException.ThrowIfNull(lesson);
        if (profile.TargetLanguage != language.Code || course.LanguageId != language.Id || unit.LanguageId != language.Id || lesson.LanguageId != language.Id ||
            unit.LearningCourseId != course.Id || lesson.LearningUnitId != unit.Id)
            throw new ArgumentException("Lesson hierarchy and target language must match the learning profile.");
        if (!language.IsEnabled || !course.IsPublished || !unit.IsPublished || !lesson.IsPublished)
            throw new ArgumentException("Starting a lesson requires a published hierarchy and an enabled language.");
        if (now < profile.UpdatedAt || now < language.UpdatedAt || now < course.UpdatedAt || now < unit.UpdatedAt || now < lesson.UpdatedAt)
            throw new ArgumentException("Creation cannot precede the profile or curriculum update.", nameof(now));
    }
}
