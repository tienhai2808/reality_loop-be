using Domain.Common;
using Domain.Curriculum;
using Infrastructure.Persistence.Seeding.Curriculum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningLessonTranslationConfiguration : IEntityTypeConfiguration<LearningLessonTranslation>
{
    public void Configure(EntityTypeBuilder<LearningLessonTranslation> builder)
    {
        builder.ToTable("learning_lesson_translations", table =>
        {
            table.HasCheckConstraint("ck_learning_lesson_translations_ids", "id > 0 AND learning_lesson_id > 0");
            table.HasCheckConstraint("ck_learning_lesson_translations_versions", "version > 0 AND lesson_version > 0");
            table.HasCheckConstraint("ck_learning_lesson_translations_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_learning_lesson_translations_locale", $"locale ~ '{CurriculumConstraints.Locale}'");
            table.HasCheckConstraint("ck_learning_lesson_translations_text", "title ~ '[^[:space:]]' AND objective ~ '[^[:space:]]'");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LearningLessonId).HasColumnName("learning_lesson_id").IsRequired();
        builder.Property(x => x.LessonVersion).HasColumnName("lesson_version").IsRequired();
        builder.Property(x => x.Locale).HasColumnName("locale").HasMaxLength(LanguageTag.MaxLength).IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(LearningLesson.NativeTitleMaxLength).IsRequired();
        builder.Property(x => x.Objective).HasColumnName("objective").HasMaxLength(LearningLesson.NativeObjectiveMaxLength).IsRequired();
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<LearningLesson>().WithMany().HasForeignKey(x => x.LearningLessonId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.LearningLessonId, x.Locale }).IsUnique().HasDatabaseName("ux_learning_lesson_translations_parent_locale");
        builder.HasData(CurriculumSeedData.LessonTranslations);
    }
}
