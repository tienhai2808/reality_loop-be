using Domain.Curriculum;
using Infrastructure.Persistence.Seeding.Curriculum;
using Domain.Languages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningCourseConfiguration : IEntityTypeConfiguration<LearningCourse>
{
    public void Configure(EntityTypeBuilder<LearningCourse> builder)
    {
        builder.ToTable("learning_courses", table =>
        {
            table.HasCheckConstraint("ck_learning_courses_ids", "id > 0 AND language_id > 0");
            table.HasCheckConstraint("ck_learning_courses_version", "version > 0");
            table.HasCheckConstraint("ck_learning_courses_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_learning_courses_code", "code ~ '^[a-z][a-z0-9-]*$'");
            table.HasCheckConstraint("ck_learning_courses_text", "native_title ~ '[^[:space:]]' AND native_description ~ '[^[:space:]]'");
            table.HasCheckConstraint("ck_learning_courses_order", "sort_order >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.LanguageId }).HasName("ak_learning_courses_id_language");
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(LearningCourse.CodeMaxLength).IsRequired();
        builder.Property(x => x.NativeTitle).HasColumnName("native_title").HasMaxLength(LearningCourse.NativeTitleMaxLength).IsRequired();
        builder.Property(x => x.NativeDescription).HasColumnName("native_description").HasMaxLength(LearningCourse.NativeDescriptionMaxLength).IsRequired();
        builder.Property(x => x.IsPublished).HasColumnName("is_published").HasDefaultValue(false).ValueGeneratedNever().IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order").HasDefaultValue(0).ValueGeneratedNever().IsRequired();
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<Language>().WithMany().HasForeignKey(x => x.LanguageId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.LanguageId, x.Code }).IsUnique().HasDatabaseName("ux_learning_courses_language_code");
        builder.HasIndex(x => new { x.LanguageId, x.SortOrder, x.Id }).HasDatabaseName("ix_learning_courses_language_order_id");
        builder.HasData(CurriculumSeedData.Courses);
    }
}
