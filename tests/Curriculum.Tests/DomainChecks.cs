using System.Reflection;
using System.Text.Json;
using Domain.Curriculum;
using Domain.Grammar;
using Domain.LearningTopics;
using Domain.Pronunciation;
using Domain.Reading;
using Domain.Vocabulary;
using Domain.WritingSystems;

namespace Curriculum.Tests;

internal static class DomainChecks
{
    internal static readonly DateTimeOffset Now = new(2026, 12, 20, 12, 0, 0, TimeSpan.FromHours(7));
    internal static LearningCourse Course(long id = 10, long languageId = 1) => LearningCourse.Create(id, languageId, "intro", "Einführung", "Grundlagen lernen.", false, 0, Now);
    internal static LearningUnit Unit(LearningCourse? parent = null) => LearningUnit.Create(20, parent ?? Course(), "greetings", "Begrüßung", "Menschen kennenlernen.", false, 0, Now);
    internal static LearningLesson Lesson(LearningUnit? parent = null) => LearningLesson.Create(30, parent ?? Unit(), "introductions", "Vorstellung", "Sich vorstellen können.", false, 0, Now);
    internal static LearningActivitySource[] Sources(long languageId = 1)
    {
        var system = WritingSystem.Create(101, languageId, "letters", "Alphabet", false, 0, Now);
        var item = WritingSystemItem.Create(102, system.Id, "a", "A", 0, 0, 0, Now);
        var pronunciation = PronunciationRule.Create(103, languageId, "vowels", "Vokale", false, 0, Now);
        var entry = VocabularyEntry.Create(104, languageId, "hallo", "Hallo", null, null, false, 0, Now);
        var sense = VocabularySense.Create(105, entry.Id, "greeting", PartOfSpeech.Interjection, 0, Now);
        var grammar = GrammarPoint.Create(106, languageId, "present", "Präsens", "Ich bin ...", false, 0, Now);
        var topic = LearningTopic.Create(107, languageId, "greetings", "Begrüßung", false, 0, Now);
        var passage = ReadingPassage.Create(108, languageId, "intro", "Anna", "Anna lernt Deutsch.", false, 0, Now);
        return [
            LearningActivitySource.ForWritingSystem(system, LearningActivityKind.WritingSystemStudy),
            LearningActivitySource.ForWritingSystem(system, LearningActivityKind.WritingSystemPractice),
            LearningActivitySource.ForHandwriting(system, item), LearningActivitySource.ForPronunciation(pronunciation),
            LearningActivitySource.ForVocabulary(entry, sense),
            LearningActivitySource.ForGrammar(grammar, LearningActivityKind.GrammarStudy),
            LearningActivitySource.ForGrammar(grammar, LearningActivityKind.GrammarPractice),
            LearningActivitySource.ForTopic(topic, LearningActivityKind.LearningTopicStudy),
            LearningActivitySource.ForTopic(topic, LearningActivityKind.LearningTopicPractice),
            LearningActivitySource.ForTopic(topic, LearningActivityKind.ListeningPractice),
            LearningActivitySource.ForReading(passage, LearningActivityKind.ReadingStudy),
            LearningActivitySource.ForReading(passage, LearningActivityKind.ReadingPractice)
        ];
    }
    private static void Set(object instance, string property, object value) => instance.GetType().GetProperty(property, BindingFlags.Public | BindingFlags.Instance)!.SetValue(instance, value);
    private static string State(object value) => JsonSerializer.Serialize(value, value.GetType());

