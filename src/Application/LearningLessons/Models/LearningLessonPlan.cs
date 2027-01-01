using Application.Curriculum.Models;
using Domain.Curriculum;
using Domain.Languages;
using Domain.LearningLessons;
using Domain.LearningProfiles;

namespace Application.LearningLessons.Models;

public sealed record LearningLessonPlan(LearningProfile Profile, Language Language, LearningCourse Course,
    LearningUnit Unit, LearningLesson Lesson, LearningLessonTranslation? Translation,
    IReadOnlyList<LearningLessonActivitySnapshot> Snapshots, IReadOnlyList<LearningLessonActivityDto> Activities)
{
    public bool CanStart => Activities.Count is > 0 and <= LearningLessonSession.MaxActivities && Snapshots.Count == Activities.Count;
    public string? ContentRevision => CanStart ? LearningLessonSession.ComputeContentRevision(Course, Unit, Lesson, Snapshots) : null;
}
