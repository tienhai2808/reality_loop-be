using Domain.Curriculum;
using Domain.GrammarPractice;
using Domain.LearningTopicPractice;
using Domain.ListeningPractice;
using Domain.ReadingPractice;
using Domain.WritingSystemPractice;

namespace Application.Curriculum.Models;

public sealed record LearningLessonActivityDto(string Id, string LearningLessonId, string Code, LearningActivityKind Kind,
    int SortOrder, long Version, DateTimeOffset UpdatedAt, LearningActivityBindingsDto Bindings,
    LearningActivitySourceDto? Source, bool IsAvailable, LearningActivityUnavailableReason? UnavailableReason,
    int? AvailableQuestionCount, int? MinQuestionCount, int? MaxQuestionCount, int? DefaultQuestionCount)
{
    public static LearningLessonActivityDto From(LearningLessonActivity activity, LearningActivitySourceDto? source, int? availableQuestionCount)
    {
        (int Min, int Max, int Default)? limits = activity.Kind switch
        {
            LearningActivityKind.WritingSystemPractice => (1, WritingSystemPracticeSession.MaxQuestions, 10),
            LearningActivityKind.GrammarPractice => (GrammarPracticeSession.MinQuestions, GrammarPracticeSession.MaxQuestions, 10),
            LearningActivityKind.LearningTopicPractice => (LearningTopicPracticeSession.MinQuestions, LearningTopicPracticeSession.MaxQuestions, 10),
            LearningActivityKind.ListeningPractice => (ListeningPracticeSession.MinQuestions, ListeningPracticeSession.MaxQuestions, 10),
            LearningActivityKind.ReadingPractice => (ReadingPracticeSession.MinQuestions, ReadingPracticeSession.MaxQuestions, 5),
            _ => null
        };
        LearningActivityUnavailableReason? reason = source is null ? LearningActivityUnavailableReason.SourceUnavailable : null;
        if (source is not null && activity.Kind == LearningActivityKind.HandwritingPractice && source.TemplateId is null)
            reason = LearningActivityUnavailableReason.MissingTemplate;
        if (source is not null && limits is { } range && (availableQuestionCount ?? 0) < range.Min)
            reason = LearningActivityUnavailableReason.InsufficientQuestions;
        return new(activity.Id.ToString(), activity.LearningLessonId.ToString(), activity.Code, activity.Kind,
            activity.SortOrder, activity.Version, activity.UpdatedAt,
            new(activity.WritingSystemId?.ToString(), activity.WritingSystemItemId?.ToString(), activity.PronunciationRuleId?.ToString(),
                activity.VocabularyEntryId?.ToString(), activity.VocabularySenseId?.ToString(), activity.GrammarPointId?.ToString(),
                activity.LearningTopicId?.ToString(), activity.ReadingPassageId?.ToString()),
            source, reason is null, reason, availableQuestionCount, limits?.Min, limits?.Max, limits?.Default);
    }
}
