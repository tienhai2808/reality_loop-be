using Domain.Curriculum;
using Infrastructure.Persistence.Seeding.Curriculum;
using Domain.Languages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningLessonConfiguration : IEntityTypeConfiguration<LearningLesson>
{
    public void Configure(EntityTypeBuilder<LearningLesson> builder)
    {
        builder.ToTable("learning_lessons", table =>
        {
            table.HasCheckConstraint("ck_learning_lessons_ids", "id > 0 AND language_id > 0 AND learning_unit_id > 0");
            table.HasCheckConstraint("ck_learning_lessons_version", "version > 0");
            table.HasCheckConstraint("ck_learning_lessons_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_learning_lessons_code", "code ~ '^[a-z][a-z0-9-]*$'");
            table.HasCheckConstraint("ck_learning_lessons_text", "native_title ~ '[^[:space:]]' AND native_objective ~ '[^[:space:]]'");
            table.HasCheckConstraint("ck_learning_lessons_order", "sort_order >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.LanguageId }).HasName("ak_learning_lessons_id_language");
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LearningUnitId).HasColumnName("learning_unit_id").IsRequired();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(LearningLesson.CodeMaxLength).IsRequired();
        builder.Property(x => x.NativeTitle).HasColumnName("native_title").HasMaxLength(LearningLesson.NativeTitleMaxLength).IsRequired();
        builder.Property(x => x.NativeObjective).HasColumnName("native_objective").HasMaxLength(LearningLesson.NativeObjectiveMaxLength).IsRequired();
        builder.Property(x => x.IsPublished).HasColumnName("is_published").HasDefaultValue(false).ValueGeneratedNever().IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order").HasDefaultValue(0).ValueGeneratedNever().IsRequired();
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<LearningUnit>().WithMany().HasForeignKey(x => new { x.LearningUnitId, x.LanguageId })
            .HasPrincipalKey(x => new { x.Id, x.LanguageId }).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.LearningUnitId, x.Code }).IsUnique().HasDatabaseName("ux_learning_lessons_parent_code");
        builder.HasIndex(x => new { x.LearningUnitId, x.LanguageId, x.SortOrder, x.Id }).HasDatabaseName("ix_learning_lessons_parent_order_id");
        builder.HasData(CurriculumSeedData.Lessons);
    }
}
