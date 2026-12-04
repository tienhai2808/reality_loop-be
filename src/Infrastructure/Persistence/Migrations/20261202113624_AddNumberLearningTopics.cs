using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNumberLearningTopics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "learning_topics",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    language_id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    native_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    is_published = table.Column<bool>(type: "boolean", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_topics", x => x.id);
                    table.CheckConstraint("ck_learning_topics_code", "code ~ '^[a-z][a-z0-9-]*$'");
                    table.CheckConstraint("ck_learning_topics_ids", "id > 0 AND language_id > 0");
                    table.CheckConstraint("ck_learning_topics_native_name", "native_name ~ '[^[:space:]]'");
                    table.CheckConstraint("ck_learning_topics_order", "sort_order >= 0");
                    table.CheckConstraint("ck_learning_topics_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_learning_topics_version", "version > 0");
                    table.ForeignKey(
                        name: "FK_learning_topics_languages_language_id",
                        column: x => x.language_id,
                        principalTable: "languages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "learning_topic_items",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    learning_topic_id = table.Column<long>(type: "bigint", nullable: false),
                    vocabulary_entry_id = table.Column<long>(type: "bigint", nullable: false),
                    display_text = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    accepted_answers = table.Column<string[]>(type: "character varying(200)[]", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_topic_items", x => x.id);
                    table.CheckConstraint("ck_learning_topic_items_answers_distinct", "(cardinality(accepted_answers) < 2 OR lower(accepted_answers[1]) <> lower(accepted_answers[2])) AND (cardinality(accepted_answers) < 3 OR lower(accepted_answers[1]) <> lower(accepted_answers[3])) AND (cardinality(accepted_answers) < 4 OR lower(accepted_answers[1]) <> lower(accepted_answers[4])) AND (cardinality(accepted_answers) < 3 OR lower(accepted_answers[2]) <> lower(accepted_answers[3])) AND (cardinality(accepted_answers) < 4 OR lower(accepted_answers[2]) <> lower(accepted_answers[4])) AND (cardinality(accepted_answers) < 4 OR lower(accepted_answers[3]) <> lower(accepted_answers[4]))");
                    table.CheckConstraint("ck_learning_topic_items_answers_shape", "CASE WHEN cardinality(accepted_answers) = 0 THEN TRUE WHEN array_ndims(accepted_answers) = 1 AND array_lower(accepted_answers, 1) = 1 THEN cardinality(accepted_answers) <= 4 AND array_position(accepted_answers, NULL) IS NULL ELSE FALSE END");
                    table.CheckConstraint("ck_learning_topic_items_answers_text", "(cardinality(accepted_answers) < 1 OR accepted_answers[1] ~ '[^[:space:]]') AND (cardinality(accepted_answers) < 2 OR accepted_answers[2] ~ '[^[:space:]]') AND (cardinality(accepted_answers) < 3 OR accepted_answers[3] ~ '[^[:space:]]') AND (cardinality(accepted_answers) < 4 OR accepted_answers[4] ~ '[^[:space:]]')");
                    table.CheckConstraint("ck_learning_topic_items_display_text", "display_text ~ '[^[:space:]]'");
                    table.CheckConstraint("ck_learning_topic_items_ids", "id > 0 AND learning_topic_id > 0 AND vocabulary_entry_id > 0");
                    table.CheckConstraint("ck_learning_topic_items_order", "sort_order >= 0");
                    table.CheckConstraint("ck_learning_topic_items_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_learning_topic_items_version", "version > 0");
                    table.ForeignKey(
                        name: "FK_learning_topic_items_learning_topics_learning_topic_id",
                        column: x => x.learning_topic_id,
                        principalTable: "learning_topics",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_learning_topic_items_vocabulary_entries_vocabulary_entry_id",
                        column: x => x.vocabulary_entry_id,
                        principalTable: "vocabulary_entries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "learning_topic_rules",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    learning_topic_id = table.Column<long>(type: "bigint", nullable: false),
                    pronunciation_rule_id = table.Column<long>(type: "bigint", nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_topic_rules", x => x.id);
                    table.CheckConstraint("ck_learning_topic_rules_ids", "id > 0 AND learning_topic_id > 0 AND pronunciation_rule_id > 0");
                    table.CheckConstraint("ck_learning_topic_rules_order", "sort_order >= 0");
                    table.CheckConstraint("ck_learning_topic_rules_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_learning_topic_rules_version", "version > 0");
                    table.ForeignKey(
                        name: "FK_learning_topic_rules_learning_topics_learning_topic_id",
                        column: x => x.learning_topic_id,
                        principalTable: "learning_topics",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_learning_topic_rules_pronunciation_rules_pronunciation_rule~",
                        column: x => x.pronunciation_rule_id,
                        principalTable: "pronunciation_rules",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "learning_topic_translations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    learning_topic_id = table.Column<long>(type: "bigint", nullable: false),
                    locale = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    introduction = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_topic_translations", x => x.id);
                    table.CheckConstraint("ck_learning_topic_translations_ids", "id > 0 AND learning_topic_id > 0");
                    table.CheckConstraint("ck_learning_topic_translations_introduction", "introduction ~ '[^[:space:]]'");
                    table.CheckConstraint("ck_learning_topic_translations_locale", "locale ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
                    table.CheckConstraint("ck_learning_topic_translations_name", "name ~ '[^[:space:]]'");
                    table.CheckConstraint("ck_learning_topic_translations_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_learning_topic_translations_version", "version > 0");
                    table.ForeignKey(
                        name: "FK_learning_topic_translations_learning_topics_learning_topic_~",
                        column: x => x.learning_topic_id,
                        principalTable: "learning_topics",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "learning_topics",
                columns: new[] { "id", "code", "created_at", "is_published", "language_id", "native_name", "sort_order", "updated_at", "version" },
                values: new object[,]
                {
                    { 1563703640093356032L, "numbers", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "数字の読み方", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097550336L, "numbers", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Zahlen lesen", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L }
                });

            migrationBuilder.InsertData(
                table: "pronunciation_rules",
                columns: new[] { "id", "code", "created_at", "is_published", "language_id", "native_name", "sort_order", "updated_at", "version" },
                values: new object[,]
                {
                    { 1563703640093358032L, "numbers-basics", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "0から10", 12, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093358033L, "numbers-teens", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "11から19", 13, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093358034L, "numbers-tens", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "20から99", 14, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093358035L, "numbers-hundreds", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "百の読み方", 15, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093358036L, "numbers-thousands", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "千の読み方", 16, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093358037L, "numbers-large", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "万と億", 17, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097552336L, "numbers-basics", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Null bis zwölf", 12, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097552337L, "numbers-teens", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Dreizehn bis neunzehn", 13, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097552338L, "numbers-tens", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Zwanzig bis neunundneunzig", 14, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097552339L, "numbers-hundreds", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Hunderterzahlen", 15, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097552340L, "numbers-thousands", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Tausenderzahlen", 16, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097552341L, "numbers-large", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Millionen", 17, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L }
                });

            migrationBuilder.InsertData(
                table: "vocabulary_entries",
                columns: new[] { "id", "audio_url", "code", "created_at", "is_published", "language_id", "reading", "sort_order", "term", "updated_at", "version" },
                values: new object[,]
                {
                    { 1563703640093357043L, null, "number-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅういち", 211, "十一", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357044L, null, "number-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうに", 212, "十二", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357045L, null, "number-13", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうさん", 213, "十三", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357046L, null, "number-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうよん", 214, "十四", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357047L, null, "number-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうご", 215, "十五", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357048L, null, "number-16", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうろく", 216, "十六", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357049L, null, "number-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうなな", 217, "十七", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357050L, null, "number-18", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうはち", 218, "十八", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357051L, null, "number-19", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうきゅう", 219, "十九", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357052L, null, "number-20", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅう", 220, "二十", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357053L, null, "number-21", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅういち", 221, "二十一", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357054L, null, "number-22", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうに", 222, "二十二", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357055L, null, "number-23", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうさん", 223, "二十三", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357056L, null, "number-24", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうよん", 224, "二十四", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357057L, null, "number-25", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうご", 225, "二十五", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357058L, null, "number-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじゅう", 226, "三十", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357059L, null, "number-40", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんじゅう", 227, "四十", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357060L, null, "number-50", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごじゅう", 228, "五十", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357061L, null, "number-60", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ろくじゅう", 229, "六十", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357062L, null, "number-70", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ななじゅう", 230, "七十", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357063L, null, "number-80", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "はちじゅう", 231, "八十", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357064L, null, "number-90", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "きゅうじゅう", 232, "九十", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357065L, null, "number-99", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "きゅうじゅうきゅう", 233, "九十九", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357067L, null, "number-101", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ひゃくいち", 235, "百一", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357068L, null, "number-110", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ひゃくじゅう", 236, "百十", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357069L, null, "number-200", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にひゃく", 237, "二百", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357070L, null, "number-300", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんびゃく", 238, "三百", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357071L, null, "number-400", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんひゃく", 239, "四百", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357072L, null, "number-500", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごひゃく", 240, "五百", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357073L, null, "number-600", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ろっぴゃく", 241, "六百", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357074L, null, "number-700", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ななひゃく", 242, "七百", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357075L, null, "number-800", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "はっぴゃく", 243, "八百", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357076L, null, "number-900", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "きゅうひゃく", 244, "九百", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357078L, null, "number-2000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にせん", 246, "二千", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357079L, null, "number-3000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんぜん", 247, "三千", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357080L, null, "number-4000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんせん", 248, "四千", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357081L, null, "number-5000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごせん", 249, "五千", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357082L, null, "number-6000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ろくせん", 250, "六千", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357083L, null, "number-7000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ななせん", 251, "七千", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357084L, null, "number-8000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "はっせん", 252, "八千", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357085L, null, "number-9000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "きゅうせん", 253, "九千", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357086L, null, "number-10000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "いちまん", 254, "一万", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357087L, null, "number-100000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうまん", 255, "十万", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357088L, null, "number-1000000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ひゃくまん", 256, "百万", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093357089L, null, "number-100000000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "いちおく", 257, "一億", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551349L, null, "number-13", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 213, "dreizehn", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551350L, null, "number-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 214, "vierzehn", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551351L, null, "number-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 215, "fünfzehn", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551352L, null, "number-16", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 216, "sechzehn", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551353L, null, "number-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 217, "siebzehn", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551354L, null, "number-18", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 218, "achtzehn", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551355L, null, "number-19", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 219, "neunzehn", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551357L, null, "number-21", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 221, "einundzwanzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551358L, null, "number-22", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 222, "zweiundzwanzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551359L, null, "number-23", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 223, "dreiundzwanzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551360L, null, "number-24", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 224, "vierundzwanzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551361L, null, "number-25", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 225, "fünfundzwanzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551362L, null, "number-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 226, "dreißig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551363L, null, "number-40", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 227, "vierzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551364L, null, "number-50", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 228, "fünfzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551365L, null, "number-60", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 229, "sechzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551366L, null, "number-70", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 230, "siebzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551367L, null, "number-80", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 231, "achtzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551368L, null, "number-90", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 232, "neunzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551369L, null, "number-99", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 233, "neunundneunzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551371L, null, "number-101", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 235, "einhunderteins", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551372L, null, "number-110", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 236, "einhundertzehn", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551373L, null, "number-200", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 237, "zweihundert", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551374L, null, "number-300", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 238, "dreihundert", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551375L, null, "number-400", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 239, "vierhundert", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551376L, null, "number-500", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 240, "fünfhundert", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551377L, null, "number-600", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 241, "sechshundert", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551378L, null, "number-700", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 242, "siebenhundert", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551379L, null, "number-800", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 243, "achthundert", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551380L, null, "number-900", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 244, "neunhundert", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551381L, null, "number-1000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 245, "eintausend", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551382L, null, "number-2000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 246, "zweitausend", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551383L, null, "number-3000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 247, "dreitausend", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551384L, null, "number-4000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 248, "viertausend", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551385L, null, "number-5000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 249, "fünftausend", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551386L, null, "number-6000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 250, "sechstausend", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551387L, null, "number-7000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 251, "siebentausend", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551388L, null, "number-8000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 252, "achttausend", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551389L, null, "number-9000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 253, "neuntausend", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551390L, null, "number-10000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 254, "zehntausend", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551391L, null, "number-100000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 255, "einhunderttausend", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551392L, null, "number-1000000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 256, "eine Million", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097551393L, null, "number-100000000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 257, "einhundert Millionen", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L }
                });

            migrationBuilder.InsertData(
                table: "learning_topic_items",
                columns: new[] { "id", "accepted_answers", "created_at", "display_text", "learning_topic_id", "sort_order", "updated_at", "version", "vocabulary_entry_id" },
                values: new object[,]
                {
                    { 1563703640093356132L, new[] { "ぜろ", "れい" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "0", 1563703640093356032L, 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385540L },
                    { 1563703640093356133L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "1", 1563703640093356032L, 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385527L },
                    { 1563703640093356134L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "2", 1563703640093356032L, 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385528L },
                    { 1563703640093356135L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "3", 1563703640093356032L, 3, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385529L },
                    { 1563703640093356136L, new[] { "し" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "4", 1563703640093356032L, 4, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385530L },
                    { 1563703640093356137L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "5", 1563703640093356032L, 5, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385531L },
                    { 1563703640093356138L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "6", 1563703640093356032L, 6, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385532L },
                    { 1563703640093356139L, new[] { "しち" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "7", 1563703640093356032L, 7, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385533L },
                    { 1563703640093356140L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "8", 1563703640093356032L, 8, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385534L },
                    { 1563703640093356141L, new[] { "く" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "9", 1563703640093356032L, 9, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385535L },
                    { 1563703640093356142L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "10", 1563703640093356032L, 10, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385536L },
                    { 1563703640093356143L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "11", 1563703640093356032L, 11, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357043L },
                    { 1563703640093356144L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "12", 1563703640093356032L, 12, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357044L },
                    { 1563703640093356145L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "13", 1563703640093356032L, 13, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357045L },
                    { 1563703640093356146L, new[] { "じゅうし" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "14", 1563703640093356032L, 14, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357046L },
                    { 1563703640093356147L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "15", 1563703640093356032L, 15, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357047L },
                    { 1563703640093356148L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "16", 1563703640093356032L, 16, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357048L },
                    { 1563703640093356149L, new[] { "じゅうしち" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "17", 1563703640093356032L, 17, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357049L },
                    { 1563703640093356150L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "18", 1563703640093356032L, 18, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357050L },
                    { 1563703640093356151L, new[] { "じゅうく" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "19", 1563703640093356032L, 19, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357051L },
                    { 1563703640093356152L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "20", 1563703640093356032L, 20, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357052L },
                    { 1563703640093356153L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "21", 1563703640093356032L, 21, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357053L },
                    { 1563703640093356154L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "22", 1563703640093356032L, 22, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357054L },
                    { 1563703640093356155L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "23", 1563703640093356032L, 23, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357055L },
                    { 1563703640093356156L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "24", 1563703640093356032L, 24, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357056L },
                    { 1563703640093356157L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "25", 1563703640093356032L, 25, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357057L },
                    { 1563703640093356158L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "30", 1563703640093356032L, 26, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357058L },
                    { 1563703640093356159L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "40", 1563703640093356032L, 27, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357059L },
                    { 1563703640093356160L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "50", 1563703640093356032L, 28, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357060L },
                    { 1563703640093356161L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "60", 1563703640093356032L, 29, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357061L },
                    { 1563703640093356162L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "70", 1563703640093356032L, 30, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357062L },
                    { 1563703640093356163L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "80", 1563703640093356032L, 31, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357063L },
                    { 1563703640093356164L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "90", 1563703640093356032L, 32, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357064L },
                    { 1563703640093356165L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "99", 1563703640093356032L, 33, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357065L },
                    { 1563703640093356166L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "100", 1563703640093356032L, 34, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385537L },
                    { 1563703640093356167L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "101", 1563703640093356032L, 35, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357067L },
                    { 1563703640093356168L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "110", 1563703640093356032L, 36, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357068L },
                    { 1563703640093356169L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "200", 1563703640093356032L, 37, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357069L },
                    { 1563703640093356170L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "300", 1563703640093356032L, 38, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357070L },
                    { 1563703640093356171L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "400", 1563703640093356032L, 39, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357071L },
                    { 1563703640093356172L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "500", 1563703640093356032L, 40, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357072L },
                    { 1563703640093356173L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "600", 1563703640093356032L, 41, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357073L },
                    { 1563703640093356174L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "700", 1563703640093356032L, 42, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357074L },
                    { 1563703640093356175L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "800", 1563703640093356032L, 43, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357075L },
                    { 1563703640093356176L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "900", 1563703640093356032L, 44, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357076L },
                    { 1563703640093356177L, new[] { "いっせん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "1000", 1563703640093356032L, 45, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385538L },
                    { 1563703640093356178L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "2000", 1563703640093356032L, 46, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357078L },
                    { 1563703640093356179L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "3000", 1563703640093356032L, 47, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357079L },
                    { 1563703640093356180L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "4000", 1563703640093356032L, 48, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357080L },
                    { 1563703640093356181L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "5000", 1563703640093356032L, 49, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357081L },
                    { 1563703640093356182L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "6000", 1563703640093356032L, 50, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357082L },
                    { 1563703640093356183L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "7000", 1563703640093356032L, 51, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357083L },
                    { 1563703640093356184L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "8000", 1563703640093356032L, 52, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357084L },
                    { 1563703640093356185L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "9000", 1563703640093356032L, 53, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357085L },
                    { 1563703640093356186L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "10000", 1563703640093356032L, 54, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357086L },
                    { 1563703640093356187L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "100000", 1563703640093356032L, 55, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357087L },
                    { 1563703640093356188L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "1000000", 1563703640093356032L, 56, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357088L },
                    { 1563703640093356189L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "100000000", 1563703640093356032L, 57, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357089L },
                    { 1563703640097550436L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "0", 1563703640097550336L, 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579840L },
                    { 1563703640097550437L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "1", 1563703640097550336L, 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579841L },
                    { 1563703640097550438L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "2", 1563703640097550336L, 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579842L },
                    { 1563703640097550439L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "3", 1563703640097550336L, 3, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579843L },
                    { 1563703640097550440L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "4", 1563703640097550336L, 4, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579844L },
                    { 1563703640097550441L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "5", 1563703640097550336L, 5, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579845L },
                    { 1563703640097550442L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "6", 1563703640097550336L, 6, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579846L },
                    { 1563703640097550443L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "7", 1563703640097550336L, 7, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579847L },
                    { 1563703640097550444L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "8", 1563703640097550336L, 8, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579848L },
                    { 1563703640097550445L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "9", 1563703640097550336L, 9, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579849L },
                    { 1563703640097550446L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "10", 1563703640097550336L, 10, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579850L },
                    { 1563703640097550447L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "11", 1563703640097550336L, 11, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579851L },
                    { 1563703640097550448L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "12", 1563703640097550336L, 12, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579852L },
                    { 1563703640097550449L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "13", 1563703640097550336L, 13, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551349L },
                    { 1563703640097550450L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "14", 1563703640097550336L, 14, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551350L },
                    { 1563703640097550451L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "15", 1563703640097550336L, 15, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551351L },
                    { 1563703640097550452L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "16", 1563703640097550336L, 16, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551352L },
                    { 1563703640097550453L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "17", 1563703640097550336L, 17, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551353L },
                    { 1563703640097550454L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "18", 1563703640097550336L, 18, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551354L },
                    { 1563703640097550455L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "19", 1563703640097550336L, 19, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551355L },
                    { 1563703640097550456L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "20", 1563703640097550336L, 20, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579853L },
                    { 1563703640097550457L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "21", 1563703640097550336L, 21, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551357L },
                    { 1563703640097550458L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "22", 1563703640097550336L, 22, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551358L },
                    { 1563703640097550459L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "23", 1563703640097550336L, 23, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551359L },
                    { 1563703640097550460L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "24", 1563703640097550336L, 24, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551360L },
                    { 1563703640097550461L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "25", 1563703640097550336L, 25, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551361L },
                    { 1563703640097550462L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "30", 1563703640097550336L, 26, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551362L },
                    { 1563703640097550463L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "40", 1563703640097550336L, 27, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551363L },
                    { 1563703640097550464L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "50", 1563703640097550336L, 28, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551364L },
                    { 1563703640097550465L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "60", 1563703640097550336L, 29, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551365L },
                    { 1563703640097550466L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "70", 1563703640097550336L, 30, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551366L },
                    { 1563703640097550467L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "80", 1563703640097550336L, 31, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551367L },
                    { 1563703640097550468L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "90", 1563703640097550336L, 32, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551368L },
                    { 1563703640097550469L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "99", 1563703640097550336L, 33, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551369L },
                    { 1563703640097550470L, new[] { "einhundert" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "100", 1563703640097550336L, 34, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579854L },
                    { 1563703640097550471L, new[] { "hunderteins", "einhundertundeins", "hundertundeins" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "101", 1563703640097550336L, 35, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551371L },
                    { 1563703640097550472L, new[] { "hundertzehn", "einhundertundzehn", "hundertundzehn" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "110", 1563703640097550336L, 36, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551372L },
                    { 1563703640097550473L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "200", 1563703640097550336L, 37, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551373L },
                    { 1563703640097550474L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "300", 1563703640097550336L, 38, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551374L },
                    { 1563703640097550475L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "400", 1563703640097550336L, 39, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551375L },
                    { 1563703640097550476L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "500", 1563703640097550336L, 40, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551376L },
                    { 1563703640097550477L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "600", 1563703640097550336L, 41, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551377L },
                    { 1563703640097550478L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "700", 1563703640097550336L, 42, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551378L },
                    { 1563703640097550479L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "800", 1563703640097550336L, 43, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551379L },
                    { 1563703640097550480L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "900", 1563703640097550336L, 44, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551380L },
                    { 1563703640097550481L, new[] { "tausend" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "1000", 1563703640097550336L, 45, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551381L },
                    { 1563703640097550482L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "2000", 1563703640097550336L, 46, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551382L },
                    { 1563703640097550483L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "3000", 1563703640097550336L, 47, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551383L },
                    { 1563703640097550484L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "4000", 1563703640097550336L, 48, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551384L },
                    { 1563703640097550485L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "5000", 1563703640097550336L, 49, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551385L },
                    { 1563703640097550486L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "6000", 1563703640097550336L, 50, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551386L },
                    { 1563703640097550487L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "7000", 1563703640097550336L, 51, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551387L },
                    { 1563703640097550488L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "8000", 1563703640097550336L, 52, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551388L },
                    { 1563703640097550489L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "9000", 1563703640097550336L, 53, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551389L },
                    { 1563703640097550490L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "10000", 1563703640097550336L, 54, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551390L },
                    { 1563703640097550491L, new[] { "hunderttausend" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "100000", 1563703640097550336L, 55, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551391L },
                    { 1563703640097550492L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "1000000", 1563703640097550336L, 56, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551392L },
                    { 1563703640097550493L, new[] { "hundert Millionen" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "100000000", 1563703640097550336L, 57, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551393L }
                });

            migrationBuilder.InsertData(
                table: "learning_topic_rules",
                columns: new[] { "id", "created_at", "learning_topic_id", "pronunciation_rule_id", "sort_order", "updated_at", "version" },
                values: new object[,]
                {
                    { 1563703640093356332L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640093356032L, 1563703640093358032L, 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093356333L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640093356032L, 1563703640093358033L, 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093356334L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640093356032L, 1563703640093358034L, 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093356335L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640093356032L, 1563703640093358035L, 3, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093356336L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640093356032L, 1563703640093358036L, 4, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093356337L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640093356032L, 1563703640093358037L, 5, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097550636L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640097550336L, 1563703640097552336L, 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097550637L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640097550336L, 1563703640097552337L, 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097550638L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640097550336L, 1563703640097552338L, 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097550639L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640097550336L, 1563703640097552339L, 3, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097550640L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640097550336L, 1563703640097552340L, 4, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097550641L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640097550336L, 1563703640097552341L, 5, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L }
                });

            migrationBuilder.InsertData(
                table: "learning_topic_translations",
                columns: new[] { "id", "created_at", "introduction", "learning_topic_id", "locale", "name", "updated_at", "version" },
                values: new object[,]
                {
                    { 1563703640093356033L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Học số cơ bản, ghép hàng chục, trăm, nghìn và các số lớn. Đọc quy tắc, đối chiếu bảng tra rồi chọn cách đọc trong bài luyện. Bảng gồm các số nền tảng và ví dụ đại diện cho cách ghép số.", 1563703640093356032L, "vi", "Số đếm", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640093356034L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Learn basic numbers, tens, hundreds, thousands and larger values. Read the rules, use the reference table and choose a reading in short practice. The table provides building blocks and representative examples of number formation.", 1563703640093356032L, "en", "Numbers", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097550337L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Học số cơ bản, ghép hàng chục, trăm, nghìn và các số lớn. Đọc quy tắc, đối chiếu bảng tra rồi chọn cách đọc trong bài luyện. Bảng gồm các số nền tảng và ví dụ đại diện cho cách ghép số.", 1563703640097550336L, "vi", "Số đếm", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640097550338L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Learn basic numbers, tens, hundreds, thousands and larger values. Read the rules, use the reference table and choose a reading in short practice. The table provides building blocks and representative examples of number formation.", 1563703640097550336L, "en", "Numbers", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L }
                });

            migrationBuilder.InsertData(
                table: "pronunciation_rule_translations",
                columns: new[] { "id", "created_at", "explanation", "locale", "name", "pronunciation_rule_id", "updated_at", "usage_note", "version" },
                values: new object[,]
                {
                    { 1563703640093358132L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Học 0–10 trước rồi dùng làm phần ghép số. 0 thường đọc ゼロ, cũng có れい. 4 có よん/し, 7 có なな/しち, 9 có きゅう/く. Bảng dùng よん, なな, きゅう làm cách đọc chính của số đứng riêng. Ví dụ 1 = 一（いち）, 4 = 四（よん）, 7 = 七（なな）, 9 = 九（きゅう）, 10 = 十（じゅう）.", "vi", "Số 0–10 và cách đọc", 1563703640093358032L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Khi đi với giờ, ngày hoặc lượng từ, chọn cách đọc theo tổ hợp cụ thể. Âm tiết dài như じゅう cần được giữ đủ độ dài.", 1L },
                    { 1563703640093358133L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Learn 0–10 as building blocks. Zero is commonly ゼロ, with れい also used. Four has よん/し, seven なな/しち and nine きゅう/く. The table uses よん, なな and きゅう as primary standalone readings. Examples include 1 = 一（いち）, 4 = 四（よん）, 7 = 七（なな）, 9 = 九（きゅう） and 10 = 十（じゅう）.", "en", "Zero to ten and their readings", 1563703640093358032L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Clock times, calendar days and counters have context-specific readings. Preserve long vowels such as the one in じゅう.", 1L },
                    { 1563703640093358134L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ghép 十 với số đơn vị. 11 = 十一（じゅういち）, 12 = 十二（じゅうに）, 15 = 十五（じゅうご）, 18 = 十八（じゅうはち）, 19 = 十九（じゅうきゅう）. Bảng ưu tiên じゅうよん cho 14 và じゅうなな cho 17.", "vi", "Ghép số 11–19", 1563703640093358033L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640093358135L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Combine 十 with the units digit. Examples are 11 = 十一（じゅういち）, 12 = 十二（じゅうに）, 15 = 十五（じゅうご）, 18 = 十八（じゅうはち） and 19 = 十九（じゅうきゅう）. The table uses じゅうよん for 14 and じゅうなな for 17.", "en", "Forming eleven to nineteen", 1563703640093358033L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640093358136L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Số hàng chục đứng trước 十, rồi thêm hàng đơn vị. 20 = 二十（にじゅう）, 21 = 二十一（にじゅういち）, 30 = 三十（さんじゅう）, 40 = 四十（よんじゅう）, 99 = 九十九（きゅうじゅうきゅう）.", "vi", "Hàng chục và số ghép", 1563703640093358034L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640093358137L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Place the tens digit before 十, then add any units digit. Thus 20 = 二十（にじゅう）, 21 = 二十一（にじゅういち）, 30 = 三十（さんじゅう）, 40 = 四十（よんじゅう） and 99 = 九十九（きゅうじゅうきゅう）.", "en", "Tens and compound numbers", 1563703640093358034L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640093358138L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "100 là 百（ひゃく）, không thêm 一 trước 百 trong cách đếm thông thường. Chú ý 300 = 三百（さんびゃく）, 600 = 六百（ろっぴゃく）, 800 = 八百（はっぴゃく）. Các số khác như 200（にひゃく）, 500（ごひゃく）, 900（きゅうひゃく）ghép theo mẫu. Sau hàng trăm, đọc tiếp phần còn lại, như 101 = 百一（ひゃくいち） và 110 = 百十（ひゃくじゅう）.", "vi", "Hàng trăm và biến âm", 1563703640093358035L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640093358139L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "One hundred is 百（ひゃく）, normally without 一 before 百. Note 300 = 三百（さんびゃく）, 600 = 六百（ろっぴゃく） and 800 = 八百（はっぴゃく）. Other examples include 200（にひゃく）, 500（ごひゃく） and 900（きゅうひゃく）. Add the remaining digits after the hundreds, as in 101 = 百一（ひゃくいち） and 110 = 百十（ひゃくじゅう）.", "en", "Hundreds and sound changes", 1563703640093358035L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640093358140L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "1000 là 千（せん）. Chú ý 3000 = 三千（さんぜん） và 8000 = 八千（はっせん）. So sánh 2000（にせん）, 4000（よんせん）, 6000（ろくせん）. Ghép theo thứ tự nghìn, trăm, chục, đơn vị. Dạng thông thường của 1000 dùng 千; 一千 cũng xuất hiện khi cần làm rõ hoặc trong một số cách dùng.", "vi", "Hàng nghìn và biến âm", 1563703640093358036L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640093358141L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "One thousand is 千（せん）. Note 3000 = 三千（さんぜん） and 8000 = 八千（はっせん）. Compare 2000（にせん）, 4000（よんせん） and 6000（ろくせん）. Read thousands, hundreds, tens and units in order. 千 is the usual form for 1000, with 一千 also appearing for clarity or in particular contexts.", "en", "Thousands and sound changes", 1563703640093358036L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640093358142L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Nhóm số lớn theo bốn chữ số. 10000 = 一万（いちまん）, 100000 = 十万（じゅうまん）, 1000000 = 百万（ひゃくまん）, 100000000 = 一億（いちおく）. 万 là mười nghìn, 億 là một trăm triệu. Số ghép thêm phần dư sau đơn vị lớn.", "vi", "Số lớn với 万 và 億", 1563703640093358037L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640093358143L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Larger numbers are grouped in units of four digits. Thus 10000 = 一万（いちまん）, 100000 = 十万（じゅうまん）, 1000000 = 百万（ひゃくまん） and 100000000 = 一億（いちおく）. 万 means ten thousand and 億 means one hundred million. Add any remainder after the larger unit.", "en", "Larger numbers with 万 and 億", 1563703640093358037L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640097552436L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Học riêng null, eins, zwei, drei, vier, fünf, sechs, sieben, acht, neun, zehn, elf, zwölf. Dấu umlaut trong fünf và zwölf là một phần của cách viết. Bảng tra dùng eins khi số 1 đứng riêng.", "vi", "Số 0–12", 1563703640097552336L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "ein- dùng trong các số ghép như einundzwanzig. Trước danh từ, ein còn biến đổi theo giống và cách.", 1L },
                    { 1563703640097552437L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Learn null, eins, zwei, drei, vier, fünf, sechs, sieben, acht, neun, zehn, elf and zwölf individually. The umlauts in fünf and zwölf are part of the spelling. The table uses eins for standalone 1.", "en", "Zero to twelve", 1563703640097552336L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Use ein- in compounds such as einundzwanzig. Before nouns, ein also inflects for gender and case.", 1L },
                    { 1563703640097552438L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thường ghép đơn vị với zehn. 13 = dreizehn, 14 = vierzehn, 15 = fünfzehn, 18 = achtzehn, 19 = neunzehn. Hai dạng cần nhớ là 16 = sechzehn và 17 = siebzehn, có phần gốc rút gọn.", "vi", "Số 13–19", 1563703640097552337L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640097552439L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Usually combine the units word with zehn. Examples are 13 = dreizehn, 14 = vierzehn, 15 = fünfzehn, 18 = achtzehn and 19 = neunzehn. Remember the shortened stems in 16 = sechzehn and 17 = siebzehn.", "en", "Thirteen to nineteen", 1563703640097552337L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640097552440L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Các chục là zwanzig, dreißig, vierzig, fünfzig, sechzig, siebzig, achtzig, neunzig. Số ghép 21–99 đọc đơn vị + und + chục, viết liền. 21 = einundzwanzig, 24 = vierundzwanzig, 99 = neunundneunzig. Chú ý dreißig, sechzig và siebzig.", "vi", "Hàng chục và thứ tự đọc", 1563703640097552338L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640097552441L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The tens are zwanzig, dreißig, vierzig, fünfzig, sechzig, siebzig, achtzig and neunzig. Compound numbers from 21 to 99 use units + und + tens, written together. Examples are 21 = einundzwanzig, 24 = vierundzwanzig and 99 = neunundneunzig. Note the forms dreißig, sechzig and siebzig.", "en", "Tens and reading order", 1563703640097552338L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640097552442L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "100 có thể là hundert hoặc einhundert. Ghép số với hundert, như zweihundert (200), dreihundert (300), sechshundert (600), achthundert (800). 101 có thể là einhunderteins, 110 là einhundertzehn. Bảng dùng một dạng chính; phần luyện chấp nhận các dạng thay thế đã liệt kê cho mục đó.", "vi", "Hàng trăm", 1563703640097552339L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640097552443L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "One hundred can be hundert or einhundert. Combine a number with hundert, as in zweihundert (200), dreihundert (300), sechshundert (600) and achthundert (800). Examples include einhunderteins (101) and einhundertzehn (110). The table shows a primary form, and practice also accepts the alternatives listed for that item.", "en", "Hundreds", 1563703640097552339L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640097552444L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "1000 có thể là tausend hoặc eintausend. Tiếp tục với zweitausend (2000), dreitausend (3000), achttausend (8000), zehntausend (10000) và hunderttausend (100000). Viết các thành phần số dưới một triệu liền nhau theo cách viết chuẩn thông thường.", "vi", "Hàng nghìn", 1563703640097552340L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640097552445L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "One thousand can be tausend or eintausend. Continue with zweitausend (2000), dreitausend (3000), achttausend (8000), zehntausend (10000) and hunderttausend (100000). Number-word components below a million are normally written together.", "en", "Thousands", 1563703640097552340L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640097552446L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "1000000 là eine Million. Million là danh từ, viết hoa và tách khỏi số đứng trước. Số nhiều là Millionen, như hundert Millionen (100000000). Phân biệt ein trong số ghép và eine trước danh từ Million.", "vi", "Triệu và số lớn", 1563703640097552341L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640097552447L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "One million is eine Million. Million is a noun, capitalized and written separately from the preceding number. Its plural is Millionen, as in hundert Millionen (100000000). Distinguish ein in compound number words from eine before Million.", "en", "Millions and larger values", 1563703640097552341L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L }
                });

            migrationBuilder.InsertData(
                table: "vocabulary_senses",
                columns: new[] { "id", "code", "created_at", "part_of_speech", "sort_order", "updated_at", "version", "vocabulary_entry_id" },
                values: new object[,]
                {
                    { 1563703640093357243L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357043L },
                    { 1563703640093357244L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357044L },
                    { 1563703640093357245L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357045L },
                    { 1563703640093357246L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357046L },
                    { 1563703640093357247L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357047L },
                    { 1563703640093357248L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357048L },
                    { 1563703640093357249L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357049L },
                    { 1563703640093357250L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357050L },
                    { 1563703640093357251L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357051L },
                    { 1563703640093357252L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357052L },
                    { 1563703640093357253L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357053L },
                    { 1563703640093357254L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357054L },
                    { 1563703640093357255L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357055L },
                    { 1563703640093357256L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357056L },
                    { 1563703640093357257L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357057L },
                    { 1563703640093357258L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357058L },
                    { 1563703640093357259L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357059L },
                    { 1563703640093357260L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357060L },
                    { 1563703640093357261L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357061L },
                    { 1563703640093357262L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357062L },
                    { 1563703640093357263L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357063L },
                    { 1563703640093357264L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357064L },
                    { 1563703640093357265L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357065L },
                    { 1563703640093357267L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357067L },
                    { 1563703640093357268L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357068L },
                    { 1563703640093357269L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357069L },
                    { 1563703640093357270L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357070L },
                    { 1563703640093357271L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357071L },
                    { 1563703640093357272L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357072L },
                    { 1563703640093357273L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357073L },
                    { 1563703640093357274L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357074L },
                    { 1563703640093357275L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357075L },
                    { 1563703640093357276L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357076L },
                    { 1563703640093357278L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357078L },
                    { 1563703640093357279L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357079L },
                    { 1563703640093357280L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357080L },
                    { 1563703640093357281L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357081L },
                    { 1563703640093357282L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357082L },
                    { 1563703640093357283L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357083L },
                    { 1563703640093357284L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357084L },
                    { 1563703640093357285L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357085L },
                    { 1563703640093357286L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357086L },
                    { 1563703640093357287L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357087L },
                    { 1563703640093357288L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357088L },
                    { 1563703640093357289L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640093357089L },
                    { 1563703640097551549L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551349L },
                    { 1563703640097551550L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551350L },
                    { 1563703640097551551L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551351L },
                    { 1563703640097551552L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551352L },
                    { 1563703640097551553L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551353L },
                    { 1563703640097551554L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551354L },
                    { 1563703640097551555L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551355L },
                    { 1563703640097551557L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551357L },
                    { 1563703640097551558L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551358L },
                    { 1563703640097551559L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551359L },
                    { 1563703640097551560L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551360L },
                    { 1563703640097551561L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551361L },
                    { 1563703640097551562L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551362L },
                    { 1563703640097551563L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551363L },
                    { 1563703640097551564L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551364L },
                    { 1563703640097551565L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551365L },
                    { 1563703640097551566L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551366L },
                    { 1563703640097551567L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551367L },
                    { 1563703640097551568L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551368L },
                    { 1563703640097551569L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551369L },
                    { 1563703640097551571L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551371L },
                    { 1563703640097551572L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551372L },
                    { 1563703640097551573L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551373L },
                    { 1563703640097551574L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551374L },
                    { 1563703640097551575L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551375L },
                    { 1563703640097551576L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551376L },
                    { 1563703640097551577L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551377L },
                    { 1563703640097551578L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551378L },
                    { 1563703640097551579L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551379L },
                    { 1563703640097551580L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551380L },
                    { 1563703640097551581L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551381L },
                    { 1563703640097551582L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551382L },
                    { 1563703640097551583L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551383L },
                    { 1563703640097551584L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551384L },
                    { 1563703640097551585L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551385L },
                    { 1563703640097551586L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551386L },
                    { 1563703640097551587L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551387L },
                    { 1563703640097551588L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551388L },
                    { 1563703640097551589L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551389L },
                    { 1563703640097551590L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551390L },
                    { 1563703640097551591L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551391L },
                    { 1563703640097551592L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551392L },
                    { 1563703640097551593L, "number", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551393L }
                });

            migrationBuilder.InsertData(
                table: "vocabulary_sense_translations",
                columns: new[] { "id", "created_at", "locale", "meaning", "updated_at", "usage_note", "version", "vocabulary_sense_id" },
                values: new object[,]
                {
                    { 1563703640093357443L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 11.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357243L },
                    { 1563703640093357444L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 12.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357244L },
                    { 1563703640093357445L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 13.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357245L },
                    { 1563703640093357446L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 14.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357246L },
                    { 1563703640093357447L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 15.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357247L },
                    { 1563703640093357448L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 16.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357248L },
                    { 1563703640093357449L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 17.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357249L },
                    { 1563703640093357450L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 18.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357250L },
                    { 1563703640093357451L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 19.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357251L },
                    { 1563703640093357452L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 20.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357252L },
                    { 1563703640093357453L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 21.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357253L },
                    { 1563703640093357454L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 22.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357254L },
                    { 1563703640093357455L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 23.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357255L },
                    { 1563703640093357456L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 24.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357256L },
                    { 1563703640093357457L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 25.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357257L },
                    { 1563703640093357458L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 30.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357258L },
                    { 1563703640093357459L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 40.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357259L },
                    { 1563703640093357460L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 50.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357260L },
                    { 1563703640093357461L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 60.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357261L },
                    { 1563703640093357462L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 70.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357262L },
                    { 1563703640093357463L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 80.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357263L },
                    { 1563703640093357464L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 90.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357264L },
                    { 1563703640093357465L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 99.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357265L },
                    { 1563703640093357467L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 101.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357267L },
                    { 1563703640093357468L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 110.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357268L },
                    { 1563703640093357469L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 200.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357269L },
                    { 1563703640093357470L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 300.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357270L },
                    { 1563703640093357471L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 400.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357271L },
                    { 1563703640093357472L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 500.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357272L },
                    { 1563703640093357473L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 600.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357273L },
                    { 1563703640093357474L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 700.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357274L },
                    { 1563703640093357475L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 800.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357275L },
                    { 1563703640093357476L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 900.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357276L },
                    { 1563703640093357478L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 2000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357278L },
                    { 1563703640093357479L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 3000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357279L },
                    { 1563703640093357480L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 4000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357280L },
                    { 1563703640093357481L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 5000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357281L },
                    { 1563703640093357482L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 6000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357282L },
                    { 1563703640093357483L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 7000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357283L },
                    { 1563703640093357484L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 8000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357284L },
                    { 1563703640093357485L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 9000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357285L },
                    { 1563703640093357486L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 10000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357286L },
                    { 1563703640093357487L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 100000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357287L },
                    { 1563703640093357488L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 1000000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357288L },
                    { 1563703640093357489L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 100000000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357289L },
                    { 1563703640093357643L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 11.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357243L },
                    { 1563703640093357644L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 12.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357244L },
                    { 1563703640093357645L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 13.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357245L },
                    { 1563703640093357646L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 14.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357246L },
                    { 1563703640093357647L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 15.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357247L },
                    { 1563703640093357648L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 16.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357248L },
                    { 1563703640093357649L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 17.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357249L },
                    { 1563703640093357650L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 18.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357250L },
                    { 1563703640093357651L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 19.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357251L },
                    { 1563703640093357652L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 20.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357252L },
                    { 1563703640093357653L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 21.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357253L },
                    { 1563703640093357654L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 22.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357254L },
                    { 1563703640093357655L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 23.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357255L },
                    { 1563703640093357656L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 24.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357256L },
                    { 1563703640093357657L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 25.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357257L },
                    { 1563703640093357658L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 30.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357258L },
                    { 1563703640093357659L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 40.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357259L },
                    { 1563703640093357660L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 50.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357260L },
                    { 1563703640093357661L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 60.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357261L },
                    { 1563703640093357662L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 70.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357262L },
                    { 1563703640093357663L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 80.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357263L },
                    { 1563703640093357664L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 90.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357264L },
                    { 1563703640093357665L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 99.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357265L },
                    { 1563703640093357667L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 101.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357267L },
                    { 1563703640093357668L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 110.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357268L },
                    { 1563703640093357669L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 200.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357269L },
                    { 1563703640093357670L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 300.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357270L },
                    { 1563703640093357671L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 400.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357271L },
                    { 1563703640093357672L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 500.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357272L },
                    { 1563703640093357673L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 600.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357273L },
                    { 1563703640093357674L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 700.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357274L },
                    { 1563703640093357675L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 800.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357275L },
                    { 1563703640093357676L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 900.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357276L },
                    { 1563703640093357678L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 2000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357278L },
                    { 1563703640093357679L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 3000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357279L },
                    { 1563703640093357680L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 4000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357280L },
                    { 1563703640093357681L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 5000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357281L },
                    { 1563703640093357682L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 6000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357282L },
                    { 1563703640093357683L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 7000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357283L },
                    { 1563703640093357684L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 8000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357284L },
                    { 1563703640093357685L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 9000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357285L },
                    { 1563703640093357686L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 10000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357286L },
                    { 1563703640093357687L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 100000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357287L },
                    { 1563703640093357688L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 1000000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357288L },
                    { 1563703640093357689L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 100000000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640093357289L },
                    { 1563703640097551749L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 13.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551549L },
                    { 1563703640097551750L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 14.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551550L },
                    { 1563703640097551751L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 15.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551551L },
                    { 1563703640097551752L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 16.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551552L },
                    { 1563703640097551753L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 17.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551553L },
                    { 1563703640097551754L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 18.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551554L },
                    { 1563703640097551755L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 19.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551555L },
                    { 1563703640097551757L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 21.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551557L },
                    { 1563703640097551758L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 22.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551558L },
                    { 1563703640097551759L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 23.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551559L },
                    { 1563703640097551760L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 24.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551560L },
                    { 1563703640097551761L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 25.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551561L },
                    { 1563703640097551762L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 30.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551562L },
                    { 1563703640097551763L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 40.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551563L },
                    { 1563703640097551764L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 50.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551564L },
                    { 1563703640097551765L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 60.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551565L },
                    { 1563703640097551766L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 70.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551566L },
                    { 1563703640097551767L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 80.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551567L },
                    { 1563703640097551768L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 90.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551568L },
                    { 1563703640097551769L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 99.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551569L },
                    { 1563703640097551771L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 101.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551571L },
                    { 1563703640097551772L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 110.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551572L },
                    { 1563703640097551773L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 200.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551573L },
                    { 1563703640097551774L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 300.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551574L },
                    { 1563703640097551775L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 400.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551575L },
                    { 1563703640097551776L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 500.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551576L },
                    { 1563703640097551777L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 600.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551577L },
                    { 1563703640097551778L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 700.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551578L },
                    { 1563703640097551779L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 800.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551579L },
                    { 1563703640097551780L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 900.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551580L },
                    { 1563703640097551781L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 1000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551581L },
                    { 1563703640097551782L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 2000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551582L },
                    { 1563703640097551783L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 3000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551583L },
                    { 1563703640097551784L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 4000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551584L },
                    { 1563703640097551785L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 5000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551585L },
                    { 1563703640097551786L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 6000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551586L },
                    { 1563703640097551787L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 7000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551587L },
                    { 1563703640097551788L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 8000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551588L },
                    { 1563703640097551789L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 9000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551589L },
                    { 1563703640097551790L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 10000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551590L },
                    { 1563703640097551791L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 100000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551591L },
                    { 1563703640097551792L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 1000000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551592L },
                    { 1563703640097551793L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Số 100000000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551593L },
                    { 1563703640097551949L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 13.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551549L },
                    { 1563703640097551950L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 14.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551550L },
                    { 1563703640097551951L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 15.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551551L },
                    { 1563703640097551952L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 16.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551552L },
                    { 1563703640097551953L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 17.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551553L },
                    { 1563703640097551954L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 18.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551554L },
                    { 1563703640097551955L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 19.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551555L },
                    { 1563703640097551957L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 21.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551557L },
                    { 1563703640097551958L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 22.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551558L },
                    { 1563703640097551959L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 23.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551559L },
                    { 1563703640097551960L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 24.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551560L },
                    { 1563703640097551961L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 25.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551561L },
                    { 1563703640097551962L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 30.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551562L },
                    { 1563703640097551963L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 40.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551563L },
                    { 1563703640097551964L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 50.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551564L },
                    { 1563703640097551965L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 60.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551565L },
                    { 1563703640097551966L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 70.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551566L },
                    { 1563703640097551967L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 80.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551567L },
                    { 1563703640097551968L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 90.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551568L },
                    { 1563703640097551969L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 99.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551569L },
                    { 1563703640097551971L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 101.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551571L },
                    { 1563703640097551972L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 110.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551572L },
                    { 1563703640097551973L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 200.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551573L },
                    { 1563703640097551974L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 300.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551574L },
                    { 1563703640097551975L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 400.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551575L },
                    { 1563703640097551976L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 500.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551576L },
                    { 1563703640097551977L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 600.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551577L },
                    { 1563703640097551978L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 700.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551578L },
                    { 1563703640097551979L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 800.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551579L },
                    { 1563703640097551980L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 900.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551580L },
                    { 1563703640097551981L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 1000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551581L },
                    { 1563703640097551982L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 2000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551582L },
                    { 1563703640097551983L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 3000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551583L },
                    { 1563703640097551984L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 4000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551584L },
                    { 1563703640097551985L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 5000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551585L },
                    { 1563703640097551986L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 6000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551586L },
                    { 1563703640097551987L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 7000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551587L },
                    { 1563703640097551988L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 8000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551588L },
                    { 1563703640097551989L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 9000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551589L },
                    { 1563703640097551990L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 10000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551590L },
                    { 1563703640097551991L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 100000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551591L },
                    { 1563703640097551992L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 1000000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551592L },
                    { 1563703640097551993L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The number 100000000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640097551593L }
                });

            migrationBuilder.CreateIndex(
                name: "ix_learning_topic_items_source",
                table: "learning_topic_items",
                column: "vocabulary_entry_id");

            migrationBuilder.CreateIndex(
                name: "ix_learning_topic_items_topic_order_id",
                table: "learning_topic_items",
                columns: new[] { "learning_topic_id", "sort_order", "id" });

            migrationBuilder.CreateIndex(
                name: "ux_learning_topic_items_topic_display",
                table: "learning_topic_items",
                columns: new[] { "learning_topic_id", "display_text" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_learning_topic_items_topic_source",
                table: "learning_topic_items",
                columns: new[] { "learning_topic_id", "vocabulary_entry_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_learning_topic_rules_source",
                table: "learning_topic_rules",
                column: "pronunciation_rule_id");

            migrationBuilder.CreateIndex(
                name: "ix_learning_topic_rules_topic_order_id",
                table: "learning_topic_rules",
                columns: new[] { "learning_topic_id", "sort_order", "id" });

            migrationBuilder.CreateIndex(
                name: "ux_learning_topic_rules_topic_source",
                table: "learning_topic_rules",
                columns: new[] { "learning_topic_id", "pronunciation_rule_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_learning_topic_translations_topic_locale",
                table: "learning_topic_translations",
                columns: new[] { "learning_topic_id", "locale" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_learning_topics_language_order_id",
                table: "learning_topics",
                columns: new[] { "language_id", "sort_order", "id" });

            migrationBuilder.CreateIndex(
                name: "ux_learning_topics_language_code",
                table: "learning_topics",
                columns: new[] { "language_id", "code" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "learning_topic_items");

            migrationBuilder.DropTable(
                name: "learning_topic_rules");

            migrationBuilder.DropTable(
                name: "learning_topic_translations");

            migrationBuilder.DropTable(
                name: "learning_topics");

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640093358132L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640093358133L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640093358134L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640093358135L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640093358136L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640093358137L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640093358138L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640093358139L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640093358140L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640093358141L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640093358142L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640093358143L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640097552436L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640097552437L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640097552438L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640097552439L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640097552440L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640097552441L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640097552442L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640097552443L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640097552444L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640097552445L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640097552446L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640097552447L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357443L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357444L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357445L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357446L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357447L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357448L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357449L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357450L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357451L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357452L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357453L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357454L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357455L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357456L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357457L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357458L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357459L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357460L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357461L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357462L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357463L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357464L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357465L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357467L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357468L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357469L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357470L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357471L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357472L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357473L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357474L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357475L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357476L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357478L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357479L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357480L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357481L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357482L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357483L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357484L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357485L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357486L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357487L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357488L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357489L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357643L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357644L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357645L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357646L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357647L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357648L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357649L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357650L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357651L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357652L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357653L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357654L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357655L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357656L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357657L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357658L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357659L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357660L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357661L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357662L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357663L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357664L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357665L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357667L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357668L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357669L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357670L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357671L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357672L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357673L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357674L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357675L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357676L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357678L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357679L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357680L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357681L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357682L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357683L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357684L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357685L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357686L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357687L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357688L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640093357689L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551749L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551750L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551751L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551752L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551753L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551754L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551755L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551757L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551758L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551759L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551760L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551761L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551762L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551763L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551764L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551765L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551766L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551767L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551768L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551769L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551771L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551772L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551773L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551774L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551775L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551776L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551777L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551778L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551779L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551780L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551781L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551782L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551783L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551784L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551785L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551786L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551787L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551788L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551789L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551790L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551791L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551792L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551793L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551949L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551950L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551951L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551952L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551953L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551954L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551955L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551957L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551958L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551959L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551960L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551961L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551962L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551963L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551964L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551965L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551966L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551967L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551968L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551969L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551971L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551972L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551973L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551974L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551975L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551976L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551977L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551978L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551979L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551980L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551981L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551982L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551983L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551984L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551985L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551986L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551987L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551988L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551989L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551990L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551991L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551992L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640097551993L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640093358032L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640093358033L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640093358034L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640093358035L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640093358036L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640093358037L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640097552336L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640097552337L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640097552338L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640097552339L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640097552340L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640097552341L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357243L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357244L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357245L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357246L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357247L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357248L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357249L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357250L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357251L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357252L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357253L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357254L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357255L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357256L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357257L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357258L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357259L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357260L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357261L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357262L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357263L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357264L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357265L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357267L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357268L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357269L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357270L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357271L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357272L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357273L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357274L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357275L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357276L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357278L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357279L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357280L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357281L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357282L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357283L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357284L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357285L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357286L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357287L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357288L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640093357289L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551549L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551550L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551551L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551552L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551553L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551554L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551555L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551557L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551558L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551559L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551560L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551561L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551562L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551563L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551564L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551565L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551566L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551567L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551568L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551569L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551571L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551572L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551573L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551574L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551575L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551576L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551577L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551578L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551579L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551580L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551581L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551582L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551583L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551584L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551585L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551586L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551587L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551588L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551589L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551590L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551591L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551592L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640097551593L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357043L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357044L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357045L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357046L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357047L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357048L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357049L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357050L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357051L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357052L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357053L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357054L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357055L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357056L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357057L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357058L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357059L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357060L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357061L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357062L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357063L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357064L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357065L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357067L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357068L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357069L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357070L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357071L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357072L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357073L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357074L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357075L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357076L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357078L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357079L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357080L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357081L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357082L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357083L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357084L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357085L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357086L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357087L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357088L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640093357089L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551349L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551350L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551351L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551352L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551353L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551354L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551355L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551357L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551358L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551359L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551360L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551361L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551362L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551363L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551364L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551365L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551366L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551367L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551368L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551369L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551371L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551372L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551373L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551374L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551375L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551376L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551377L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551378L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551379L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551380L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551381L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551382L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551383L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551384L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551385L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551386L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551387L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551388L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551389L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551390L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551391L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551392L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640097551393L);
        }
    }
}
