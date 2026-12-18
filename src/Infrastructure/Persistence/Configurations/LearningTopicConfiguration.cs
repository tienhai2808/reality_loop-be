using Domain.LearningTopics;
using Domain.Languages;
using Infrastructure.Persistence.Seeding.LearningTopics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningTopicConfiguration : IEntityTypeConfiguration<LearningTopic>
{
    public void Configure(EntityTypeBuilder<LearningTopic> builder)
    {
        builder.ToTable("learning_topics", table =>
        {
            table.HasCheckConstraint("ck_learning_topics_ids",
                "id > 0 AND language_id > 0");
            table.HasCheckConstraint("ck_learning_topics_version",
                "version > 0");
            table.HasCheckConstraint("ck_learning_topics_timestamps",
                "updated_at >= created_at");
            table.HasCheckConstraint("ck_learning_topics_code",
                "code ~ '^[a-z][a-z0-9-]*$'");
            table.HasCheckConstraint("ck_learning_topics_native_name",
                "native_name ~ '[^[:space:]]'");
            table.HasCheckConstraint("ck_learning_topics_order",
                "sort_order >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.LanguageId }).HasName("ak_learning_topics_id_language_id");
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LanguageId).HasColumnName("language_id").IsRequired();
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(64).IsRequired();
        builder.Property(x => x.NativeName).HasColumnName("native_name").HasMaxLength(LearningTopic.NativeNameMaxLength).IsRequired();
        builder.Property(x => x.IsPublished).HasColumnName("is_published").IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order").IsRequired();
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<Language>().WithMany().HasForeignKey(x => x.LanguageId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.LanguageId, x.Code }).IsUnique().HasDatabaseName("ux_learning_topics_language_code");
        builder.HasIndex(x => new { x.LanguageId, x.SortOrder, x.Id }).HasDatabaseName("ix_learning_topics_language_order_id");
        builder.HasData(LearningTopicSeedData.TopicRows);
        builder.HasData(TimeAndCalendarSeedData.TopicRows);
        builder.HasData(EverydayTopicSeedData.TopicRows);
    }
}
