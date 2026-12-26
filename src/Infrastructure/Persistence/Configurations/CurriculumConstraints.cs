namespace Infrastructure.Persistence.Configurations;

internal static class CurriculumConstraints
{
    internal const string Locale = "^[a-z]{2,8}(-[a-z0-9]{1,8})*$";
    private const string SourceCount = "num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id)";

    internal static readonly string ActivitySource = $"""
        (kind IN ('WritingSystemStudy', 'WritingSystemPractice') AND writing_system_id IS NOT NULL AND {SourceCount} = 1)
        OR (kind = 'HandwritingPractice' AND writing_system_id IS NOT NULL AND writing_system_item_id IS NOT NULL AND {SourceCount} = 2)
        OR (kind = 'PronunciationStudy' AND pronunciation_rule_id IS NOT NULL AND {SourceCount} = 1)
        OR (kind = 'VocabularyStudy' AND vocabulary_entry_id IS NOT NULL AND vocabulary_sense_id IS NOT NULL AND {SourceCount} = 2)
        OR (kind IN ('GrammarStudy', 'GrammarPractice') AND grammar_point_id IS NOT NULL AND {SourceCount} = 1)
        OR (kind IN ('LearningTopicStudy', 'LearningTopicPractice', 'ListeningPractice') AND learning_topic_id IS NOT NULL AND {SourceCount} = 1)
        OR (kind IN ('ReadingStudy', 'ReadingPractice') AND reading_passage_id IS NOT NULL AND {SourceCount} = 1)
        """;
}
