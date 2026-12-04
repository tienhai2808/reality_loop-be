using Domain.LearningTopics;
using Infrastructure.Persistence.Seeding.LearningTopics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningTopicTranslationConfiguration : IEntityTypeConfiguration<LearningTopicTranslation>
{
    public void Configure(EntityTypeBuilder<LearningTopicTranslation> builder)
    {
        builder.ToTable("learning_topic_translations", table =>
        {
            table.HasCheckConstraint("ck_learning_topic_translations_ids",
                "id > 0 AND learning_topic_id > 0");
            table.HasCheckConstraint("ck_learning_topic_translations_version",
                "version > 0");
            table.HasCheckConstraint("ck_learning_topic_translations_timestamps",
                "updated_at >= created_at");
            table.HasCheckConstraint("ck_learning_topic_translations_locale",
                "locale ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
            table.HasCheckConstraint("ck_learning_topic_translations_name",
                "name ~ '[^[:space:]]'");
            table.HasCheckConstraint("ck_learning_topic_translations_introduction",
                "introduction ~ '[^[:space:]]'");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LearningTopicId).HasColumnName("learning_topic_id").IsRequired();
        builder.Property(x => x.Locale).HasColumnName("locale").HasMaxLength(35).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(LearningTopicTranslation.NameMaxLength).IsRequired();
        builder.Property(x => x.Introduction).HasColumnName("introduction").HasMaxLength(LearningTopicTranslation.IntroductionMaxLength).IsRequired();
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<LearningTopic>().WithMany().HasForeignKey(x => x.LearningTopicId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.LearningTopicId, x.Locale }).IsUnique().HasDatabaseName("ux_learning_topic_translations_topic_locale");
        builder.HasData(LearningTopicSeedData.TranslationRows);
        builder.HasData(TimeAndCalendarSeedData.TranslationRows);
        builder.HasData(EverydayTopicSeedData.TranslationRows);
    }
}
