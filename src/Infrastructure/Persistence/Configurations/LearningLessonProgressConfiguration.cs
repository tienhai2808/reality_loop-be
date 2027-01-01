using Domain.Curriculum;
using Domain.Languages;
using Domain.LearningLessons;
using Domain.LearningProfiles;
using Domain.LearningProgress;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningLessonProgressConfiguration : IEntityTypeConfiguration<LearningLessonProgress>
{
    public void Configure(EntityTypeBuilder<LearningLessonProgress> builder)
    {
        builder.ToTable("learning_lesson_progress", table =>
        {
            table.HasCheckConstraint("ck_learning_lesson_progress_ids", "id > 0 AND learning_profile_id > 0 AND learning_lesson_id > 0 AND language_id > 0");
            table.HasCheckConstraint("ck_learning_lesson_progress_version", "version > 0");
            table.HasCheckConstraint("ck_learning_lesson_progress_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_lesson_progress_language", $"target_language ~ '{CurriculumConstraints.Locale}'");
            table.HasCheckConstraint("ck_lesson_progress_completion", """
                (completed_session_count = 0 AND first_completed_at IS NULL AND last_completed_at IS NULL
                    AND last_completed_lesson_version IS NULL AND last_completed_content_revision IS NULL)
                OR (completed_session_count > 0 AND first_completed_at IS NOT NULL AND last_completed_at IS NOT NULL
                    AND first_completed_at <= last_completed_at AND last_completed_at <= updated_at
                    AND last_completed_lesson_version IS NOT NULL AND last_completed_lesson_version > 0
                    AND last_completed_content_revision IS NOT NULL AND last_completed_content_revision ~ '^[0-9a-f]{64}$')
                """);
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LearningProfileId).HasColumnName("learning_profile_id").IsRequired();
        builder.Property(x => x.LearningLessonId).HasColumnName("learning_lesson_id").IsRequired();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.TargetLanguage).HasColumnName("target_language").HasMaxLength(35).IsRequired();
        builder.Property(x => x.CompletedSessionCount).HasColumnName("completed_session_count").IsRequired();
        builder.Property(x => x.FirstCompletedAt).HasColumnName("first_completed_at").HasColumnType("timestamp with time zone");
        builder.Property(x => x.LastCompletedAt).HasColumnName("last_completed_at").HasColumnType("timestamp with time zone");
        builder.Property(x => x.LastCompletedLessonVersion).HasColumnName("last_completed_lesson_version");
        builder.Property(x => x.LastCompletedContentRevision).HasColumnName("last_completed_content_revision").HasMaxLength(64);
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<LearningProfile>().WithMany().HasForeignKey(x => new { x.LearningProfileId, x.TargetLanguage })
            .HasPrincipalKey(x => new { x.Id, x.TargetLanguage }).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Language>().WithMany().HasForeignKey(x => new { x.LanguageId, x.TargetLanguage })
            .HasPrincipalKey(x => new { x.Id, x.Code }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<LearningLesson>().WithMany().HasForeignKey(x => new { x.LearningLessonId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.LanguageId, x.TargetLanguage }).HasDatabaseName("ix_learning_lesson_progress_language");
        builder.HasIndex(x => new { x.LearningLessonId, x.LanguageId }).HasDatabaseName("ix_learning_lesson_progress_lesson");
        builder.HasIndex(x => new { x.LearningProfileId, x.TargetLanguage, x.LearningLessonId }).IsUnique().HasDatabaseName("ux_lesson_progress_profile_lesson");
    }
}
