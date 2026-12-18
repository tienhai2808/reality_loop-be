using Domain.Common;
using Domain.Languages;
using Domain.Reading;
using Infrastructure.Persistence.Seeding.Reading;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class ReadingQuestionTranslationConfiguration : IEntityTypeConfiguration<ReadingQuestionTranslation>
{
    public void Configure(EntityTypeBuilder<ReadingQuestionTranslation> builder)
    {
        builder.ToTable("reading_question_translations", table =>
        {
            table.HasCheckConstraint("ck_reading_question_translations_ids", "id > 0 AND reading_question_id > 0");
            table.HasCheckConstraint("ck_reading_question_translations_versions", "version > 0 AND question_version > 0");
            table.HasCheckConstraint("ck_reading_question_translations_timestamps", "updated_at >= created_at");
            table.HasCheckConstraint("ck_reading_question_translations_locale", "locale ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
            table.HasCheckConstraint("ck_reading_question_translations_text", "prompt ~ '[^[:space:]]' AND explanation ~ '[^[:space:]]'");
            table.HasCheckConstraint("ck_reading_question_translations_options_shape", ReadingContentConstraints.OptionsShape);
            table.HasCheckConstraint("ck_reading_question_translations_options_text", ReadingContentConstraints.OptionsText);
            table.HasCheckConstraint("ck_reading_question_translations_options_distinct", ReadingContentConstraints.OptionsDistinct);
        });
        builder.HasKey(row => row.Id);
        builder.Property(row => row.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(row => row.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(row => row.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(row => row.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.Property(row => row.ReadingQuestionId).HasColumnName("reading_question_id").IsRequired();
        builder.Property(row => row.QuestionVersion).HasColumnName("question_version").IsRequired();
        builder.Property(row => row.Locale).HasColumnName("locale").HasMaxLength(LanguageTag.MaxLength).IsRequired();
        builder.Property(row => row.Prompt).HasColumnName("prompt").HasMaxLength(ReadingQuestion.PromptMaxLength).IsRequired();
        builder.Property(row => row.Options).HasField("_options").UsePropertyAccessMode(PropertyAccessMode.Field).HasColumnName("options").HasColumnType("character varying(250)[]").IsRequired();
        builder.Property(row => row.Explanation).HasColumnName("explanation").HasMaxLength(ReadingQuestionTranslation.ExplanationMaxLength).IsRequired();
        builder.HasOne<ReadingQuestion>().WithMany().HasForeignKey(row => row.ReadingQuestionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(row => new { row.ReadingQuestionId, row.Locale }).IsUnique().HasDatabaseName("ux_reading_question_translations_question_locale");
        builder.HasData(ReadingSeedData.QuestionTranslations);
    }
}
