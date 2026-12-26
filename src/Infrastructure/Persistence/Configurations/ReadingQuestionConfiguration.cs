using Domain.Common;
using Domain.Languages;
using Domain.Reading;
using Infrastructure.Persistence.Seeding.Reading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class ReadingQuestionConfiguration : IEntityTypeConfiguration<ReadingQuestion>
{
    public void Configure(EntityTypeBuilder<ReadingQuestion> builder)
    {
        builder.ToTable("reading_questions", table =>
        {
            table.HasCheckConstraint("ck_reading_questions_ids", "id > 0 AND reading_passage_id > 0");
            table.HasCheckConstraint("ck_reading_questions_versions", "version > 0 AND passage_version > 0");
            table.HasCheckConstraint("ck_reading_questions_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_reading_questions_code", "code ~ '^[a-z][a-z0-9-]*$'");
            table.HasCheckConstraint("ck_reading_questions_prompt", "prompt ~ '[^[:space:]]'");
            table.HasCheckConstraint("ck_reading_questions_order", "sort_order >= 0");
            table.HasCheckConstraint("ck_reading_questions_options_shape", ReadingContentConstraints.OptionsShape);
            table.HasCheckConstraint("ck_reading_questions_options_text", ReadingContentConstraints.OptionsText);
            table.HasCheckConstraint("ck_reading_questions_options_distinct", ReadingContentConstraints.OptionsDistinct);
            table.HasCheckConstraint("ck_reading_questions_answer", "correct_option_index >= 0 AND correct_option_index < cardinality(options)");
        });
        builder.HasKey(row => row.Id);
        builder.HasAlternateKey(row => new { row.Id, row.ReadingPassageId }).HasName("ak_reading_questions_id_passage");
        builder.Property(row => row.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(row => row.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(row => row.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(row => row.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(row => row.ReadingPassageId).HasColumnName("reading_passage_id").IsRequired();
        builder.Property(row => row.PassageVersion).HasColumnName("passage_version").IsRequired();
        builder.Property(row => row.Code).HasColumnName("code").HasMaxLength(ReadingQuestion.CodeMaxLength).IsRequired();
        builder.Property(row => row.Prompt).HasColumnName("prompt").HasMaxLength(ReadingQuestion.PromptMaxLength).IsRequired();
        builder.Property(row => row.Options).HasField("_options").UsePropertyAccessMode(PropertyAccessMode.Field).HasColumnName("options").HasColumnType("character varying(250)[]").IsRequired();
        builder.Property(row => row.CorrectOptionIndex).HasColumnName("correct_option_index").IsRequired();
        builder.Property(row => row.IsPublished).HasColumnName("is_published").HasDefaultValue(false).ValueGeneratedNever().IsRequired();
        builder.Property(row => row.SortOrder).HasColumnName("sort_order").HasDefaultValue(0).ValueGeneratedNever().IsRequired();
        builder.HasOne<ReadingPassage>().WithMany().HasForeignKey(row => row.ReadingPassageId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(row => new { row.ReadingPassageId, row.Code }).IsUnique().HasDatabaseName("ux_reading_questions_passage_code");
        builder.HasIndex(row => new { row.ReadingPassageId, row.SortOrder, row.Id }).HasDatabaseName("ix_reading_questions_passage_order_id");
        builder.HasData(ReadingSeedData.Questions);
    }
}