    internal static void Run()
    {
        var course = LearningCourse.Create(10, 1, " INTRO ", " Cafe\u0301 ", " Grundlagen ", false, 0, Now);
        Check.That(course.Code == "intro" && course.NativeTitle == "Café" && course.NativeDescription == "Grundlagen" && course.Version == 1 &&
            course.CreatedAt.Offset == TimeSpan.Zero && course.UpdatedAt == course.CreatedAt, "Course normalizes text/code and starts at version1 with UTC timestamps.");
        foreach (var id in new[] { 0L, -1L }) Check.Throws<ArgumentOutOfRangeException>(() => LearningCourse.Create(id, 1, "a", "A", "B", false, 0, Now), "Positive Snowflake IDs are required.");
        Check.Throws<ArgumentOutOfRangeException>(() => Course(languageId: 0), "Language ID must be positive.");
        foreach (var code in new[] { "", " ", "bad_code", "1bad", new string('x', 65), "a\0" })
            Check.Throws<ArgumentException>(() => LearningCourse.Create(1, 1, code, "A", "B", false, 0, Now), "Stable content codes follow catalog rules.");
        foreach (var title in new[] { " ", new string('x', 201), "a\0" })
            Check.Throws<ArgumentException>(() => LearningCourse.Create(1, 1, "a", title, "B", false, 0, Now), "Titles are bounded required text.");
        foreach (var description in new[] { " ", new string('x', 4001), "a\0" })
            Check.Throws<ArgumentException>(() => LearningCourse.Create(1, 1, "a", "A", description, false, 0, Now), "Descriptions are bounded required text.");
        var unit = Unit(course); var lesson = Lesson(unit);
        Check.That(unit.LearningCourseId == course.Id && lesson.LearningUnitId == unit.Id && unit.LanguageId == course.LanguageId && lesson.LanguageId == course.LanguageId,
            "Language scope is inherited from the parent while composing a draft hierarchy.");
        Check.Throws<ArgumentException>(() => LearningUnit.Create(20, course, "a", "A", "B", false, 0, Now.AddTicks(-1)), "Unit cannot predate the parent update.");
        Check.Throws<ArgumentException>(() => LearningLesson.Create(30, unit, "a", "A", "B", false, 0, Now.AddTicks(-1)), "Lesson cannot predate the parent update.");
        foreach (var objective in new[] { " ", new string('x', 1001), "a\0" })
            Check.Throws<ArgumentException>(() => LearningLesson.Create(30, unit, "a", "A", objective, false, 0, Now), "A lesson has a bounded learning objective.");
        var sources = Sources();
        Check.That(sources.Select(source => source.Kind).Order().SequenceEqual(Enum.GetValues<LearningActivityKind>().Order()), "Every supported activity kind has a typed source factory.");
        foreach (var source in sources)
        {
            var activity = LearningLessonActivity.Create(40 + (int)source.Kind, lesson, "step-" + (int)source.Kind, source, false, (int)source.Kind, Now);
            Check.That(activity.Kind == source.Kind && activity.LanguageId == 1 && activity.LearningLessonId == lesson.Id && activity.Version == 1,
                "Every kind binds a same-language catalog source to its lesson.");
            var before = State(activity);
            Check.Throws<ArgumentOutOfRangeException>(() => activity.Update(true, -1, Now), "Negative activity order is rejected.");
            Check.That(before == State(activity), "Rejected activity update is atomic.");
            activity.Update(true, 2, Now.AddMinutes(1));
            Check.That(activity.Version == 2 && activity.IsPublished && activity.SortOrder == 2, "Activity changes publication/order with a version increment.");
            Check.Throws<ArgumentException>(() => activity.Update(false, 0, Now), "Activity timestamps never move backward.");
            Set(activity, "Version", long.MaxValue); before = State(activity);
            Check.Throws<OverflowException>(() => activity.Update(false, 0, Now.AddMinutes(2)), "Activity version overflow is checked.");
            Check.That(before == State(activity), "Activity overflow preserves all state.");
        }
        Check.Throws<ArgumentException>(() => LearningLessonActivity.Create(1, lesson, "a", Sources(2)[0], false, 0, Now), "Cross-language activity sources are rejected.");
        Check.Throws<ArgumentException>(() => LearningLessonActivity.Create(1, lesson, "a", sources[0], false, 0, Now.AddTicks(-1)), "Activity cannot predate lesson or source.");
        Check.Throws<ArgumentException>(() => LearningActivitySource.ForVocabulary(
            VocabularyEntry.Create(100, 1, "a", "A", null, null, false, 0, Now), VocabularySense.Create(200, 999, "a", PartOfSpeech.Noun, 0, Now)), "Vocabulary sense must belong to its entry.");
        Check.Throws<ArgumentException>(() => LearningActivitySource.ForHandwriting(
            WritingSystem.Create(100, 1, "a", "A", false, 0, Now), WritingSystemItem.Create(200, 999, "a", "A", 0, 0, 0, Now)), "Handwriting character must belong to its system.");
        foreach (var kind in new[] { (LearningActivityKind)999, LearningActivityKind.VocabularyStudy })
        {
            Check.Throws<ArgumentOutOfRangeException>(() => LearningActivitySource.ForWritingSystem(WritingSystem.Create(1, 1, "a", "A", false, 0, Now), kind), "Writing source limits its activity kinds.");
            Check.Throws<ArgumentOutOfRangeException>(() => LearningActivitySource.ForGrammar(GrammarPoint.Create(1, 1, "a", "A", "B", false, 0, Now), kind), "Grammar source limits its activity kinds.");
            Check.Throws<ArgumentOutOfRangeException>(() => LearningActivitySource.ForTopic(LearningTopic.Create(1, 1, "a", "A", false, 0, Now), kind), "Topic source limits its activity kinds.");
            Check.Throws<ArgumentOutOfRangeException>(() => LearningActivitySource.ForReading(ReadingPassage.Create(1, 1, "a", "A", "B", false, 0, Now), kind), "Reading source limits its activity kinds.");
        }
        var translated = LearningCourseTranslation.Create(50, course, " VI ", " Khóa học ", " Nội dung ", Now);
        Check.That(translated.Locale == "vi" && translated.CourseVersion == 1 && translated.Title == "Khóa học", "Translation captures normalized locale and current source revision.");
        course.Update("Neu", "Neuer Kurs.", true, 1, Now.AddMinutes(1));
        Check.That(course.Version == 2 && translated.CourseVersion == 1, "Editing source leaves a revision marker on the previous translation.");
        Check.Throws<ArgumentException>(() => translated.Update(Course(11), "A", "B", Now.AddMinutes(1)), "Translation source is immutable.");
        Check.Throws<ArgumentException>(() => translated.Update(course, "A", "B", Now), "Translation refresh cannot predate its source.");
        translated.Update(course, "Mới", "Nội dung mới.", Now.AddMinutes(1));
        Check.That(translated.Version == 2 && translated.CourseVersion == 2, "Translation refresh advances both its own and source revision marker.");
        foreach (var locale in new[] { " ", "en_US", "v", new string('x', 36) })
            Check.Throws<ArgumentException>(() => LearningCourseTranslation.Create(50, course, locale, "A", "B", Now.AddMinutes(1)), "Locale uses the shared language-tag validator.");
        var unitTranslation = LearningUnitTranslation.Create(51, unit, "en", "Unit", "Description", Now);
        var lessonTranslation = LearningLessonTranslation.Create(52, lesson, "en", "Lesson", "Objective", Now);
        unit.Update("Neu", "Neu", true, 1, Now.AddMinutes(1)); lesson.Update("Neu", "Neu", true, 1, Now.AddMinutes(1));
        unitTranslation.Update(unit, "New", "New", Now.AddMinutes(1)); lessonTranslation.Update(lesson, "New", "New", Now.AddMinutes(1));
        Check.That(unitTranslation.UnitVersion == 2 && lessonTranslation.LessonVersion == 2 && unitTranslation.Version == 2 && lessonTranslation.Version == 2,
            "Unit and lesson translations follow the same controlled revision behavior.");
        foreach (var entity in new object[] { course, unit, lesson, translated, unitTranslation, lessonTranslation })
        {
            Set(entity, "Version", long.MaxValue); var before = State(entity);
            switch (entity)
            {
                case LearningCourse value: Check.Throws<OverflowException>(() => value.Update("A", "B", false, 0, Now.AddMinutes(2)), "Course overflow is checked."); break;
                case LearningUnit value: Check.Throws<OverflowException>(() => value.Update("A", "B", false, 0, Now.AddMinutes(2)), "Unit overflow is checked."); break;
                case LearningLesson value: Check.Throws<OverflowException>(() => value.Update("A", "B", false, 0, Now.AddMinutes(2)), "Lesson overflow is checked."); break;
                case LearningCourseTranslation value: Check.Throws<OverflowException>(() => value.Update(Course(), "A", "B", Now.AddMinutes(2)), "Course translation overflow is checked."); break;
                case LearningUnitTranslation value: Check.Throws<OverflowException>(() => value.Update(Unit(), "A", "B", Now.AddMinutes(2)), "Unit translation overflow is checked."); break;
                case LearningLessonTranslation value: Check.Throws<OverflowException>(() => value.Update(Lesson(), "A", "B", Now.AddMinutes(2)), "Lesson translation overflow is checked."); break;
            }
            Check.That(before == State(entity), "Rejected catalog update preserves every field.");
        }
    }
}
