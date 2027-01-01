using Domain.Common;
using Domain.Curriculum;
using Infrastructure.Persistence.Seeding.Curriculum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningUnitTranslationConfiguration : IEntityTypeConfiguration<LearningUnitTranslation>
{
    public void Configure(EntityTypeBuilder<LearningUnitTranslation> builder)
    {
        builder.ToTable("learning_unit_translations", table =>
        {
            table.HasCheckConstraint("ck_learning_unit_translations_ids", "id > 0 AND learning_unit_id > 0");
            table.HasCheckConstraint("ck_learning_unit_translations_versions", "version > 0 AND unit_version > 0");
            table.HasCheckConstraint("ck_learning_unit_translations_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_learning_unit_translations_locale", $"locale ~ '{CurriculumConstraints.Locale}'");
            table.HasCheckConstraint("ck_learning_unit_translations_text", "title ~ '[^[:space:]]' AND description ~ '[^[:space:]]'");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LearningUnitId).HasColumnName("learning_unit_id").IsRequired();
        builder.Property(x => x.UnitVersion).HasColumnName("unit_version").IsRequired();
        builder.Property(x => x.Locale).HasColumnName("locale").HasMaxLength(LanguageTag.MaxLength).IsRequired();
        builder.Property(x => x.Title).HasColumnName("title").HasMaxLength(LearningUnit.NativeTitleMaxLength).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasMaxLength(LearningUnit.NativeDescriptionMaxLength).IsRequired();
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<LearningUnit>().WithMany().HasForeignKey(x => x.LearningUnitId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.LearningUnitId, x.Locale }).IsUnique().HasDatabaseName("ux_learning_unit_translations_parent_locale");
        builder.HasData(CurriculumSeedData.UnitTranslations);
    }
}
