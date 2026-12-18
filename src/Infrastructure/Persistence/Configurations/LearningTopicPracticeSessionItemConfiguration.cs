using Domain.LearningTopics;
using Domain.LearningTopicPractice;
using Domain.Vocabulary;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningTopicPracticeSessionItemConfiguration : IEntityTypeConfiguration<LearningTopicPracticeSessionItem>
{
    public void Configure(EntityTypeBuilder<LearningTopicPracticeSessionItem> builder)
    {
        builder.ToTable("learning_topic_practice_session_items", table =>
        {
            table.HasCheckConstraint("ck_topic_practice_items_ids", "id > 0 AND session_id > 0 AND learning_topic_id > 0 AND language_id > 0 AND learning_topic_item_id > 0 AND vocabulary_entry_id > 0");
            table.HasCheckConstraint("ck_topic_practice_items_versions", "version > 0 AND topic_item_version > 0 AND vocabulary_version > 0");
            table.HasCheckConstraint("ck_topic_practice_items_position", $"position BETWEEN 0 AND {LearningTopicPracticeSession.MaxQuestions - 1}");
            table.HasCheckConstraint("ck_topic_practice_items_text", "display_text ~ '[^[:space:]]' AND term ~ '[^[:space:]]' AND expected_answer ~ '[^[:space:]]'");
            table.HasCheckConstraint("ck_topic_practice_items_options_shape", LearningTopicPracticeConstraints.ArrayShape("options", LearningTopicPracticeQuestion.MinOptions, LearningTopicPracticeQuestion.MaxOptions));
            table.HasCheckConstraint("ck_topic_practice_items_options_text", LearningTopicPracticeConstraints.ArrayText("options", LearningTopicPracticeQuestion.MaxOptions));
            table.HasCheckConstraint("ck_topic_practice_items_options_distinct", LearningTopicPracticeConstraints.ArrayDistinct("options", LearningTopicPracticeQuestion.MaxOptions));
            table.HasCheckConstraint("ck_topic_practice_items_answers_shape", LearningTopicPracticeConstraints.ArrayShape("accepted_answers", 0, LearningTopicItem.MaxAlternativeAnswers));
            table.HasCheckConstraint("ck_topic_practice_items_answers_text", LearningTopicPracticeConstraints.ArrayText("accepted_answers", LearningTopicItem.MaxAlternativeAnswers));
            table.HasCheckConstraint("ck_topic_practice_items_answers_distinct", LearningTopicPracticeConstraints.ArrayDistinct("accepted_answers", LearningTopicItem.MaxAlternativeAnswers));
            table.HasCheckConstraint("ck_topic_practice_items_correct_index", "correct_option_index >= 0 AND correct_option_index < cardinality(options)");
            table.HasCheckConstraint("ck_topic_practice_items_correct_reading", LearningTopicPracticeConstraints.CorrectReading);
            table.HasCheckConstraint("ck_topic_practice_items_one_correct", LearningTopicPracticeConstraints.OneCorrectOption);
            table.HasCheckConstraint("ck_topic_practice_items_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_topic_practice_items_answer_state", """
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
        builder.Property(x => x.ExpectedAnswer).HasColumnName("expected_answer").HasMaxLength(LearningTopicItem.AnswerMaxLength).IsRequired();
        builder.Property(x => x.AcceptedAnswers).HasField("_acceptedAnswers").UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("accepted_answers").HasColumnType("character varying(200)[]").IsRequired();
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
        builder.HasIndex(x => new { x.SessionId, x.Position }).IsUnique().HasDatabaseName("ux_topic_practice_items_session_position");
        // Topic/language are fixed by the session FK; this also covers that FK's full prefix.
        builder.HasIndex(x => new { x.SessionId, x.LearningTopicId, x.LanguageId, x.LearningTopicItemId }).IsUnique()
            .HasDatabaseName("ux_topic_practice_items_session_source");
        builder.HasIndex(x => new { x.LearningTopicItemId, x.LearningTopicId, x.VocabularyEntryId }).HasDatabaseName("ix_topic_practice_items_source");
        builder.HasIndex(x => new { x.VocabularyEntryId, x.LanguageId }).HasDatabaseName("ix_topic_practice_items_vocabulary");
    }
}
