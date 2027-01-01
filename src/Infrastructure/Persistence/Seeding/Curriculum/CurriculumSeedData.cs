using System.Text.Json;
using System.Text.Json.Serialization;
using Domain.Curriculum;
using Infrastructure.Persistence.Seeding.LearningTopics;
using Infrastructure.Persistence.Seeding.Reading;

namespace Infrastructure.Persistence.Seeding.Curriculum;

internal static class CurriculumSeedData
{
    private static readonly DateTimeOffset PublishedAt = new(2026, 12, 20, 0, 0, 0, TimeSpan.Zero);
    // IdGen default layout, generator 1023, original seed millisecond +24/+25.
    // Per language: course 1; course translations 10..11; units 101..120;
    // unit translations 200..239; lessons 401..460; lesson translations 500..619;
    // activities 1000..3399 (40 slots per lesson). Never renumber existing keys.
    private static readonly IReadOnlyDictionary<string, long> Allocations = new Dictionary<string, long>(StringComparer.Ordinal)
    {
        ["ja"] = 1_563_703_640_168_853_504L,
        ["de"] = 1_563_703_640_173_047_808L
    };

    public static readonly LearningCourse[] Courses;
    public static readonly LearningCourseTranslation[] CourseTranslations;
    public static readonly LearningUnit[] Units;
    public static readonly LearningUnitTranslation[] UnitTranslations;
    public static readonly LearningLesson[] Lessons;
    public static readonly LearningLessonTranslation[] LessonTranslations;
    public static readonly LearningLessonActivity[] Activities;

    static CurriculumSeedData()
    {
        using var resource = typeof(CurriculumSeedData).Assembly.GetManifestResourceStream("Curriculum.courses.json")
            ?? throw new InvalidOperationException("Embedded curriculum seed is missing.");
        var definitions = JsonSerializer.Deserialize<CurriculumSeedCourse[]>(resource, new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
            Converters = { new JsonStringEnumConverter<LearningActivityKind>(allowIntegerValues: false) }
        }) ?? throw new InvalidOperationException("Curriculum seed must contain a course array.");
        if (!definitions.Select(row => row.LanguageCode).Order(StringComparer.Ordinal).SequenceEqual(Allocations.Keys.Order(StringComparer.Ordinal)))
            throw new InvalidOperationException("Curriculum seed needs exactly one course per reserved language.");

        var languages = CatalogSeedData.LanguageRows.ToDictionary(row => row.Code, StringComparer.Ordinal);
        var systems = CatalogSeedData.WritingSystemRows.ToDictionary(row => (row.LanguageId, row.Code));
        var characters = CatalogSeedData.WritingSystemItemRows.ToDictionary(row => (row.WritingSystemId, row.Code));
        var rules = CatalogSeedData.PronunciationRuleRows.ToDictionary(row => (row.LanguageId, row.Code));
        var entries = CatalogSeedData.VocabularyEntryRows.ToDictionary(row => (row.LanguageId, row.Code));
        var senses = CatalogSeedData.VocabularySenseRows.ToDictionary(row => (row.VocabularyEntryId, row.Code));
        var grammar = CatalogSeedData.GrammarPointRows.ToDictionary(row => (row.LanguageId, row.Code));
        var topics = LearningTopicSeedData.TopicRows.Concat(TimeAndCalendarSeedData.TopicRows).Concat(EverydayTopicSeedData.TopicRows)
            .ToDictionary(row => (row.LanguageId, row.Code));
        var passages = ReadingSeedData.Passages.ToDictionary(row => (row.LanguageId, row.Code));

        LearningActivitySource Resolve(long languageId, CurriculumSeedActivity activity)
        {
            var paired = activity.Kind is LearningActivityKind.VocabularyStudy or LearningActivityKind.HandwritingPractice;
            if (paired != !string.IsNullOrWhiteSpace(activity.RelatedCode))
                throw new InvalidOperationException($"Activity {activity.Code} has an invalid paired source code.");
            var key = (languageId, activity.SourceCode);
            var source = activity.Kind switch
            {
                LearningActivityKind.WritingSystemStudy or LearningActivityKind.WritingSystemPractice =>
                    LearningActivitySource.ForWritingSystem(systems[key], activity.Kind),
                LearningActivityKind.HandwritingPractice => LearningActivitySource.ForHandwriting(systems[key],
                    characters[(systems[key].Id, activity.RelatedCode!)]),
                LearningActivityKind.PronunciationStudy => LearningActivitySource.ForPronunciation(rules[key]),
                LearningActivityKind.VocabularyStudy => LearningActivitySource.ForVocabulary(entries[key],
                    senses[(entries[key].Id, activity.RelatedCode!)]),
                LearningActivityKind.GrammarStudy or LearningActivityKind.GrammarPractice => LearningActivitySource.ForGrammar(grammar[key], activity.Kind),
                LearningActivityKind.LearningTopicStudy or LearningActivityKind.LearningTopicPractice or LearningActivityKind.ListeningPractice =>
                    LearningActivitySource.ForTopic(topics[key], activity.Kind),
                LearningActivityKind.ReadingStudy or LearningActivityKind.ReadingPractice => LearningActivitySource.ForReading(passages[key], activity.Kind),
                _ => throw new InvalidOperationException($"Unsupported curriculum activity kind: {activity.Kind}.")
            };
            return source;
        }

