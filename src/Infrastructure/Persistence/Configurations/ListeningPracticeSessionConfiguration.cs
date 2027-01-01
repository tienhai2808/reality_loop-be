using Domain.Languages;
using Domain.LearningProfiles;
using Domain.ListeningPractice;
using Domain.LearningTopics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class ListeningPracticeSessionConfiguration : IEntityTypeConfiguration<ListeningPracticeSession>
{
    public void Configure(EntityTypeBuilder<ListeningPracticeSession> builder)
    {
        builder.ToTable("listening_practice_sessions", table =>
        {
            table.HasCheckConstraint("ck_listening_practice_sessions_ids", "id > 0 AND learning_profile_id > 0 AND learning_topic_id > 0 AND language_id > 0");
            table.HasCheckConstraint("ck_listening_practice_sessions_request", "request_id <> '00000000-0000-0000-0000-000000000000'::uuid");
            table.HasCheckConstraint("ck_listening_practice_sessions_versions", "version > 0 AND topic_version > 0");
            table.HasCheckConstraint("ck_listening_practice_sessions_question_count", $"question_count BETWEEN {ListeningPracticeSession.MinQuestions} AND {ListeningPracticeSession.MaxQuestions}");
            table.HasCheckConstraint("ck_listening_practice_sessions_languages", $"target_language ~ '{ListeningPracticeConstraints.Locale}' AND explanation_language ~ '{ListeningPracticeConstraints.Locale}'");
            table.HasCheckConstraint("ck_listening_practice_sessions_status", $"status IN ({string.Join(", ", Enum.GetNames<ListeningPracticeSessionStatus>().Select(value => $"'{value}'"))})");
            table.HasCheckConstraint("ck_listening_practice_sessions_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_listening_practice_sessions_end_state", """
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
        builder.Property(x => x.LearningTopicId).HasColumnName("learning_topic_id").IsRequired();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.TargetLanguage).HasColumnName("target_language").HasMaxLength(LearningProfile.LanguageMaxLength).IsRequired();
        builder.Property(x => x.ExplanationLanguage).HasColumnName("explanation_language").HasMaxLength(LearningProfile.LanguageMaxLength).IsRequired();
        builder.Property(x => x.TopicVersion).HasColumnName("topic_version").IsRequired();
        builder.Property(x => x.QuestionCount).HasColumnName("question_count").IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(32)
            .HasDefaultValue(ListeningPracticeSessionStatus.InProgress).ValueGeneratedNever().IsRequired();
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
        builder.HasOne<LearningTopic>().WithMany().HasForeignKey(x => new { x.LearningTopicId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Restrict);
        builder.HasAlternateKey(x => new { x.Id, x.LearningTopicId, x.LanguageId }).HasName("ak_listening_practice_sessions_id_topic_language");
        builder.HasMany(x => x.Items).WithOne().HasForeignKey(x => new { x.SessionId, x.LearningTopicId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LearningTopicId, x.LanguageId }).OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(x => x.Items).HasField("_items").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.HasIndex(x => new { x.LearningProfileId, x.RequestId }).IsUnique().HasDatabaseName("ux_listening_practice_sessions_profile_request");
        builder.HasIndex(x => new { x.LearningProfileId, x.TargetLanguage, x.Id }).IsDescending(false, false, true)
            .HasDatabaseName("ix_listening_practice_sessions_profile_history");
        builder.HasIndex(x => new { x.LearningProfileId, x.TargetLanguage, x.LearningTopicId, x.Id }).IsDescending(false, false, false, true)
            .HasDatabaseName("ix_listening_practice_sessions_profile_topic_history");
        builder.HasIndex(x => new { x.LanguageId, x.TargetLanguage }).HasDatabaseName("ix_listening_practice_sessions_language");
        builder.HasIndex(x => new { x.LearningTopicId, x.LanguageId }).HasDatabaseName("ix_listening_practice_sessions_topic");
        builder.HasAlternateKey(x => new { x.Id, x.LearningProfileId, x.LearningTopicId }).HasName("ak_listening_session_lesson_scope");
    }
}
