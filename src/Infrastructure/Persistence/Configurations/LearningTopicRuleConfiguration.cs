using Domain.LearningTopics;
using Domain.Pronunciation;
using Infrastructure.Persistence.Seeding.LearningTopics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningTopicRuleConfiguration : IEntityTypeConfiguration<LearningTopicRule>
{
    public void Configure(EntityTypeBuilder<LearningTopicRule> builder)
    {
        builder.ToTable("learning_topic_rules", table =>
        {
            table.HasCheckConstraint("ck_learning_topic_rules_ids",
                "id > 0 AND learning_topic_id > 0 AND pronunciation_rule_id > 0");
            table.HasCheckConstraint("ck_learning_topic_rules_version",
                "version > 0");
            table.HasCheckConstraint("ck_learning_topic_rules_timestamps",
                "updated_at >= created_at");
            table.HasCheckConstraint("ck_learning_topic_rules_order",
                "sort_order >= 0");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LearningTopicId).HasColumnName("learning_topic_id").IsRequired();
        builder.Property(x => x.PronunciationRuleId).HasColumnName("pronunciation_rule_id").IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order").IsRequired();
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<LearningTopic>().WithMany().HasForeignKey(x => x.LearningTopicId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<PronunciationRule>().WithMany().HasForeignKey(x => x.PronunciationRuleId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.LearningTopicId, x.SortOrder, x.Id }).HasDatabaseName("ix_learning_topic_rules_topic_order_id");
        builder.HasIndex(x => new { x.LearningTopicId, x.PronunciationRuleId }).IsUnique().HasDatabaseName("ux_learning_topic_rules_topic_source");
        builder.HasIndex(x => x.PronunciationRuleId).HasDatabaseName("ix_learning_topic_rules_source");
        builder.HasData(LearningTopicSeedData.RuleLinkRows);
        builder.HasData(TimeAndCalendarSeedData.RuleLinkRows);
        builder.HasData(EverydayTopicSeedData.RuleLinkRows);
    }
}
