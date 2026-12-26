using Domain.Languages;
using Domain.LearningProfiles;
using Domain.LearningProgress;
using Domain.ReadingPractice;
using Domain.Reading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class ReadingPassageProgressConfiguration : IEntityTypeConfiguration<ReadingPassageProgress>
{
    public void Configure(EntityTypeBuilder<ReadingPassageProgress> builder)
    {
        builder.ToTable("reading_passage_progress", table =>
        {
            table.HasCheckConstraint("ck_reading_passage_progress_ids", "id > 0 AND learning_profile_id > 0 AND reading_passage_id > 0 AND language_id > 0");
            table.HasCheckConstraint("ck_reading_passage_progress_version", "version > 0");
            table.HasCheckConstraint("ck_reading_passage_progress_language", $"target_language ~ '{ReadingContentConstraints.Locale}'");
            table.HasCheckConstraint("ck_reading_passage_progress_counts", $"""
                completed_session_count >= 0 AND answered_question_count >= 0
                AND correct_answer_count >= 0 AND correct_answer_count <= answered_question_count
                AND answered_question_count::numeric BETWEEN completed_session_count::numeric * {ReadingPracticeSession.MinQuestions}
                    AND completed_session_count::numeric * {ReadingPracticeSession.MaxQuestions}
                """);
            table.HasCheckConstraint("ck_reading_passage_progress_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_reading_passage_progress_last_practice", """
                (completed_session_count = 0 AND last_practiced_at IS NULL)
                OR (completed_session_count > 0 AND last_practiced_at IS NOT NULL AND last_practiced_at <= updated_at)
                """);
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LearningProfileId).HasColumnName("learning_profile_id").IsRequired();
        builder.Property(x => x.ReadingPassageId).HasColumnName("reading_passage_id").IsRequired();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.TargetLanguage).HasColumnName("target_language").HasMaxLength(LearningProfile.LanguageMaxLength).IsRequired();
        builder.Property(x => x.CompletedSessionCount).HasColumnName("completed_session_count").IsRequired();
        builder.Property(x => x.AnsweredQuestionCount).HasColumnName("answered_question_count").IsRequired();
        builder.Property(x => x.CorrectAnswerCount).HasColumnName("correct_answer_count").IsRequired();
        builder.Property(x => x.LastPracticedAt).HasColumnName("last_practiced_at").HasColumnType("timestamp with time zone");
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Ignore(x => x.IncorrectAnswerCount);
        builder.HasOne<LearningProfile>().WithMany().HasForeignKey(x => new { x.LearningProfileId, x.TargetLanguage })
            .HasPrincipalKey(x => new { x.Id, x.TargetLanguage }).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Language>().WithMany().HasForeignKey(x => new { x.LanguageId, x.TargetLanguage })
            .HasPrincipalKey(x => new { x.Id, x.Code }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ReadingPassage>().WithMany().HasForeignKey(x => new { x.ReadingPassageId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Restrict);
        // The profile-language FK fixes target_language for a profile; this is one row per profile/passage.
        builder.HasIndex(x => new { x.LearningProfileId, x.TargetLanguage, x.ReadingPassageId }).IsUnique().HasDatabaseName("ux_reading_passage_progress_profile_language_passage");
        builder.HasIndex(x => new { x.LanguageId, x.TargetLanguage }).HasDatabaseName("ix_reading_passage_progress_language");
        builder.HasIndex(x => new { x.ReadingPassageId, x.LanguageId }).HasDatabaseName("ix_reading_passage_progress_passage");
    }
}
