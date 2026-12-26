using Application.Common.Models;
using Application.Curriculum.Models;

namespace Application.Common.Interfaces;

public interface ICurriculumReadRepository
{
    Task<CurriculumPage<LearningCourseSummaryDto>> GetCoursesAsync(string language, string locale, int pageSize, CatalogCursor? cursor, CancellationToken ct);
    Task<LearningCourseDto?> GetCourseAsync(string language, string courseCode, string locale, CancellationToken ct);
    Task<CurriculumPage<LearningUnitSummaryDto>> GetUnitsAsync(string language, string courseCode, string locale, int pageSize, CatalogCursor? cursor, CancellationToken ct);
    Task<LearningUnitDto?> GetUnitAsync(string language, string courseCode, string unitCode, string locale, CancellationToken ct);
    Task<CurriculumPage<LearningLessonSummaryDto>> GetLessonsAsync(string language, string courseCode, string unitCode, string locale, int pageSize, CatalogCursor? cursor, CancellationToken ct);
    Task<LearningLessonDto?> GetLessonAsync(string language, string courseCode, string unitCode, string lessonCode, string locale, CancellationToken ct);
    Task<CurriculumPage<LearningLessonActivityDto>> GetActivitiesAsync(string language, string courseCode, string unitCode, string lessonCode, string locale, int pageSize, CatalogCursor? cursor, CancellationToken ct);
    Task<LearningLessonActivityDto?> GetActivityAsync(string language, string courseCode, string unitCode, string lessonCode, string activityCode, string locale, CancellationToken ct);
}
