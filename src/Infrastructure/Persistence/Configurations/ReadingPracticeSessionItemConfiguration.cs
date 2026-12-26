using Domain.LearningProfiles;
using Domain.Reading;
using Domain.ReadingPractice;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class ReadingPracticeSessionItemConfiguration : IEntityTypeConfiguration<ReadingPracticeSessionItem>
{
    public void Configure(EntityTypeBuilder<ReadingPracticeSessionItem> builder)
    {
        builder.ToTable("reading_practice_session_items", table =>
        {
            table.HasCheckConstraint("ck_reading_practice_items_ids", "id > 0 AND session_id > 0 AND reading_passage_id > 0 AND reading_question_id > 0");
            table.HasCheckConstraint("ck_reading_practice_items_versions", "version > 0 AND question_version > 0 AND translation_version > 0");
            table.HasCheckConstraint("ck_reading_practice_items_position", $"position BETWEEN 0 AND {ReadingPracticeSession.MaxQuestions - 1}");
            table.HasCheckConstraint("ck_reading_practice_items_code", "question_code ~ '^[a-z][a-z0-9-]*$'");
            table.HasCheckConstraint("ck_reading_practice_items_text", "prompt ~ '[^[:space:]]' AND explanation ~ '[^[:space:]]'");
            table.HasCheckConstraint("ck_reading_practice_items_locale", $"translation_locale ~ '{ReadingContentConstraints.Locale}'");
            table.HasCheckConstraint("ck_reading_practice_items_options_shape", ReadingContentConstraints.OptionsShape);
            table.HasCheckConstraint("ck_reading_practice_items_options_text", ReadingContentConstraints.OptionsText);
            table.HasCheckConstraint("ck_reading_practice_items_options_distinct", ReadingContentConstraints.OptionsDistinct);
            table.HasCheckConstraint("ck_reading_practice_items_correct_index", "correct_option_index >= 0 AND correct_option_index < cardinality(options)");
            table.HasCheckConstraint("ck_reading_practice_items_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_reading_practice_items_answer_state", """
                (selected_option_index IS NULL AND answered_at IS NULL AND version = 1 AND updated_at = created_at)
                OR (selected_option_index IS NOT NULL AND answered_at IS NOT NULL AND version = 2
                    AND selected_option_index >= 0 AND selected_option_index < cardinality(options)
                    AND answered_at >= created_at AND answered_at = updated_at)
                """);
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.SessionId).HasColumnName("session_id").IsRequired();
        builder.Property(x => x.ReadingPassageId).HasColumnName("reading_passage_id").IsRequired();
        builder.Property(x => x.ReadingQuestionId).HasColumnName("reading_question_id").IsRequired();
        builder.Property(x => x.QuestionVersion).HasColumnName("question_version").IsRequired();
        builder.Property(x => x.TranslationVersion).HasColumnName("translation_version").IsRequired();
        builder.Property(x => x.TranslationLocale).HasColumnName("translation_locale").HasMaxLength(LearningProfile.LanguageMaxLength).IsRequired();
        builder.Property(x => x.Position).HasColumnName("position").IsRequired();
        builder.Property(x => x.QuestionCode).HasColumnName("question_code").HasMaxLength(ReadingQuestion.CodeMaxLength).IsRequired();
        builder.Property(x => x.Prompt).HasColumnName("prompt").HasMaxLength(ReadingQuestion.PromptMaxLength).IsRequired();
        builder.Property(x => x.Options).HasField("_options").UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("options").HasColumnType("character varying(250)[]").IsRequired();
        builder.Property(x => x.Explanation).HasColumnName("explanation").HasMaxLength(ReadingQuestionTranslation.ExplanationMaxLength).IsRequired();
        builder.Property(x => x.CorrectOptionIndex).HasColumnName("correct_option_index").IsRequired();
        builder.Property(x => x.SelectedOptionIndex).HasColumnName("selected_option_index");
        builder.Property(x => x.AnsweredAt).HasColumnName("answered_at").HasColumnType("timestamp with time zone");
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Ignore(x => x.IsCorrect);
        builder.HasOne<ReadingQuestion>().WithMany().HasForeignKey(x => new { x.ReadingQuestionId, x.ReadingPassageId })
            .HasPrincipalKey(x => new { x.Id, x.ReadingPassageId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.SessionId, x.Position }).IsUnique().HasDatabaseName("ux_reading_practice_items_session_position");
        // The source uniqueness key also covers the complete session/passage foreign key prefix.
        builder.HasIndex(x => new { x.SessionId, x.ReadingPassageId, x.ReadingQuestionId }).IsUnique()
            .HasDatabaseName("ux_reading_practice_items_session_source");
        builder.HasIndex(x => new { x.ReadingQuestionId, x.ReadingPassageId }).HasDatabaseName("ix_reading_practice_items_source");
    }
}
