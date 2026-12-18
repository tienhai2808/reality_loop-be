using Domain.Common;
using Domain.Languages;
using Domain.Reading;
using Infrastructure.Persistence.Seeding.Reading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class ReadingPassageTranslationConfiguration : IEntityTypeConfiguration<ReadingPassageTranslation>
{
    public void Configure(EntityTypeBuilder<ReadingPassageTranslation> builder)
    {
        builder.ToTable("reading_passage_translations", table =>
        {
            table.HasCheckConstraint("ck_reading_passage_translations_ids", "id > 0 AND reading_passage_id > 0");
            table.HasCheckConstraint("ck_reading_passage_translations_versions", "version > 0 AND passage_version > 0");
            table.HasCheckConstraint("ck_reading_passage_translations_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_reading_passage_translations_locale", "locale ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
            table.HasCheckConstraint("ck_reading_passage_translations_text", "title ~ '[^[:space:]]' AND body ~ '[^[:space:]]' AND (notes IS NULL OR notes ~ '[^[:space:]]')");
        });
        builder.HasKey(row => row.Id);
        builder.Property(row => row.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(row => row.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(row => row.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(row => row.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(row => row.ReadingPassageId).HasColumnName("reading_passage_id").IsRequired();
        builder.Property(row => row.PassageVersion).HasColumnName("passage_version").IsRequired();
        builder.Property(row => row.Locale).HasColumnName("locale").HasMaxLength(LanguageTag.MaxLength).IsRequired();
        builder.Property(row => row.Title).HasColumnName("title").HasMaxLength(ReadingPassage.TitleMaxLength).IsRequired();
        builder.Property(row => row.Body).HasColumnName("body").HasMaxLength(ReadingPassage.BodyMaxLength).IsRequired();
        builder.Property(row => row.Notes).HasColumnName("notes").HasMaxLength(ReadingPassageTranslation.NotesMaxLength);
        builder.HasOne<ReadingPassage>().WithMany().HasForeignKey(row => row.ReadingPassageId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(row => new { row.ReadingPassageId, row.Locale }).IsUnique().HasDatabaseName("ux_reading_passage_translations_passage_locale");
        builder.HasData(ReadingSeedData.PassageTranslations);
    }
}
