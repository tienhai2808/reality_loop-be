using Domain.Curriculum;
using Infrastructure.Persistence.Seeding.Curriculum;
using Domain.Grammar;
using Domain.LearningTopics;
using Domain.Pronunciation;
using Domain.Reading;
using Domain.Vocabulary;
using Domain.WritingSystems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningLessonActivityConfiguration : IEntityTypeConfiguration<LearningLessonActivity>
{
    public void Configure(EntityTypeBuilder<LearningLessonActivity> builder)
    {
        builder.ToTable("learning_lesson_activities", table =>
        {
            table.HasCheckConstraint("ck_learning_lesson_activities_ids", """
                id > 0 AND learning_lesson_id > 0 AND language_id > 0
                AND (writing_system_id IS NULL OR writing_system_id > 0)
                AND (writing_system_item_id IS NULL OR writing_system_item_id > 0)
                AND (pronunciation_rule_id IS NULL OR pronunciation_rule_id > 0)
                AND (vocabulary_entry_id IS NULL OR vocabulary_entry_id > 0)
                AND (vocabulary_sense_id IS NULL OR vocabulary_sense_id > 0)
                AND (grammar_point_id IS NULL OR grammar_point_id > 0)
                AND (learning_topic_id IS NULL OR learning_topic_id > 0)
                AND (reading_passage_id IS NULL OR reading_passage_id > 0)
                """);
            table.HasCheckConstraint("ck_learning_lesson_activities_version", "version > 0");
            table.HasCheckConstraint("ck_learning_lesson_activities_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_learning_lesson_activities_code", "code ~ '^[a-z][a-z0-9-]*$'");
            table.HasCheckConstraint("ck_learning_lesson_activities_order", "sort_order >= 0");
            table.HasCheckConstraint("ck_learning_lesson_activities_kind", $"kind IN ({string.Join(", ", Enum.GetNames<LearningActivityKind>().Select(value => $"'{value}'"))})");
            table.HasCheckConstraint("ck_learning_lesson_activities_source", CurriculumConstraints.ActivitySource);
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LearningLessonId).HasColumnName("learning_lesson_id").IsRequired();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(LearningLessonActivity.CodeMaxLength).IsRequired();
        builder.Property(x => x.Kind).HasColumnName("kind").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.WritingSystemId).HasColumnName("writing_system_id");
        builder.Property(x => x.WritingSystemItemId).HasColumnName("writing_system_item_id");
        builder.Property(x => x.PronunciationRuleId).HasColumnName("pronunciation_rule_id");
        builder.Property(x => x.VocabularyEntryId).HasColumnName("vocabulary_entry_id");
        builder.Property(x => x.VocabularySenseId).HasColumnName("vocabulary_sense_id");
        builder.Property(x => x.GrammarPointId).HasColumnName("grammar_point_id");
        builder.Property(x => x.LearningTopicId).HasColumnName("learning_topic_id");
        builder.Property(x => x.ReadingPassageId).HasColumnName("reading_passage_id");
        builder.Property(x => x.IsPublished).HasColumnName("is_published").HasDefaultValue(false).ValueGeneratedNever().IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order").HasDefaultValue(0).ValueGeneratedNever().IsRequired();
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<LearningLesson>().WithMany().HasForeignKey(x => new { x.LearningLessonId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<WritingSystem>().WithMany().HasForeignKey(x => new { x.WritingSystemId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<WritingSystemItem>().WithMany().HasForeignKey(x => new { x.WritingSystemItemId, x.WritingSystemId })
            .HasPrincipalKey(x => new { x.Id, x.WritingSystemId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<PronunciationRule>().WithMany().HasForeignKey(x => new { x.PronunciationRuleId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<VocabularyEntry>().WithMany().HasForeignKey(x => new { x.VocabularyEntryId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<VocabularySense>().WithMany().HasForeignKey(x => new { x.VocabularySenseId, x.VocabularyEntryId })
            .HasPrincipalKey(x => new { x.Id, x.VocabularyEntryId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<GrammarPoint>().WithMany().HasForeignKey(x => new { x.GrammarPointId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<LearningTopic>().WithMany().HasForeignKey(x => new { x.LearningTopicId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ReadingPassage>().WithMany().HasForeignKey(x => new { x.ReadingPassageId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.LearningLessonId, x.Code }).IsUnique().HasDatabaseName("ux_learning_lesson_activities_parent_code");
        builder.HasIndex(x => new { x.LearningLessonId, x.LanguageId, x.SortOrder, x.Id }).HasDatabaseName("ix_learning_lesson_activities_parent_order_id");
        builder.HasIndex(x => new { x.WritingSystemId, x.LanguageId }).HasFilter("writing_system_id IS NOT NULL").HasDatabaseName("ix_learning_lesson_activities_writing_system");
        builder.HasIndex(x => new { x.WritingSystemItemId, x.WritingSystemId }).HasFilter("writing_system_item_id IS NOT NULL").HasDatabaseName("ix_learning_lesson_activities_character");
        builder.HasIndex(x => new { x.PronunciationRuleId, x.LanguageId }).HasFilter("pronunciation_rule_id IS NOT NULL").HasDatabaseName("ix_learning_lesson_activities_pronunciation");
        builder.HasIndex(x => new { x.VocabularyEntryId, x.LanguageId }).HasFilter("vocabulary_entry_id IS NOT NULL").HasDatabaseName("ix_learning_lesson_activities_vocabulary");
        builder.HasIndex(x => new { x.VocabularySenseId, x.VocabularyEntryId }).HasFilter("vocabulary_sense_id IS NOT NULL").HasDatabaseName("ix_learning_lesson_activities_meaning");
        builder.HasIndex(x => new { x.GrammarPointId, x.LanguageId }).HasFilter("grammar_point_id IS NOT NULL").HasDatabaseName("ix_learning_lesson_activities_grammar");
        builder.HasIndex(x => new { x.LearningTopicId, x.LanguageId }).HasFilter("learning_topic_id IS NOT NULL").HasDatabaseName("ix_learning_lesson_activities_topic");
        builder.HasIndex(x => new { x.ReadingPassageId, x.LanguageId }).HasFilter("reading_passage_id IS NOT NULL").HasDatabaseName("ix_learning_lesson_activities_reading");
        builder.HasData(CurriculumSeedData.Activities);
        builder.HasAlternateKey(x => new { x.Id, x.LearningLessonId, x.LanguageId, x.Kind }).HasName("ak_lesson_activities_session_scope");
    }
}
