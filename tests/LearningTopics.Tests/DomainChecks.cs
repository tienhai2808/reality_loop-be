using Domain.LearningTopics;
using Domain.Pronunciation;
using Domain.Vocabulary;

namespace LearningTopics.Tests;

internal static class DomainChecks
{
    internal static readonly DateTimeOffset Now = new(2026, 12, 2, 12, 0, 0, TimeSpan.Zero);
    public static void Run()
    {
        var topic = LearningTopic.Create(10, 1, " Numbers ", " 数字 ", true, 0, Now);
        Check.That(topic.Code == "numbers" && topic.NativeName == "数字" && topic.Version == 1, "Topic normalizes content and initializes version.");
        var entry = VocabularyEntry.Create(20, 1, "four", "四", "よん", null, true, 0, Now);
        var aliases = new[] { " し " };
        var item = LearningTopicItem.Create(30, topic, entry, "4", aliases, 0, Now);
        aliases[0] = "mutated";
        var output = item.AcceptedAnswers;
        output[0] = "mutated";
        Check.That(item.Accepts("よん", entry) && item.Accepts(" し ", entry) && !item.Accepts("ご", entry), "Primary and alternative readings are accepted exactly after normalization.");
        Check.That(item.AcceptedAnswers.SequenceEqual(new[] { "し" }), "Alternative readings own their input and output storage.");
        var foreign = VocabularyEntry.Create(21, 2, "four", "vier", null, null, true, 0, Now);
        Check.Throws<ArgumentException>(() => LearningTopicItem.Create(31, topic, foreign, "4", [], 0, Now), "A topic cannot link vocabulary from another language.");
        Check.Throws<ArgumentException>(() => item.Accepts("vier", foreign), "Grading requires the linked source entry.");
        foreach (var invalid in new[] { new[] { "one", "ONE" }, new[] { " " }, new[] { "a", "b", "c", "d", "e" }, new[] { "Café", "Cafe\u0301" }, new[] { "x\0" } })
            Check.Throws<ArgumentException>(() => LearningTopicItem.Create(31, topic, entry, "4", invalid, 0, Now), "Invalid alternative readings are rejected.");
        foreach (var input in new[] { " ", "\0", new string('x', 201) })
            Check.Throws<ArgumentException>(() => item.Accepts(input, entry), "Invalid submitted text is rejected.");
        var german = VocabularyEntry.Create(22, 1, "five", "fünf", null, null, true, 0, Now);
        var five = LearningTopicItem.Create(32, topic, german, "5", [], 1, Now);
        Check.That(five.Accepts(" FU\u0308NF ", german), "German answers accept case and canonically equivalent Unicode.");
        Check.Throws<ArgumentException>(() => LearningTopicRule.Create(40, topic,
            PronunciationRule.Create(41, 2, "numbers", "Numbers", true, 0, Now), 0, Now), "Rules must use the topic language.");
        Check.Throws<ArgumentOutOfRangeException>(() => LearningTopic.Create(0, 1, "numbers", "Numbers", true, 0, Now), "Snowflake IDs must be positive.");
        var translation = LearningTopicTranslation.Create(50, 10, " VI ", " Số đếm ", " Học cách đọc số. ", Now);
        Check.That(translation.Locale == "vi" && translation.Name == "Số đếm", "Translations normalize locale and text.");
        Check.Throws<ArgumentException>(() => translation.Update("changed", " ", Now.AddMinutes(1)), "Invalid translation update is atomic.");
        Check.That(translation.Name == "Số đếm" && translation.Version == 1, "Failed updates preserve previous state.");
        Check.Throws<ArgumentException>(() => topic.Update("Changed", false, 0, Now.AddTicks(-1)), "Topic updates cannot be backdated.");
        Check.That(topic.IsPublished && topic.Version == 1, "Backdated update does not mutate publication.");
        typeof(LearningTopic).GetProperty(nameof(LearningTopic.Version))!.SetValue(topic, long.MaxValue);
        Check.Throws<OverflowException>(() => topic.Update("Changed", false, 0, Now.AddMinutes(1)), "Version overflow is checked.");
        Check.That(topic.IsPublished && topic.NativeName == "数字", "Overflow leaves the topic intact.");
    }
}
