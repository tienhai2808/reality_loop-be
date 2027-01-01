using System.Globalization;
using Application.Common.Exceptions;
using Domain.LearningLessons;

namespace Application.LearningLessons.Validation;

internal static class LearningLessonValidation
{
    public static void Id(long id) { if (id <= 0) throw new RequestValidationException("A positive profile, lesson, session or item ID is required."); }
    public static void OptionalId(long? id) { if (id.HasValue) Id(id.Value); }
    public static void Version(long version) { if (version <= 0) throw new RequestValidationException("A positive version is required."); }
    public static void Status(LearningLessonSessionStatus? status)
    { if (status.HasValue && !Enum.IsDefined(status.Value)) throw new RequestValidationException("Unknown lesson session status."); }
    public static long? Page(int size, string? cursor)
    {
        if (size is < 1 or > 100) throw new RequestValidationException("Page size must be between 1 and 100.");
        if (cursor is null) return null;
        if (cursor.Length > 19 || !long.TryParse(cursor, NumberStyles.None, CultureInfo.InvariantCulture, out var value) || value <= 0)
            throw new RequestValidationException("Invalid lesson cursor.");
        return value;
    }
}
