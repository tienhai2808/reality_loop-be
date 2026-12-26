using Domain.Curriculum;
using Domain.LearningProfiles;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Curriculum.Tests;

internal sealed class ApiFixture
{
    internal Dictionary<string, LearningCourse> Courses { get; } = new();
    internal Dictionary<string, LearningUnit> Units { get; } = new();
    internal Dictionary<string, LearningLesson> Lessons { get; } = new();
    internal Dictionary<string, LearningLessonActivity[]> Activities { get; } = new();
    internal static string Root(string language = "ja") => $"/api/v1/languages/{language}/learning-courses";
    internal static string Course(string language = "ja") => Root(language) + "/intro";
    internal static string Unit(string language = "ja") => Course(language) + "/units/unit";
    internal static string Lesson(string language = "ja") => Unit(language) + "/lessons/lesson";
    internal static string Activity(string code, string language = "ja") => Lesson(language) + "/activities/" + code;

    internal async Task Seed(ApplicationDbContext db, DateTimeOffset now)
    {
        var deProfile = LearningProfile.Create(7002, 7000, "de", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now);
        db.LearningProfiles.Add(deProfile);
        foreach (var (languageCode, start) in new[] { ("ja", 9000000L), ("de", 9100000L) })
        {
            var language = await db.Languages.AsNoTracking().SingleAsync(row => row.Code == languageCode);
            var course = LearningCourse.Create(start, language.Id, "intro", "Native course " + languageCode, "Native course description", true, 0, now);
            var unit = LearningUnit.Create(start + 1, course, "unit", "Native unit", "Native unit description", true, 0, now);
            var lesson = LearningLesson.Create(start + 2, unit, "lesson", "Native lesson", "Native objective", true, 0, now);
            Courses[languageCode] = course; Units[languageCode] = unit; Lessons[languageCode] = lesson;
            db.LearningCourses.AddRange(course,
                LearningCourse.Create(start + 10, language.Id, "empty", "Empty", "Empty course", true, 0, now),
                LearningCourse.Create(start + 11, language.Id, "draft", "Hidden course", "SECRET_DRAFT_COURSE", false, 0, now));
            db.LearningUnits.AddRange(unit,
                LearningUnit.Create(start + 12, course, "empty", "Empty", "Empty unit", true, 0, now),
                LearningUnit.Create(start + 13, course, "draft", "Hidden unit", "SECRET_DRAFT_UNIT", false, 0, now));
            db.LearningLessons.AddRange(lesson,
                LearningLesson.Create(start + 14, unit, "empty", "Empty", "Empty lesson", true, 0, now),
                LearningLesson.Create(start + 15, unit, "draft", "Hidden lesson", "SECRET_DRAFT_LESSON", false, 0, now));
            db.LearningCourseTranslations.AddRange(
                LearningCourseTranslation.Create(start + 20, course, "vi", "Khóa " + languageCode, "Mô tả khóa tiếng Việt.", now),
                LearningCourseTranslation.Create(start + 21, course, "en", "Course " + languageCode, "English course description.", now));
            db.LearningUnitTranslations.AddRange(
                LearningUnitTranslation.Create(start + 22, unit, "vi", "Nhóm bài", "Mô tả nhóm bài.", now),
                LearningUnitTranslation.Create(start + 23, unit, "en", "Unit", "English unit description.", now));
            db.LearningLessonTranslations.AddRange(
                LearningLessonTranslation.Create(start + 24, lesson, "vi", "Bài học", "Giới thiệu bản thân.", now),
                LearningLessonTranslation.Create(start + 25, lesson, "en", "Lesson", "Introduce yourself.", now));
            var system = await db.WritingSystems.AsNoTracking().Where(row => row.LanguageId == language.Id && row.IsPublished).OrderBy(row => row.Id).FirstAsync();
            var character = await db.WritingSystemItems.AsNoTracking().Where(row => row.WritingSystemId == system.Id &&
                db.HandwritingTemplates.Any(template => template.WritingSystemItemId == row.Id && template.IsPublished && template.Symbol == row.Symbol)).FirstAsync();
            var pronunciation = await db.PronunciationRules.AsNoTracking().FirstAsync(row => row.LanguageId == language.Id && row.IsPublished);
            var entry = await db.VocabularyEntries.AsNoTracking().FirstAsync(row => row.LanguageId == language.Id && row.IsPublished);
            var sense = await db.VocabularySenses.AsNoTracking().FirstAsync(row => row.VocabularyEntryId == entry.Id);
            var grammar = await db.GrammarPoints.AsNoTracking().FirstAsync(row => row.LanguageId == language.Id && row.IsPublished);
            var topic = await db.LearningTopics.AsNoTracking().SingleAsync(row => row.LanguageId == language.Id && row.Code == "numbers");
            var passage = await db.ReadingPassages.AsNoTracking().Where(row => row.LanguageId == language.Id && row.IsPublished).OrderBy(row => row.Id).FirstAsync();
            LearningActivitySource[] sources = [
                LearningActivitySource.ForWritingSystem(system, LearningActivityKind.WritingSystemStudy),
                LearningActivitySource.ForWritingSystem(system, LearningActivityKind.WritingSystemPractice),
                LearningActivitySource.ForHandwriting(system, character), LearningActivitySource.ForPronunciation(pronunciation),
                LearningActivitySource.ForVocabulary(entry, sense), LearningActivitySource.ForGrammar(grammar, LearningActivityKind.GrammarStudy),
                LearningActivitySource.ForGrammar(grammar, LearningActivityKind.GrammarPractice), LearningActivitySource.ForTopic(topic, LearningActivityKind.LearningTopicStudy),
                LearningActivitySource.ForTopic(topic, LearningActivityKind.LearningTopicPractice), LearningActivitySource.ForTopic(topic, LearningActivityKind.ListeningPractice),
                LearningActivitySource.ForReading(passage, LearningActivityKind.ReadingStudy), LearningActivitySource.ForReading(passage, LearningActivityKind.ReadingPractice)
            ];
            var activities = sources.Select(source => LearningLessonActivity.Create(start + 100 + (int)source.Kind, lesson,
                "step-" + (int)source.Kind, source, true, (int)source.Kind / 2, now)).ToArray();
            Activities[languageCode] = activities;
            db.LearningLessonActivities.AddRange(activities);
            db.LearningLessonActivities.Add(LearningLessonActivity.Create(start + 200, lesson, "draft", sources[0], false, 0, now));
            var entryIds = await db.LearningTopicItems.Where(row => row.LearningTopicId == topic.Id).Select(row => row.VocabularyEntryId).ToArrayAsync();
            await db.VocabularyEntries.Where(row => entryIds.Contains(row.Id)).ExecuteUpdateAsync(set => set.SetProperty(row => row.AudioUrl,
                row => "https://audio.test.invalid/" + row.Id.ToString() + ".mp3"));
        }
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();
    }
}
