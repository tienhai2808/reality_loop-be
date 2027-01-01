using Domain.Common;
using Domain.Curriculum;
using Infrastructure.Persistence.Seeding.Curriculum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningCourseTranslationConfiguration : IEntityTypeConfiguration<LearningCourseTranslation>
{
    public void Configure(EntityTypeBuilder<LearningCourseTranslation> builder)
    {
        builder.ToTable("learning_course_translations", table =>
        {
            table.HasCheckConstraint("ck_learning_course_translations_ids", "id > 0 AND learning_course_id > 0");
            table.HasCheckConstraint("ck_learning_course_translations_versions", "version > 0 AND course_version > 0");
            table.HasCheckConstraint("ck_learning_course_translations_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_learning_course_translations_locale", $"locale ~ '{CurriculumConstraints.Locale}'");
            table.HasCheckConstraint("ck_learning_course_translations_text", "title ~ '[^[:space:]]' AND description ~ '[^[:space:]]'");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LearningCourseId).HasColumnName("learning_course_id").IsRequired();
        builder.Property(x => x.CourseVersion).HasColumnName("course_version").IsRequired();
        builder.Property(x => x.Locale).HasColumnName("locale").HasMaxLength(LanguageTag.MaxLength).IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(LearningCourse.NativeTitleMaxLength).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasMaxLength(LearningCourse.NativeDescriptionMaxLength).IsRequired();
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<LearningCourse>().WithMany().HasForeignKey(x => x.LearningCourseId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.LearningCourseId, x.Locale }).IsUnique().HasDatabaseName("ux_learning_course_translations_parent_locale");
        builder.HasData(CurriculumSeedData.CourseTranslations);
    }
}
