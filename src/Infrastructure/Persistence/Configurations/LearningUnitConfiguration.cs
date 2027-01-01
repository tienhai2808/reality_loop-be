using Domain.Curriculum;
using Infrastructure.Persistence.Seeding.Curriculum;
using Domain.Languages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningUnitConfiguration : IEntityTypeConfiguration<LearningUnit>
{
    public void Configure(EntityTypeBuilder<LearningUnit> builder)
    {
        builder.ToTable("learning_units", table =>
        {
            table.HasCheckConstraint("ck_learning_units_ids", "id > 0 AND language_id > 0 AND learning_course_id > 0");
            table.HasCheckConstraint("ck_learning_units_version", "version > 0");
            table.HasCheckConstraint("ck_learning_units_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_learning_units_code", "code ~ '^[a-z][a-z0-9-]*$'");
            table.HasCheckConstraint("ck_learning_units_text", "native_title ~ '[^[:space:]]' AND native_description ~ '[^[:space:]]'");
            table.HasCheckConstraint("ck_learning_units_order", "sort_order >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.LanguageId }).HasName("ak_learning_units_id_language");
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LearningCourseId).HasColumnName("learning_course_id").IsRequired();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(LearningUnit.CodeMaxLength).IsRequired();
        builder.Property(x => x.NativeTitle).HasColumnName("native_title").HasMaxLength(LearningUnit.NativeTitleMaxLength).IsRequired();
        builder.Property(x => x.NativeDescription).HasColumnName("native_description").HasMaxLength(LearningUnit.NativeDescriptionMaxLength).IsRequired();
        builder.Property(x => x.IsPublished).HasColumnName("is_published").HasDefaultValue(false).ValueGeneratedNever().IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order").HasDefaultValue(0).ValueGeneratedNever().IsRequired();
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<LearningCourse>().WithMany().HasForeignKey(x => new { x.LearningCourseId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.LearningCourseId, x.Code }).IsUnique().HasDatabaseName("ux_learning_units_parent_code");
        builder.HasIndex(x => new { x.LearningCourseId, x.LanguageId, x.SortOrder, x.Id }).HasDatabaseName("ix_learning_units_parent_order_id");
        builder.HasData(CurriculumSeedData.Units);
    }
}
