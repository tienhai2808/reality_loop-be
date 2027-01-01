using Domain.Curriculum;
using Domain.Handwriting;

namespace Domain.LearningLessons;

// Immutable creation input; the caller obtains the complete published activity list in one DB snapshot.
public sealed class LearningLessonActivitySnapshot
{
    private LearningLessonActivitySnapshot(long id, LearningLessonActivity activity, LearningActivitySource source, HandwritingTemplate? template)
    {
        Id = id;
        LearningLessonActivityId = activity.Id;
        LearningLessonId = activity.LearningLessonId;
        LanguageId = activity.LanguageId;
        Code = activity.Code;
        Kind = activity.Kind;
        ActivityVersion = activity.Version;
        SortOrder = activity.SortOrder;
        Source = source;
        TemplateId = template?.Id;
        TemplateVersion = template?.Version;
        SourceUpdatedAt = new[] { activity.UpdatedAt, source.UpdatedAt, template?.UpdatedAt ?? source.UpdatedAt }.Max();
    }

    private LearningLessonActivitySnapshot(long id, LearningLessonActivity activity, LearningActivitySource source,
        long? templateId, long? templateVersion, DateTimeOffset updatedAt) : this(id, activity, source, null)
    {
        TemplateId = templateId; TemplateVersion = templateVersion;
        SourceUpdatedAt = new[] { activity.UpdatedAt, source.UpdatedAt, updatedAt }.Max();
    }

    // Trusted backend scalar projection. Source publication, bindings and template-symbol matching
    // are read together in the repository's DB snapshot; client input never supplies these values.
    public static LearningLessonActivitySnapshot FromCatalog(long id, LearningLessonActivity activity, long sourceVersion,
        long? relatedVersion, long? templateId, long? templateVersion, DateTimeOffset updatedAt)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(activity);
        if (activity.Kind == LearningActivityKind.HandwritingPractice)
        {
            if (templateId is null or <= 0 || templateVersion is null or <= 0)
                throw new ArgumentException("A published matching handwriting template is required.");
        }
        else if (templateId is not null || templateVersion is not null) throw new ArgumentException("Only handwriting has a template.");
        return new(id, activity, LearningActivitySource.Capture(activity, sourceVersion, relatedVersion, updatedAt), templateId, templateVersion, updatedAt);
    }

    private LearningLessonActivitySnapshot(long id, LearningLessonActivitySnapshot source)
    {
        Id = id; LearningLessonActivityId = source.LearningLessonActivityId; LearningLessonId = source.LearningLessonId;
        LanguageId = source.LanguageId; Code = source.Code; Kind = source.Kind; ActivityVersion = source.ActivityVersion;
        SortOrder = source.SortOrder; Source = source.Source; TemplateId = source.TemplateId;
        TemplateVersion = source.TemplateVersion; SourceUpdatedAt = source.SourceUpdatedAt;
    }

    public LearningLessonActivitySnapshot WithId(long id)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        return new(id, this);
    }

    public long Id { get; }
    public long LearningLessonActivityId { get; }
    public long LearningLessonId { get; }
    public long LanguageId { get; }
    public string Code { get; }
    public LearningActivityKind Kind { get; }
    public long ActivityVersion { get; }
    public int SortOrder { get; }
    public LearningActivitySource Source { get; }
    public long? TemplateId { get; }
    public long? TemplateVersion { get; }
    public DateTimeOffset SourceUpdatedAt { get; }

    public static LearningLessonActivitySnapshot Create(long id, LearningLessonActivity activity,
        LearningActivitySource source, HandwritingTemplate? template = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentNullException.ThrowIfNull(activity);
        ArgumentNullException.ThrowIfNull(source);
        if (!activity.IsPublished || !source.IsPublished || activity.LanguageId != source.LanguageId || activity.Kind != source.Kind ||
            (activity.WritingSystemId, activity.WritingSystemItemId, activity.PronunciationRuleId, activity.VocabularyEntryId,
                activity.VocabularySenseId, activity.GrammarPointId, activity.LearningTopicId, activity.ReadingPassageId) !=
            (source.WritingSystemId, source.WritingSystemItemId, source.PronunciationRuleId, source.VocabularyEntryId,
                source.VocabularySenseId, source.GrammarPointId, source.LearningTopicId, source.ReadingPassageId))
            throw new ArgumentException("A published activity must use its exact published source in the same language.");
        if (activity.Kind == LearningActivityKind.HandwritingPractice)
        {
            if (template is null || !template.IsPublished || template.WritingSystemItemId != source.WritingSystemItemId || template.Symbol != source.Symbol)
                throw new ArgumentException("Handwriting requires a published template for the selected character.", nameof(template));
        }
        else if (template is not null) throw new ArgumentException("Only handwriting uses a template.", nameof(template));
        return new(id, activity, source, template);
    }
}
