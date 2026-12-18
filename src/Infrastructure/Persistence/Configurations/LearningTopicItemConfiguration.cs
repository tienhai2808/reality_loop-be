using Domain.LearningTopics;
using Domain.Vocabulary;
using Infrastructure.Persistence.Seeding.LearningTopics;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

internal sealed class LearningTopicItemConfiguration : IEntityTypeConfiguration<LearningTopicItem>
{
    public void Configure(EntityTypeBuilder<LearningTopicItem> builder)
    {
        builder.ToTable("learning_topic_items", table =>
        {
            table.HasCheckConstraint("ck_learning_topic_items_ids",
                "id > 0 AND learning_topic_id > 0 AND vocabulary_entry_id > 0");
            table.HasCheckConstraint("ck_learning_topic_items_version",
                "version > 0");
            table.HasCheckConstraint("ck_learning_topic_items_timestamps",
                "updated_at >= created_at");
            table.HasCheckConstraint("ck_learning_topic_items_display_text",
                "display_text ~ '[^[:space:]]'");
            table.HasCheckConstraint("ck_learning_topic_items_order",
                "sort_order >= 0");
            table.HasCheckConstraint("ck_learning_topic_items_answers_shape",
                "CASE WHEN cardinality(accepted_answers) = 0 THEN TRUE WHEN array_ndims(accepted_answers) = 1 AND array_lower(accepted_answers, 1) = 1 THEN cardinality(accepted_answers) <= 4 AND array_position(accepted_answers, NULL) IS NULL ELSE FALSE END");
            table.HasCheckConstraint("ck_learning_topic_items_answers_text",
                "(cardinality(accepted_answers) < 1 OR accepted_answers[1] ~ '[^[:space:]]') AND (cardinality(accepted_answers) < 2 OR accepted_answers[2] ~ '[^[:space:]]') AND (cardinality(accepted_answers) < 3 OR accepted_answers[3] ~ '[^[:space:]]') AND (cardinality(accepted_answers) < 4 OR accepted_answers[4] ~ '[^[:space:]]')");
            table.HasCheckConstraint("ck_learning_topic_items_answers_distinct",
                "(cardinality(accepted_answers) < 2 OR lower(accepted_answers[1]) <> lower(accepted_answers[2])) AND (cardinality(accepted_answers) < 3 OR lower(accepted_answers[1]) <> lower(accepted_answers[3])) AND (cardinality(accepted_answers) < 4 OR lower(accepted_answers[1]) <> lower(accepted_answers[4])) AND (cardinality(accepted_answers) < 3 OR lower(accepted_answers[2]) <> lower(accepted_answers[3])) AND (cardinality(accepted_answers) < 4 OR lower(accepted_answers[2]) <> lower(accepted_answers[4])) AND (cardinality(accepted_answers) < 4 OR lower(accepted_answers[3]) <> lower(accepted_answers[4]))");
        });
        builder.HasKey(x => x.Id);
        builder.HasAlternateKey(x => new { x.Id, x.LearningTopicId, x.VocabularyEntryId }).HasName("ak_learning_topic_items_id_topic_vocabulary");
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LearningTopicId).HasColumnName("learning_topic_id").IsRequired();
        builder.Property(x => x.VocabularyEntryId).HasColumnName("vocabulary_entry_id").IsRequired();
        builder.Property(x => x.DisplayText).HasColumnName("display_text").HasMaxLength(LearningTopicItem.DisplayTextMaxLength).IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order").IsRequired();
        builder.Property(x => x.AcceptedAnswers).HasField("_acceptedAnswers").UsePropertyAccessMode(PropertyAccessMode.Field)
            .HasColumnName("accepted_answers").HasColumnType("character varying(200)[]").IsRequired();
        builder.Property(x => x.Version).HasColumnName("version").HasDefaultValue(1L).ValueGeneratedNever().IsConcurrencyToken();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("now()").IsRequired();
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamp with time zone").IsRequired();
        builder.HasOne<LearningTopic>().WithMany().HasForeignKey(x => x.LearningTopicId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<VocabularyEntry>().WithMany().HasForeignKey(x => x.VocabularyEntryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.LearningTopicId, x.SortOrder, x.Id }).HasDatabaseName("ix_learning_topic_items_topic_order_id");
        builder.HasIndex(x => new { x.LearningTopicId, x.VocabularyEntryId }).IsUnique().HasDatabaseName("ux_learning_topic_items_topic_source");
        builder.HasIndex(x => x.VocabularyEntryId).HasDatabaseName("ix_learning_topic_items_source");
        builder.HasIndex(x => new { x.LearningTopicId, x.DisplayText }).IsUnique().HasDatabaseName("ux_learning_topic_items_topic_display");
        builder.HasData(LearningTopicSeedData.ItemRows);
        builder.HasData(TimeAndCalendarSeedData.ItemRows);
        builder.HasData(EverydayTopicSeedData.ItemRows);
    }
}
