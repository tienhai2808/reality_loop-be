using Domain.Curriculum;
using Domain.Grammar;
using Domain.GrammarPractice;
using Domain.Handwriting;
using Domain.Languages;
using Domain.LearningLessons;
using Domain.LearningProfiles;
using Domain.LearningProgress;
using Domain.LearningTopics;
using Domain.LearningTopicPractice;
using Domain.ListeningPractice;
using Domain.Pronunciation;
using Domain.Reading;
using Domain.ReadingPractice;
using Domain.Vocabulary;
using Domain.WritingSystems;
using Domain.WritingSystemPractice;

namespace LearningLessons.Tests;

internal sealed class Fixture
{
    internal static readonly DateTimeOffset Now = new(2027, 1, 1, 12, 0, 0, TimeSpan.FromHours(7));
    internal Language Language { get; } = Language.Create(70010, "es", "Español", true, 0, Now);
    internal LearningProfile Profile { get; } = LearningProfile.Create(70001, 70000, "es", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, Now);
    internal LearningCourse Course { get; }
    internal LearningUnit Unit { get; }
    internal LearningLesson Lesson { get; }
    internal WritingSystem System { get; }
    internal WritingSystemItem Character { get; }
    internal WritingSystemItemReading Reading { get; }
    internal HandwritingTemplate Template { get; }
    internal PronunciationRule Rule { get; }
    internal VocabularyEntry Entry { get; }
    internal VocabularySense Sense { get; }
    internal GrammarPoint Grammar { get; }
    internal LearningTopic Topic { get; }
    internal ReadingPassage Passage { get; }
    internal LearningLessonTranslation Translation { get; }
    internal List<object> Content { get; } = [];
    internal LearningLessonActivity[] Activities { get; }
    internal LearningActivitySource[] Sources { get; }

    internal Fixture()
    {
        Course = LearningCourse.Create(70020, Language.Id, "intro", "Inicio", "Introducción.", true, 0, Now);
        Unit = LearningUnit.Create(70021, Course, "first", "Primero", "Primeros pasos.", true, 0, Now);
        Lesson = LearningLesson.Create(70022, Unit, "greetings", "Saludos", "Saludar.", true, 0, Now);
        System = WritingSystem.Create(70030, Language.Id, "latin", "Latino", true, 0, Now);
        Character = WritingSystemItem.Create(70031, System.Id, "a", "A", 0, null, null, Now);
        Reading = WritingSystemItemReading.Create(70032, Character.Id, "a", "a", "test", null, 0, Now);
        var line = new InkDrawing(new[] { new[] { new InkPoint(0.1, 0.1), new InkPoint(0.9, 0.9) } });
        Template = HandwritingTemplate.Create(70033, Character, 1, line, "https://test.invalid/source", "one", "Test", "CC0", "https://test.invalid/license", true, Now);
        Rule = PronunciationRule.Create(70040, Language.Id, "vowels", "Vocales", true, 0, Now);
        Entry = VocabularyEntry.Create(70050, Language.Id, "hola", "hola", null, null, true, 0, Now);
        Sense = VocabularySense.Create(70051, Entry.Id, "greeting", PartOfSpeech.Interjection, 0, Now);
        Grammar = GrammarPoint.Create(70060, Language.Id, "present", "Presente", "Yo ...", true, 0, Now);
        Topic = LearningTopic.Create(70070, Language.Id, "numbers", "Números", true, 0, Now);
        Passage = ReadingPassage.Create(70080, Language.Id, "school", "Escuela", "Ana estudia.", true, 0, Now);
        Translation = LearningLessonTranslation.Create(70090, Lesson, "vi", "Chào hỏi", "Biết chào hỏi.", Now);
        Sources = [LearningActivitySource.ForWritingSystem(System, LearningActivityKind.WritingSystemStudy),
            LearningActivitySource.ForWritingSystem(System, LearningActivityKind.WritingSystemPractice),
            LearningActivitySource.ForHandwriting(System, Character), LearningActivitySource.ForPronunciation(Rule),
            LearningActivitySource.ForVocabulary(Entry, Sense), LearningActivitySource.ForGrammar(Grammar, LearningActivityKind.GrammarStudy),
            LearningActivitySource.ForGrammar(Grammar, LearningActivityKind.GrammarPractice), LearningActivitySource.ForTopic(Topic, LearningActivityKind.LearningTopicStudy),
            LearningActivitySource.ForTopic(Topic, LearningActivityKind.LearningTopicPractice), LearningActivitySource.ForTopic(Topic, LearningActivityKind.ListeningPractice),
            LearningActivitySource.ForReading(Passage, LearningActivityKind.ReadingStudy), LearningActivitySource.ForReading(Passage, LearningActivityKind.ReadingPractice)];
        Activities = Sources.Select(source => LearningLessonActivity.Create(71000 + (int)source.Kind, Lesson, "step-" + (int)source.Kind, source, true, (int)source.Kind, Now)).ToArray();
        Content.AddRange([Language, Course, Unit, Lesson, System, Character, Reading, Template, Rule, Entry, Sense, Grammar, Topic, Passage, Translation]);
        Content.AddRange(Activities);
    }

