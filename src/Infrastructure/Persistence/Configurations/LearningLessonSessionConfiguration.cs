using Domain.Curriculum;
using Domain.Languages;
using Domain.LearningLessons;
using Domain.LearningProfiles;
using Domain.LearningProgress;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningLessonSessionConfiguration : IEntityTypeConfiguration<LearningLessonSession>
{
    public void Configure(EntityTypeBuilder<LearningLessonSession> builder)
    {
        builder.ToTable("learning_lesson_sessions", table =>
        {
            table.HasCheckConstraint("ck_learning_lesson_sessions_ids", "id > 0 AND learning_profile_id > 0 AND learning_lesson_id > 0 AND language_id > 0");
            table.HasCheckConstraint("ck_learning_lesson_sessions_version", "version > 0");
            table.HasCheckConstraint("ck_learning_lesson_sessions_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_lesson_sessions_request", "request_id <> '00000000-0000-0000-0000-000000000000'::uuid");
            table.HasCheckConstraint("ck_lesson_sessions_editions", "lesson_version > 0 AND unit_version > 0 AND course_version > 0 AND content_revision ~ '^[0-9a-f]{64}$'");
            table.HasCheckConstraint("ck_lesson_sessions_size", $"activity_count BETWEEN 1 AND {LearningLessonSession.MaxActivities}");
            table.HasCheckConstraint("ck_lesson_sessions_languages", $"target_language ~ '{CurriculumConstraints.Locale}' AND explanation_language ~ '{CurriculumConstraints.Locale}'");
            table.HasCheckConstraint("ck_lesson_sessions_code", "lesson_code ~ '^[a-z][a-z0-9-]*$'");
            table.HasCheckConstraint("ck_lesson_sessions_text", "native_title ~ '[^[:space:]]' AND native_objective ~ '[^[:space:]]' AND title ~ '[^[:space:]]' AND objective ~ '[^[:space:]]'");
            table.HasCheckConstraint("ck_lesson_sessions_translation", $"""
                (translation_locale IS NULL AND translation_version IS NULL AND title = native_title AND objective = native_objective)
                OR (translation_locale IS NOT NULL AND translation_locale ~ '{CurriculumConstraints.Locale}'
                    AND translation_locale IN (explanation_language, 'en') AND translation_version IS NOT NULL AND translation_version > 0)
                """);
            table.HasCheckConstraint("ck_lesson_sessions_status", $"status IN ({string.Join(", ", Enum.GetNames<LearningLessonSessionStatus>().Select(value => $"'{value}'"))})");
            table.HasCheckConstraint("ck_lesson_sessions_end_state", """
                (status = 'InProgress' AND ended_at IS NULL AND progress_recorded_at IS NULL)
                OR (status = 'Abandoned' AND ended_at IS NOT NULL AND ended_at >= created_at
                    AND ended_at = updated_at AND progress_recorded_at IS NULL)
                OR (status = 'Completed' AND ended_at IS NOT NULL AND ended_at >= created_at AND ended_at <= updated_at
                    AND ((progress_recorded_at IS NULL AND ended_at = updated_at)
                        OR (progress_recorded_at IS NOT NULL AND progress_recorded_at >= ended_at AND progress_recorded_at = updated_at)))
                """);
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.RequestId).HasColumnName("request_id").IsRequired();
        builder.Property(x => x.LearningProfileId).HasColumnName("learning_profile_id").IsRequired();
        builder.Property(x => x.LearningLessonId).HasColumnName("learning_lesson_id").IsRequired();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.TargetLanguage).HasColumnName("target_language").HasMaxLength(35).IsRequired();
        builder.Property(x => x.ExplanationLanguage).HasColumnName("explanation_language").HasMaxLength(35).IsRequired();
        builder.Property(x => x.LessonVersion).HasColumnName("lesson_version").IsRequired();
        builder.Property(x => x.UnitVersion).HasColumnName("unit_version").IsRequired();
        builder.Property(x => x.CourseVersion).HasColumnName("course_version").IsRequired();
        builder.Property(x => x.LessonCode).HasColumnName("lesson_code").HasMaxLength(64).IsRequired();
        builder.Property(x => x.NativeTitle).HasColumnName("native_title").HasMaxLength(200).IsRequired();
        builder.Property(x => x.NativeObjective).HasColumnName("native_objective").HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Objective).HasColumnName("objective").HasMaxLength(1000).IsRequired();
        builder.Property(x => x.TranslationLocale).HasColumnName("translation_locale").HasMaxLength(35);
        builder.Property(x => x.TranslationVersion).HasColumnName("translation_version");
        builder.Property(x => x.ContentRevision).HasColumnName("content_revision").HasMaxLength(64).IsRequired();
        builder.Property(x => x.ActivityCount).HasColumnName("activity_count").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.EndedAt).HasColumnName("ended_at").HasColumnType("timestamp with time zone");
        builder.Property(x => x.ProgressRecordedAt).HasColumnName("progress_recorded_at").HasColumnType("timestamp with time zone");
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Ignore(x => x.CompletedActivityCount);
        builder.Ignore(x => x.NextItemId);
        builder.HasOne<LearningProfile>().WithMany().HasForeignKey(x => new { x.LearningProfileId, x.TargetLanguage })
            .HasPrincipalKey(x => new { x.Id, x.TargetLanguage }).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Language>().WithMany().HasForeignKey(x => new { x.LanguageId, x.TargetLanguage })
            .HasPrincipalKey(x => new { x.Id, x.Code }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<LearningLesson>().WithMany().HasForeignKey(x => new { x.LearningLessonId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.LanguageId, x.TargetLanguage }).HasDatabaseName("ix_learning_lesson_sessions_language");
        builder.HasIndex(x => new { x.LearningLessonId, x.LanguageId }).HasDatabaseName("ix_learning_lesson_sessions_lesson");
        builder.HasAlternateKey(x => new { x.Id, x.LearningProfileId, x.LearningLessonId, x.LanguageId }).HasName("ak_lesson_sessions_scope");
        builder.HasMany(x => x.Items).WithOne().HasForeignKey(x => new { x.SessionId, x.LearningProfileId, x.LearningLessonId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LearningProfileId, x.LearningLessonId, x.LanguageId }).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Items).HasField("_items").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasIndex(x => new { x.LearningProfileId, x.RequestId }).IsUnique().HasDatabaseName("ux_lesson_sessions_profile_request");
        builder.HasIndex(x => new { x.LearningProfileId, x.LearningLessonId }).IsUnique().HasFilter("status = 'InProgress'").HasDatabaseName("ux_lesson_sessions_active");
        builder.HasIndex(x => new { x.LearningProfileId, x.Id }).IsDescending(false, true).HasDatabaseName("ix_lesson_sessions_history");
        builder.HasIndex(x => new { x.LearningProfileId, x.LearningLessonId, x.Id }).IsDescending(false, false, true).HasDatabaseName("ix_lesson_sessions_lesson_history");
    }
}
