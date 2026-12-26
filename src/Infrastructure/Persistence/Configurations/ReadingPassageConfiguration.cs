using Domain.Common;
using Domain.Languages;
using Domain.Reading;
using Infrastructure.Persistence.Seeding.Reading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class ReadingPassageConfiguration : IEntityTypeConfiguration<ReadingPassage>
{
    public void Configure(EntityTypeBuilder<ReadingPassage> builder)
    {
        builder.ToTable("reading_passages", table =>
        {
            table.HasCheckConstraint("ck_reading_passages_ids", "id > 0 AND language_id > 0");
            table.HasCheckConstraint("ck_reading_passages_versions", "version > 0");
            table.HasCheckConstraint("ck_reading_passages_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_reading_passages_code", "code ~ '^[a-z][a-z0-9-]*$'");
            table.HasCheckConstraint("ck_reading_passages_text", "title ~ '[^[:space:]]' AND body ~ '[^[:space:]]'");
            table.HasCheckConstraint("ck_reading_passages_order", "sort_order >= 0");
        });
        builder.HasKey(row => row.Id);
        builder.HasAlternateKey(row => new { row.Id, row.LanguageId }).HasName("ak_reading_passages_id_language");
        builder.Property(row => row.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(row => row.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(row => row.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(row => row.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(row => row.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(row => row.Code).HasColumnName("code").HasMaxLength(ReadingPassage.CodeMaxLength).IsRequired();
        builder.Property(row => row.Title).HasColumnName("title").HasMaxLength(ReadingPassage.TitleMaxLength).IsRequired();
        builder.Property(row => row.Body).HasColumnName("body").HasMaxLength(ReadingPassage.BodyMaxLength).IsRequired();
        builder.Property(row => row.IsPublished).HasColumnName("is_published").HasDefaultValue(false).ValueGeneratedNever().IsRequired();
        builder.Property(row => row.SortOrder).HasColumnName("sort_order").HasDefaultValue(0).ValueGeneratedNever().IsRequired();
        builder.HasOne<Language>().WithMany().HasForeignKey(row => row.LanguageId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(row => new { row.LanguageId, row.Code }).IsUnique().HasDatabaseName("ux_reading_passages_language_code");
        builder.HasIndex(row => new { row.LanguageId, row.SortOrder, row.Id }).HasDatabaseName("ix_reading_passages_language_order_id");
        builder.HasData(ReadingSeedData.Passages);
    }
}
