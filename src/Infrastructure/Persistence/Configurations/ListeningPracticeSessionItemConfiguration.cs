using Domain.LearningTopics;
using Domain.ListeningPractice;
using Domain.Vocabulary;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class ListeningPracticeSessionItemConfiguration : IEntityTypeConfiguration<ListeningPracticeSessionItem>
{
    public void Configure(EntityTypeBuilder<ListeningPracticeSessionItem> builder)
    {
        builder.ToTable("listening_practice_session_items", table =>
        {
            table.HasCheckConstraint("ck_listening_practice_items_ids", "id > 0 AND session_id > 0 AND learning_topic_id > 0 AND language_id > 0 AND learning_topic_item_id > 0 AND vocabulary_entry_id > 0");
            table.HasCheckConstraint("ck_listening_practice_items_versions", "version > 0 AND topic_item_version > 0 AND vocabulary_version > 0");
            table.HasCheckConstraint("ck_listening_practice_items_position", $"position BETWEEN 0 AND {ListeningPracticeSession.MaxQuestions - 1}");
            table.HasCheckConstraint("ck_listening_practice_items_text", "display_text ~ '[^[:space:]]' AND term ~ '[^[:space:]]' AND (reading IS NULL OR reading ~ '[^[:space:]]')");
            table.HasCheckConstraint("ck_listening_practice_items_options_shape", ListeningPracticeConstraints.ArrayShape("options", ListeningPracticeQuestion.MinOptions, ListeningPracticeQuestion.MaxOptions));
            table.HasCheckConstraint("ck_listening_practice_items_options_text", ListeningPracticeConstraints.ArrayText("options", ListeningPracticeQuestion.MaxOptions));
            table.HasCheckConstraint("ck_listening_practice_items_options_distinct", ListeningPracticeConstraints.ArrayDistinct("options", ListeningPracticeQuestion.MaxOptions));
            table.HasCheckConstraint("ck_listening_practice_items_correct_index", "correct_option_index >= 0 AND correct_option_index < cardinality(options)");
            table.HasCheckConstraint("ck_listening_practice_items_correct_text", "lower(options[correct_option_index + 1]) = lower(display_text)");
            table.HasCheckConstraint("ck_listening_practice_items_audio_url", ListeningPracticeConstraints.AudioUrl);
            table.HasCheckConstraint("ck_listening_practice_items_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_listening_practice_items_answer_state", """
                (selected_option_index IS NULL AND answered_at IS NULL AND version = 1 AND updated_at = created_at)
                OR (selected_option_index IS NOT NULL AND answered_at IS NOT NULL AND version = 2
                    AND selected_option_index >= 0 AND selected_option_index < cardinality(options)
                    AND answered_at >= created_at AND answered_at = updated_at)
                """);
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.SessionId).HasColumnName("session_id").IsRequired();
        builder.Property(x => x.LearningTopicId).HasColumnName("learning_topic_id").IsRequired();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.LearningTopicItemId).HasColumnName("learning_topic_item_id").IsRequired();
        builder.Property(x => x.VocabularyEntryId).HasColumnName("vocabulary_entry_id").IsRequired();
        builder.Property(x => x.TopicItemVersion).HasColumnName("topic_item_version").IsRequired();
        builder.Property(x => x.VocabularyVersion).HasColumnName("vocabulary_version").IsRequired();
        builder.Property(x => x.Position).HasColumnName("position").IsRequired();
        builder.Property(x => x.DisplayText).HasColumnName("display_text").HasMaxLength(LearningTopicItem.DisplayTextMaxLength).IsRequired();
        builder.Property(x => x.Term).HasColumnName("term").HasMaxLength(VocabularyEntry.TermMaxLength).IsRequired();
        builder.Property(x => x.Reading).HasColumnName("reading").HasMaxLength(VocabularyEntry.ReadingMaxLength);
        builder.Property(x => x.AudioUrl).HasColumnName("audio_url").HasMaxLength(VocabularyEntry.AudioUrlMaxLength).IsRequired();
        builder.Property(x => x.Options).HasField("_options").UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("options").HasColumnType("character varying(200)[]").IsRequired();
        builder.Property(x => x.CorrectOptionIndex).HasColumnName("correct_option_index").IsRequired();
        builder.Property(x => x.SelectedOptionIndex).HasColumnName("selected_option_index");
        builder.Property(x => x.AnsweredAt).HasColumnName("answered_at").HasColumnType("timestamp with time zone");
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Ignore(x => x.IsCorrect);
        builder.HasOne<LearningTopicItem>().WithMany().HasForeignKey(x => new { x.LearningTopicItemId, x.LearningTopicId, x.VocabularyEntryId })
            .HasPrincipalKey(x => new { x.Id, x.LearningTopicId, x.VocabularyEntryId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<VocabularyEntry>().WithMany().HasForeignKey(x => new { x.VocabularyEntryId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.SessionId, x.Position }).IsUnique().HasDatabaseName("ux_listening_practice_items_session_position");
        // Topic/language are fixed by the session FK; this also covers that FK's full prefix.
        builder.HasIndex(x => new { x.SessionId, x.LearningTopicId, x.LanguageId, x.LearningTopicItemId }).IsUnique()
            .HasDatabaseName("ux_listening_practice_items_session_source");
        builder.HasIndex(x => new { x.LearningTopicItemId, x.LearningTopicId, x.VocabularyEntryId }).HasDatabaseName("ix_listening_practice_items_source");
        builder.HasIndex(x => new { x.VocabularyEntryId, x.LanguageId }).HasDatabaseName("ix_listening_practice_items_vocabulary");
    }
}