    internal LearningLessonActivitySnapshot[] Snapshots(params LearningActivityKind[] kinds) => Sources.Where(source => kinds.Length == 0 || kinds.Contains(source.Kind))
        .Select(source => LearningLessonActivitySnapshot.Create(72000 + (int)source.Kind, Activities[(int)source.Kind], source,
            source.Kind == LearningActivityKind.HandwritingPractice ? Template : null)).ToArray();
    internal LearningLessonSession Session(long id = 73000, LearningLessonActivitySnapshot[]? items = null, LearningProfile? profile = null, DateTimeOffset? now = null, Guid? request = null) =>
        LearningLessonSession.Create(id, request ?? Guid.NewGuid(), profile ?? Profile, Language, Course, Unit, Lesson, Translation, items ?? Snapshots(), now ?? Now);
    internal LearningLessonProgress Progress(long id = 79000, DateTimeOffset? now = null) => LearningLessonProgress.Create(id, Profile, Language, Course, Unit, Lesson, now ?? Now);

    internal (LearningLessonPracticeEvidence Evidence, object Result) Practice(LearningActivityKind kind, long id = 80000, LearningProfile? owner = null, DateTimeOffset? started = null)
    {
        var profile = owner ?? Profile; var start = started ?? Now; var end = start.AddSeconds(1);
        switch (kind)
        {
            case LearningActivityKind.WritingSystemPractice:
                var writing = WritingSystemPracticeSession.Create(id, profile, System, Language,
                    [WritingSystemPracticeQuestion.Create(id + 1, Character, Reading, [Reading], ["a", "b"])], start);
                writing.Answer(id + 1, 0, end); return (LearningLessonPracticeEvidence.From(writing), writing);
            case LearningActivityKind.HandwritingPractice:
                var feedback = HandwritingFeedback.Evaluated(1, [new HandwritingStrokeFeedback(0, 100, 0, 1, [])]);
                var attempt = HandwritingPracticeAttempt.Create(id, profile, System, Language, "test",
                    [new HandwritingPracticeAnswer(id + 1, Template, Character, Template.Drawing, feedback)], start);
                return (LearningLessonPracticeEvidence.From(attempt, id + 1), attempt);
            case LearningActivityKind.GrammarPractice:
                var questions = Enumerable.Range(0, 5).Select(index =>
                {
                    var exercise = GrammarExercise.Create(id + 100 + index, Grammar.Id, "q-" + id + "-" + index, "Yo {blank}.", ["a", "b"], 0, true, index, Now);
                    var tr = GrammarExerciseTranslation.Create(id + 200 + index, exercise.Id, "vi", "Chọn.", "Giải thích.", Now);
                    Content.AddRange([exercise, tr]);
                    return GrammarPracticeQuestion.Create(id + 1 + index, exercise, tr, Grammar, Language, [0, 1]);
                }).ToArray();
                var grammar = GrammarPracticeSession.Create(id, profile, Language, questions, start, Grammar);
                foreach (var q in grammar.Items) grammar.Answer(q.Id, 0, end);
                return (LearningLessonPracticeEvidence.From(grammar), grammar);
            case LearningActivityKind.LearningTopicPractice:
            case LearningActivityKind.ListeningPractice:
                var pairs = Enumerable.Range(0, 5).Select(index =>
                {
                    var entry = VocabularyEntry.Create(id + 100 + index, Language.Id, "word-" + id + "-" + index, "word-" + id + "-" + index, null, "https://test.invalid/a.mp3", true, index, Now);
                    var item = LearningTopicItem.Create(id + 200 + index, Topic, entry, entry.Term, [], index, Now);
                    Content.AddRange([entry, item]); return (entry, item);
                }).ToArray();
                if (kind == LearningActivityKind.LearningTopicPractice)
                {
                    var topic = LearningTopicPracticeSession.Create(id, Guid.NewGuid(), profile, Topic, Language, pairs.Select((pair, index) =>
                        LearningTopicPracticeQuestion.Create(id + 1 + index, Topic, pair.item, pair.entry, Language, [pair.entry.Term, "other"])).ToArray(), start);
                    foreach (var q in topic.Items) topic.Answer(q.Id, 0, end);
                    return (LearningLessonPracticeEvidence.From(topic), topic);
                }
                var listening = ListeningPracticeSession.Create(id, Guid.NewGuid(), profile, Topic, Language, pairs.Select((pair, index) =>
                    ListeningPracticeQuestion.Create(id + 1 + index, Topic, pair.item, pair.entry, Language, [pair.item.DisplayText, "other"])).ToArray(), start);
                foreach (var q in listening.Items) listening.Answer(q.Id, 0, end);
                return (LearningLessonPracticeEvidence.From(listening), listening);
            case LearningActivityKind.ReadingPractice:
                var question = ReadingQuestion.Create(id + 100, Passage, "q-" + id, "¿Quién?", ["Ana", "Eva"], 0, true, 0, Now);
                var text = ReadingQuestionTranslation.Create(id + 200, question, "vi", "Ai?", ["Ana", "Eva"], "Ana.", Now);
                Content.AddRange([question, text]);
                var reading = ReadingPracticeSession.Create(id, Guid.NewGuid(), profile, Passage, Language, null,
                    [ReadingPracticeQuestion.Create(id + 1, Passage, question, text)], start);
                reading.Answer(id + 1, 0, end); return (LearningLessonPracticeEvidence.From(reading), reading);
            default: throw new ArgumentOutOfRangeException(nameof(kind));
        }
    }
}