        static void ValidateKeys<T>(T[] rows, Func<T, int> key, Func<T, string> code, int maximum)
        {
            if (rows.Length == 0 || rows.Any(row => key(row) < 1 || key(row) > maximum) ||
                rows.Select(key).Distinct().Count() != rows.Length || rows.Select(code).Distinct(StringComparer.Ordinal).Count() != rows.Length)
                throw new InvalidOperationException("Curriculum keys/codes must be unique, nonempty and within their reserved slots.");
        }

        var courses = new List<LearningCourse>(); var courseTexts = new List<LearningCourseTranslation>();
        var units = new List<LearningUnit>(); var unitTexts = new List<LearningUnitTranslation>();
        var lessons = new List<LearningLesson>(); var lessonTexts = new List<LearningLessonTranslation>();
        var activities = new List<LearningLessonActivity>();
        foreach (var definition in definitions.OrderBy(row => row.LanguageCode, StringComparer.Ordinal))
        {
            var allocation = Allocations[definition.LanguageCode];
            var course = LearningCourse.Create(allocation + 1, languages[definition.LanguageCode].Id, definition.Code,
                definition.Title.Native, definition.Description.Native, true, 0, PublishedAt);
            courses.Add(course);
            courseTexts.Add(LearningCourseTranslation.Create(allocation + 10, course, "vi", definition.Title.Vi, definition.Description.Vi, PublishedAt));
            courseTexts.Add(LearningCourseTranslation.Create(allocation + 11, course, "en", definition.Title.En, definition.Description.En, PublishedAt));
            ValidateKeys(definition.Units, row => row.Key, row => row.Code, 20);
            ValidateKeys(definition.Units.SelectMany(row => row.Lessons).ToArray(), row => row.Key, row => row.Code, 60);
            foreach (var group in definition.Units.OrderBy(row => row.Key))
            {
                if (group.Lessons.Length == 0) throw new InvalidOperationException("Seed units must contain lessons.");
                var unit = LearningUnit.Create(allocation + 100 + group.Key, course, group.Code, group.Title.Native,
                    group.Description.Native, true, group.Key - 1, PublishedAt);
                units.Add(unit);
                unitTexts.Add(LearningUnitTranslation.Create(allocation + 200 + (group.Key - 1) * 2, unit, "vi", group.Title.Vi, group.Description.Vi, PublishedAt));
                unitTexts.Add(LearningUnitTranslation.Create(allocation + 201 + (group.Key - 1) * 2, unit, "en", group.Title.En, group.Description.En, PublishedAt));
                foreach (var item in group.Lessons.OrderBy(row => row.Key))
                {
                    var lesson = LearningLesson.Create(allocation + 400 + item.Key, unit, item.Code, item.Title.Native,
                        item.Objective.Native, true, item.Key - 1, PublishedAt);
                    lessons.Add(lesson);
                    lessonTexts.Add(LearningLessonTranslation.Create(allocation + 500 + (item.Key - 1) * 2, lesson, "vi", item.Title.Vi, item.Objective.Vi, PublishedAt));
                    lessonTexts.Add(LearningLessonTranslation.Create(allocation + 501 + (item.Key - 1) * 2, lesson, "en", item.Title.En, item.Objective.En, PublishedAt));
                    ValidateKeys(item.Activities, row => row.Key, row => row.Code, 40);
                    foreach (var activity in item.Activities.OrderBy(row => row.Key))
                        activities.Add(LearningLessonActivity.Create(allocation + 1000 + (item.Key - 1) * 40 + activity.Key - 1,
                            lesson, activity.Code, Resolve(course.LanguageId, activity), true, activity.Key - 1, PublishedAt));
                }
            }
        }
        Courses = courses.ToArray(); CourseTranslations = courseTexts.ToArray();
        Units = units.ToArray(); UnitTranslations = unitTexts.ToArray();
        Lessons = lessons.ToArray(); LessonTranslations = lessonTexts.ToArray(); Activities = activities.ToArray();
    }
}
