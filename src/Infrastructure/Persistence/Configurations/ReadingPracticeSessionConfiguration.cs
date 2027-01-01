using Domain.Languages;
using Domain.LearningProfiles;
using Domain.ReadingPractice;
using Domain.Reading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class ReadingPracticeSessionConfiguration : IEntityTypeConfiguration<ReadingPracticeSession>
{
    public void Configure(EntityTypeBuilder<ReadingPracticeSession> builder)
    {
        builder.ToTable("reading_practice_sessions", table =>
        {
            table.HasCheckConstraint("ck_reading_practice_sessions_ids", "id > 0 AND learning_profile_id > 0 AND reading_passage_id > 0 AND language_id > 0");
            table.HasCheckConstraint("ck_reading_practice_sessions_request", "request_id <> '00000000-0000-0000-0000-000000000000'::uuid");
            table.HasCheckConstraint("ck_reading_practice_sessions_versions", "version > 0 AND passage_version > 0");
            table.HasCheckConstraint("ck_reading_practice_sessions_question_count", $"question_count BETWEEN {ReadingPracticeSession.MinQuestions} AND {ReadingPracticeSession.MaxQuestions}");
            table.HasCheckConstraint("ck_reading_practice_sessions_languages", $"target_language ~ '{ReadingContentConstraints.Locale}' AND explanation_language ~ '{ReadingContentConstraints.Locale}'");
            table.HasCheckConstraint("ck_reading_practice_sessions_status", $"status IN ({string.Join(", ", Enum.GetNames<ReadingPracticeSessionStatus>().Select(value => $"'{value}'"))})");
            table.HasCheckConstraint("ck_reading_practice_sessions_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_reading_practice_sessions_code", "passage_code ~ '^[a-z][a-z0-9-]*$'");
            table.HasCheckConstraint("ck_reading_practice_sessions_text", "native_title ~ '[^[:space:]]' AND title ~ '[^[:space:]]' AND body ~ '[^[:space:]]' AND (notes IS NULL OR notes ~ '[^[:space:]]')");
            table.HasCheckConstraint("ck_reading_practice_sessions_translation", $"""
                (translation_locale IS NULL AND translation_version IS NULL AND translated_body IS NULL AND notes IS NULL AND title = native_title)
                OR (translation_locale IS NOT NULL AND translation_locale ~ '{ReadingContentConstraints.Locale}'
                    AND (translation_locale = explanation_language OR translation_locale = 'en')
                    AND translation_version IS NOT NULL AND translation_version > 0
                    AND translated_body IS NOT NULL AND translated_body ~ '[^[:space:]]')
                """);
            table.HasCheckConstraint("ck_reading_practice_sessions_end_state", """
                (status = 'InProgress' AND ended_at IS NULL AND progress_recorded_at IS NULL)
                OR (status = 'Abandoned' AND ended_at IS NOT NULL AND ended_at >= created_at
                    AND ended_at = updated_at AND progress_recorded_at IS NULL)
                OR (status = 'Completed' AND ended_at IS NOT NULL AND ended_at >= created_at
                    AND ended_at <= updated_at AND (
                        (progress_recorded_at IS NULL AND ended_at = updated_at)
                        OR (progress_recorded_at IS NOT NULL AND progress_recorded_at >= ended_at AND progress_recorded_at = updated_at)))
                """);
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.RequestId).HasColumnName("request_id").IsRequired();
        builder.Property(x => x.LearningProfileId).HasColumnName("learning_profile_id").IsRequired();
        builder.Property(x => x.ReadingPassageId).HasColumnName("reading_passage_id").IsRequired();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.TargetLanguage).HasColumnName("target_language").HasMaxLength(LearningProfile.LanguageMaxLength).IsRequired();
        builder.Property(x => x.ExplanationLanguage).HasColumnName("explanation_language").HasMaxLength(LearningProfile.LanguageMaxLength).IsRequired();
        builder.Property(x => x.PassageVersion).HasColumnName("passage_version").IsRequired();
        builder.Property(x => x.PassageCode).HasColumnName("passage_code").HasMaxLength(ReadingPassage.CodeMaxLength).IsRequired();
        builder.Property(x => x.NativeTitle).HasColumnName("native_title").HasMaxLength(ReadingPassage.TitleMaxLength).IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(ReadingPassage.TitleMaxLength).IsRequired();
        builder.Property(x => x.Body).HasColumnName("body").HasMaxLength(ReadingPassage.BodyMaxLength).IsRequired();
        builder.Property(x => x.TranslatedBody).HasColumnName("translated_body").HasMaxLength(ReadingPassage.BodyMaxLength);
        builder.Property(x => x.Notes).HasColumnName("notes").HasMaxLength(ReadingPassageTranslation.NotesMaxLength);
        builder.Property(x => x.TranslationLocale).HasColumnName("translation_locale").HasMaxLength(LearningProfile.LanguageMaxLength);
        builder.Property(x => x.TranslationVersion).HasColumnName("translation_version");
        builder.Property(x => x.QuestionCount).HasColumnName("question_count").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(32)
            .HasDefaultValue(ReadingPracticeSessionStatus.InProgress).ValueGeneratedNever().IsRequired();
        builder.Property(x => x.EndedAt).HasColumnName("ended_at").HasColumnType("timestamp with time zone");
        builder.Property(x => x.ProgressRecordedAt).HasColumnName("progress_recorded_at").HasColumnType("timestamp with time zone");
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Ignore(x => x.AnsweredCount);
        builder.Ignore(x => x.CorrectCount);

        builder.HasOne<LearningProfile>().WithMany().HasForeignKey(x => new { x.LearningProfileId, x.TargetLanguage })
            .HasPrincipalKey(x => new { x.Id, x.TargetLanguage }).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Language>().WithMany().HasForeignKey(x => new { x.LanguageId, x.TargetLanguage })
            .HasPrincipalKey(x => new { x.Id, x.Code }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ReadingPassage>().WithMany().HasForeignKey(x => new { x.ReadingPassageId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasAlternateKey(x => new { x.Id, x.ReadingPassageId }).HasName("ak_reading_practice_sessions_id_passage");
        builder.HasMany(x => x.Items).WithOne().HasForeignKey(x => new { x.SessionId, x.ReadingPassageId })
            .HasPrincipalKey(x => new { x.Id, x.ReadingPassageId }).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Items).HasField("_items").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasIndex(x => new { x.LearningProfileId, x.RequestId }).IsUnique().HasDatabaseName("ux_reading_practice_sessions_profile_request");
        builder.HasIndex(x => new { x.LearningProfileId, x.TargetLanguage, x.Id }).IsDescending(false, false, true)
            .HasDatabaseName("ix_reading_practice_sessions_profile_history");
        builder.HasIndex(x => new { x.LearningProfileId, x.TargetLanguage, x.ReadingPassageId, x.Id }).IsDescending(false, false, false, true)
            .HasDatabaseName("ix_reading_practice_sessions_profile_passage_history");
        builder.HasIndex(x => new { x.LanguageId, x.TargetLanguage }).HasDatabaseName("ix_reading_practice_sessions_language");
        builder.HasIndex(x => new { x.ReadingPassageId, x.LanguageId }).HasDatabaseName("ix_reading_practice_sessions_passage");
        builder.HasAlternateKey(x => new { x.Id, x.LearningProfileId, x.ReadingPassageId }).HasName("ak_reading_session_lesson_scope");
    }
}
