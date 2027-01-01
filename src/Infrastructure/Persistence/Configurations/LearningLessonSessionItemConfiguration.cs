using Domain.GrammarPractice;
using Domain.Handwriting;
using Domain.LearningTopicPractice;
using Domain.ListeningPractice;
using Domain.ReadingPractice;
using Domain.WritingSystemPractice;
using Domain.Curriculum;
using Domain.Languages;
using Domain.LearningLessons;
using Domain.LearningProfiles;
using Domain.LearningProgress;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningLessonSessionItemConfiguration : IEntityTypeConfiguration<LearningLessonSessionItem>
{
    public void Configure(EntityTypeBuilder<LearningLessonSessionItem> builder)
    {
        builder.ToTable("learning_lesson_session_items", table =>
        {
            table.HasCheckConstraint("ck_lesson_items_ids", "id > 0 AND session_id > 0 AND learning_profile_id > 0 AND learning_lesson_id > 0 AND language_id > 0 AND learning_lesson_activity_id > 0");
            table.HasCheckConstraint("ck_lesson_items_versions", "version > 0 AND activity_version > 0 AND source_version > 0 AND (related_source_version IS NULL OR related_source_version > 0)");
            table.HasCheckConstraint("ck_lesson_items_position", $"position BETWEEN 0 AND {LearningLessonSession.MaxActivities - 1}");
            table.HasCheckConstraint("ck_lesson_items_code", "activity_code ~ '^[a-z][a-z0-9-]*$'");
            table.HasCheckConstraint("ck_lesson_items_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_lesson_items_kind", $"kind IN ({string.Join(", ", Enum.GetNames<LearningActivityKind>().Select(value => $"'{value}'"))})");
            table.HasCheckConstraint("ck_lesson_items_source", CurriculumConstraints.ActivitySource);
            table.HasCheckConstraint("ck_lesson_items_paired_version", "(kind IN ('HandwritingPractice','VocabularyStudy')) = (related_source_version IS NOT NULL)");
            table.HasCheckConstraint("ck_lesson_items_template", """
                (kind = 'HandwritingPractice' AND template_id IS NOT NULL AND template_id > 0 AND template_version IS NOT NULL AND template_version > 0)
                OR (kind <> 'HandwritingPractice' AND template_id IS NULL AND template_version IS NULL)
                """);
            table.HasCheckConstraint("ck_lesson_items_optional_ids", "(writing_system_id IS NULL OR writing_system_id > 0) AND (writing_system_item_id IS NULL OR writing_system_item_id > 0) AND (pronunciation_rule_id IS NULL OR pronunciation_rule_id > 0) AND (vocabulary_entry_id IS NULL OR vocabulary_entry_id > 0) AND (vocabulary_sense_id IS NULL OR vocabulary_sense_id > 0) AND (grammar_point_id IS NULL OR grammar_point_id > 0) AND (learning_topic_id IS NULL OR learning_topic_id > 0) AND (reading_passage_id IS NULL OR reading_passage_id > 0) AND (writing_practice_session_id IS NULL OR writing_practice_session_id > 0) AND (handwriting_attempt_id IS NULL OR handwriting_attempt_id > 0) AND (grammar_practice_session_id IS NULL OR grammar_practice_session_id > 0) AND (topic_practice_session_id IS NULL OR topic_practice_session_id > 0) AND (listening_practice_session_id IS NULL OR listening_practice_session_id > 0) AND (reading_practice_session_id IS NULL OR reading_practice_session_id > 0) AND (handwriting_character_id IS NULL OR handwriting_character_id > 0)");
            table.HasCheckConstraint("ck_lesson_items_evidence", """
                (completed_at IS NULL AND version = 1 AND updated_at = created_at AND num_nonnulls(writing_practice_session_id, handwriting_attempt_id, grammar_practice_session_id, topic_practice_session_id, listening_practice_session_id, reading_practice_session_id) = 0
                    AND handwriting_character_id IS NULL AND evidence_version IS NULL AND evidence_completed_at IS NULL)
                OR (completed_at IS NOT NULL AND completed_at >= created_at AND completed_at = updated_at AND version > 1 AND (
                    (kind IN ('WritingSystemStudy','PronunciationStudy','VocabularyStudy','GrammarStudy','LearningTopicStudy','ReadingStudy')
                        AND num_nonnulls(writing_practice_session_id, handwriting_attempt_id, grammar_practice_session_id, topic_practice_session_id, listening_practice_session_id, reading_practice_session_id) = 0 AND handwriting_character_id IS NULL AND evidence_version IS NULL AND evidence_completed_at IS NULL)
                    OR (num_nonnulls(writing_practice_session_id, handwriting_attempt_id, grammar_practice_session_id, topic_practice_session_id, listening_practice_session_id, reading_practice_session_id) = 1 AND evidence_version IS NOT NULL AND evidence_version > 0
                        AND evidence_completed_at IS NOT NULL AND evidence_completed_at >= created_at AND evidence_completed_at <= completed_at
                        AND (
                            (kind = 'WritingSystemPractice' AND writing_practice_session_id IS NOT NULL AND handwriting_character_id IS NULL)
                            OR (kind = 'HandwritingPractice' AND handwriting_attempt_id IS NOT NULL AND handwriting_character_id IS NOT NULL)
                            OR (kind = 'GrammarPractice' AND grammar_practice_session_id IS NOT NULL AND handwriting_character_id IS NULL)
                            OR (kind = 'LearningTopicPractice' AND topic_practice_session_id IS NOT NULL AND handwriting_character_id IS NULL)
                            OR (kind = 'ListeningPractice' AND listening_practice_session_id IS NOT NULL AND handwriting_character_id IS NULL)
                            OR (kind = 'ReadingPractice' AND reading_practice_session_id IS NOT NULL AND handwriting_character_id IS NULL)
                        ))))
                """);
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.SessionId).HasColumnName("session_id").IsRequired();
        builder.Property(x => x.LearningProfileId).HasColumnName("learning_profile_id").IsRequired();
        builder.Property(x => x.LearningLessonId).HasColumnName("learning_lesson_id").IsRequired();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.LearningLessonActivityId).HasColumnName("learning_lesson_activity_id").IsRequired();
        builder.Property(x => x.ActivityVersion).HasColumnName("activity_version").IsRequired();
        builder.Property(x => x.Position).HasColumnName("position").IsRequired();
        builder.Property(x => x.ActivityCode).HasColumnName("activity_code").HasMaxLength(64).IsRequired();
        builder.Property(x => x.Kind).HasColumnName("kind").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.SourceVersion).HasColumnName("source_version").IsRequired();
        builder.Property(x => x.RelatedSourceVersion).HasColumnName("related_source_version");
        builder.Property(x => x.TemplateId).HasColumnName("template_id");
        builder.Property(x => x.TemplateVersion).HasColumnName("template_version");
        builder.Property(x => x.WritingSystemId).HasColumnName("writing_system_id");
        builder.Property(x => x.WritingSystemItemId).HasColumnName("writing_system_item_id");
        builder.Property(x => x.PronunciationRuleId).HasColumnName("pronunciation_rule_id");
        builder.Property(x => x.VocabularyEntryId).HasColumnName("vocabulary_entry_id");
        builder.Property(x => x.VocabularySenseId).HasColumnName("vocabulary_sense_id");
        builder.Property(x => x.GrammarPointId).HasColumnName("grammar_point_id");
        builder.Property(x => x.LearningTopicId).HasColumnName("learning_topic_id");
        builder.Property(x => x.ReadingPassageId).HasColumnName("reading_passage_id");
        builder.Property(x => x.WritingPracticeSessionId).HasColumnName("writing_practice_session_id");
        builder.Property(x => x.HandwritingAttemptId).HasColumnName("handwriting_attempt_id");
        builder.Property(x => x.HandwritingCharacterId).HasColumnName("handwriting_character_id");
        builder.Property(x => x.GrammarPracticeSessionId).HasColumnName("grammar_practice_session_id");
        builder.Property(x => x.TopicPracticeSessionId).HasColumnName("topic_practice_session_id");
        builder.Property(x => x.ListeningPracticeSessionId).HasColumnName("listening_practice_session_id");
        builder.Property(x => x.ReadingPracticeSessionId).HasColumnName("reading_practice_session_id");
        builder.Property(x => x.EvidenceVersion).HasColumnName("evidence_version");
        builder.Property(x => x.EvidenceCompletedAt).HasColumnName("evidence_completed_at").HasColumnType("timestamp with time zone");
        builder.Property(x => x.CompletedAt).HasColumnName("completed_at").HasColumnType("timestamp with time zone");
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<LearningLessonActivity>().WithMany().HasForeignKey(x => new { x.LearningLessonActivityId, x.LearningLessonId, x.LanguageId, x.Kind })
            .HasPrincipalKey(x => new { x.Id, x.LearningLessonId, x.LanguageId, x.Kind }).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.LearningLessonActivityId, x.LearningLessonId, x.LanguageId, x.Kind }).HasDatabaseName("ix_lesson_items_activity");
        builder.HasOne<HandwritingTemplate>().WithMany().HasForeignKey(x => new { x.TemplateId, x.WritingSystemItemId })
            .HasPrincipalKey(x => new { x.Id, x.WritingSystemItemId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TemplateId, x.WritingSystemItemId }).HasFilter("template_id IS NOT NULL").HasDatabaseName("ix_lesson_items_template");
        builder.HasOne<HandwritingPracticeCharacter>().WithMany().HasForeignKey(x => new { x.HandwritingCharacterId, x.HandwritingAttemptId, x.TemplateId })
            .HasPrincipalKey(x => new { x.Id, x.AttemptId, x.TemplateId }).OnDelete(DeleteBehavior.NoAction).HasConstraintName("fk_lesson_items_handwriting_character");
        builder.HasIndex(x => new { x.HandwritingCharacterId, x.HandwritingAttemptId, x.TemplateId }).IsUnique()
            .HasFilter("handwriting_character_id IS NOT NULL").HasDatabaseName("ux_lesson_items_handwriting_character");
        builder.HasIndex(x => new { x.SessionId, x.Position }).IsUnique().HasDatabaseName("ux_lesson_items_position");
        builder.HasIndex(x => new { x.SessionId, x.LearningProfileId, x.LearningLessonId, x.LanguageId, x.LearningLessonActivityId })
            .IsUnique().HasDatabaseName("ux_lesson_items_source");
        builder.HasOne<WritingSystemPracticeSession>().WithMany().HasForeignKey(x => new { x.WritingPracticeSessionId, x.LearningProfileId, x.WritingSystemId })
            .HasPrincipalKey(x => new { x.Id, x.LearningProfileId, x.WritingSystemId }).OnDelete(DeleteBehavior.NoAction).HasConstraintName("fk_lesson_items_writing_result");
        builder.HasIndex(x => new { x.WritingPracticeSessionId, x.LearningProfileId, x.WritingSystemId }).IsUnique()
            .HasFilter("writing_practice_session_id IS NOT NULL").HasDatabaseName("ux_lesson_items_writing_practice_session_id");
        builder.HasOne<HandwritingPracticeAttempt>().WithMany().HasForeignKey(x => new { x.HandwritingAttemptId, x.LearningProfileId, x.WritingSystemId })
            .HasPrincipalKey(x => new { x.Id, x.LearningProfileId, x.WritingSystemId }).OnDelete(DeleteBehavior.NoAction).HasConstraintName("fk_lesson_items_handwriting_result");
        builder.HasIndex(x => new { x.HandwritingAttemptId, x.LearningProfileId, x.WritingSystemId })
            .HasFilter("handwriting_attempt_id IS NOT NULL").HasDatabaseName("ix_lesson_items_handwriting_attempt_id");
        builder.HasOne<GrammarPracticeSession>().WithMany().HasForeignKey(x => new { x.GrammarPracticeSessionId, x.LearningProfileId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LearningProfileId, x.LanguageId }).OnDelete(DeleteBehavior.NoAction).HasConstraintName("fk_lesson_items_grammar_result");
        builder.HasIndex(x => new { x.GrammarPracticeSessionId, x.LearningProfileId, x.LanguageId }).IsUnique()
            .HasFilter("grammar_practice_session_id IS NOT NULL").HasDatabaseName("ux_lesson_items_grammar_practice_session_id");
        builder.HasOne<LearningTopicPracticeSession>().WithMany().HasForeignKey(x => new { x.TopicPracticeSessionId, x.LearningProfileId, x.LearningTopicId })
            .HasPrincipalKey(x => new { x.Id, x.LearningProfileId, x.LearningTopicId }).OnDelete(DeleteBehavior.NoAction).HasConstraintName("fk_lesson_items_topic_result");
        builder.HasIndex(x => new { x.TopicPracticeSessionId, x.LearningProfileId, x.LearningTopicId }).IsUnique()
            .HasFilter("topic_practice_session_id IS NOT NULL").HasDatabaseName("ux_lesson_items_topic_practice_session_id");
        builder.HasOne<ListeningPracticeSession>().WithMany().HasForeignKey(x => new { x.ListeningPracticeSessionId, x.LearningProfileId, x.LearningTopicId })
            .HasPrincipalKey(x => new { x.Id, x.LearningProfileId, x.LearningTopicId }).OnDelete(DeleteBehavior.NoAction).HasConstraintName("fk_lesson_items_listening_result");
        builder.HasIndex(x => new { x.ListeningPracticeSessionId, x.LearningProfileId, x.LearningTopicId }).IsUnique()
            .HasFilter("listening_practice_session_id IS NOT NULL").HasDatabaseName("ux_lesson_items_listening_practice_session_id");
        builder.HasOne<ReadingPracticeSession>().WithMany().HasForeignKey(x => new { x.ReadingPracticeSessionId, x.LearningProfileId, x.ReadingPassageId })
            .HasPrincipalKey(x => new { x.Id, x.LearningProfileId, x.ReadingPassageId }).OnDelete(DeleteBehavior.NoAction).HasConstraintName("fk_lesson_items_reading_result");
        builder.HasIndex(x => new { x.ReadingPracticeSessionId, x.LearningProfileId, x.ReadingPassageId }).IsUnique()
            .HasFilter("reading_practice_session_id IS NOT NULL").HasDatabaseName("ux_lesson_items_reading_practice_session_id");
    }
}
