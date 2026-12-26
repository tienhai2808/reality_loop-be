using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLearningCurriculum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "ak_writing_systems_id_language",
                table: "writing_systems",
                columns: new[] { "id", "language_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_writing_system_items_id_system",
                table: "writing_system_items",
                columns: new[] { "id", "writing_system_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_vocabulary_senses_id_entry",
                table: "vocabulary_senses",
                columns: new[] { "id", "vocabulary_entry_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_pronunciation_rules_id_language",
                table: "pronunciation_rules",
                columns: new[] { "id", "language_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_grammar_points_id_language",
                table: "grammar_points",
                columns: new[] { "id", "language_id" });

            migrationBuilder.CreateTable(
                name: "learning_courses",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    language_id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    native_title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    native_description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    is_published = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_courses", x => x.id);
                    table.UniqueConstraint("ak_learning_courses_id_language", x => new { x.id, x.language_id });
                    table.CheckConstraint("ck_learning_courses_code", "code ~ '^[a-z][a-z0-9-]*$'");
                    table.CheckConstraint("ck_learning_courses_ids", "id > 0 AND language_id > 0");
                    table.CheckConstraint("ck_learning_courses_order", "sort_order >= 0");
                    table.CheckConstraint("ck_learning_courses_text", "native_title ~ '[^[:space:]]' AND native_description ~ '[^[:space:]]'");
                    table.CheckConstraint("ck_learning_courses_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_learning_courses_version", "version > 0");
                    table.ForeignKey(
                        name: "FK_learning_courses_languages_language_id",
                        column: x => x.language_id,
                        principalTable: "languages",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "learning_course_translations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    learning_course_id = table.Column<long>(type: "bigint", nullable: false),
                    course_version = table.Column<long>(type: "bigint", nullable: false),
                    locale = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_course_translations", x => x.id);
                    table.CheckConstraint("ck_learning_course_translations_ids", "id > 0 AND learning_course_id > 0");
                    table.CheckConstraint("ck_learning_course_translations_locale", "locale ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
                    table.CheckConstraint("ck_learning_course_translations_text", "title ~ '[^[:space:]]' AND description ~ '[^[:space:]]'");
                    table.CheckConstraint("ck_learning_course_translations_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_learning_course_translations_versions", "version > 0 AND course_version > 0");
                    table.ForeignKey(
                        name: "FK_learning_course_translations_learning_courses_learning_cour~",
                        column: x => x.learning_course_id,
                        principalTable: "learning_courses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "learning_units",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    learning_course_id = table.Column<long>(type: "bigint", nullable: false),
                    language_id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    native_title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    native_description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    is_published = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_units", x => x.id);
                    table.UniqueConstraint("ak_learning_units_id_language", x => new { x.id, x.language_id });
                    table.CheckConstraint("ck_learning_units_code", "code ~ '^[a-z][a-z0-9-]*$'");
                    table.CheckConstraint("ck_learning_units_ids", "id > 0 AND language_id > 0 AND learning_course_id > 0");
                    table.CheckConstraint("ck_learning_units_order", "sort_order >= 0");
                    table.CheckConstraint("ck_learning_units_text", "native_title ~ '[^[:space:]]' AND native_description ~ '[^[:space:]]'");
                    table.CheckConstraint("ck_learning_units_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_learning_units_version", "version > 0");
                    table.ForeignKey(
                        name: "FK_learning_units_learning_courses_learning_course_id_language~",
                        columns: x => new { x.learning_course_id, x.language_id },
                        principalTable: "learning_courses",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "learning_lessons",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    learning_unit_id = table.Column<long>(type: "bigint", nullable: false),
                    language_id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    native_title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    native_objective = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    is_published = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_lessons", x => x.id);
                    table.UniqueConstraint("ak_learning_lessons_id_language", x => new { x.id, x.language_id });
                    table.CheckConstraint("ck_learning_lessons_code", "code ~ '^[a-z][a-z0-9-]*$'");
                    table.CheckConstraint("ck_learning_lessons_ids", "id > 0 AND language_id > 0 AND learning_unit_id > 0");
                    table.CheckConstraint("ck_learning_lessons_order", "sort_order >= 0");
                    table.CheckConstraint("ck_learning_lessons_text", "native_title ~ '[^[:space:]]' AND native_objective ~ '[^[:space:]]'");
                    table.CheckConstraint("ck_learning_lessons_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_learning_lessons_version", "version > 0");
                    table.ForeignKey(
                        name: "FK_learning_lessons_learning_units_learning_unit_id_language_id",
                        columns: x => new { x.learning_unit_id, x.language_id },
                        principalTable: "learning_units",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "learning_unit_translations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    learning_unit_id = table.Column<long>(type: "bigint", nullable: false),
                    unit_version = table.Column<long>(type: "bigint", nullable: false),
                    locale = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_unit_translations", x => x.id);
                    table.CheckConstraint("ck_learning_unit_translations_ids", "id > 0 AND learning_unit_id > 0");
                    table.CheckConstraint("ck_learning_unit_translations_locale", "locale ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
                    table.CheckConstraint("ck_learning_unit_translations_text", "title ~ '[^[:space:]]' AND description ~ '[^[:space:]]'");
                    table.CheckConstraint("ck_learning_unit_translations_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_learning_unit_translations_versions", "version > 0 AND unit_version > 0");
                    table.ForeignKey(
                        name: "FK_learning_unit_translations_learning_units_learning_unit_id",
                        column: x => x.learning_unit_id,
                        principalTable: "learning_units",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "learning_lesson_activities",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    learning_lesson_id = table.Column<long>(type: "bigint", nullable: false),
                    language_id = table.Column<long>(type: "bigint", nullable: false),
                    code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    kind = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    writing_system_id = table.Column<long>(type: "bigint", nullable: true),
                    writing_system_item_id = table.Column<long>(type: "bigint", nullable: true),
                    pronunciation_rule_id = table.Column<long>(type: "bigint", nullable: true),
                    vocabulary_entry_id = table.Column<long>(type: "bigint", nullable: true),
                    vocabulary_sense_id = table.Column<long>(type: "bigint", nullable: true),
                    grammar_point_id = table.Column<long>(type: "bigint", nullable: true),
                    learning_topic_id = table.Column<long>(type: "bigint", nullable: true),
                    reading_passage_id = table.Column<long>(type: "bigint", nullable: true),
                    is_published = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_lesson_activities", x => x.id);
                    table.CheckConstraint("ck_learning_lesson_activities_code", "code ~ '^[a-z][a-z0-9-]*$'");
                    table.CheckConstraint("ck_learning_lesson_activities_ids", "id > 0 AND learning_lesson_id > 0 AND language_id > 0\nAND (writing_system_id IS NULL OR writing_system_id > 0)\nAND (writing_system_item_id IS NULL OR writing_system_item_id > 0)\nAND (pronunciation_rule_id IS NULL OR pronunciation_rule_id > 0)\nAND (vocabulary_entry_id IS NULL OR vocabulary_entry_id > 0)\nAND (vocabulary_sense_id IS NULL OR vocabulary_sense_id > 0)\nAND (grammar_point_id IS NULL OR grammar_point_id > 0)\nAND (learning_topic_id IS NULL OR learning_topic_id > 0)\nAND (reading_passage_id IS NULL OR reading_passage_id > 0)");
                    table.CheckConstraint("ck_learning_lesson_activities_kind", "kind IN ('WritingSystemStudy', 'WritingSystemPractice', 'HandwritingPractice', 'PronunciationStudy', 'VocabularyStudy', 'GrammarStudy', 'GrammarPractice', 'LearningTopicStudy', 'LearningTopicPractice', 'ListeningPractice', 'ReadingStudy', 'ReadingPractice')");
                    table.CheckConstraint("ck_learning_lesson_activities_order", "sort_order >= 0");
                    table.CheckConstraint("ck_learning_lesson_activities_source", "(kind IN ('WritingSystemStudy', 'WritingSystemPractice') AND writing_system_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 1)\nOR (kind = 'HandwritingPractice' AND writing_system_id IS NOT NULL AND writing_system_item_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 2)\nOR (kind = 'PronunciationStudy' AND pronunciation_rule_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 1)\nOR (kind = 'VocabularyStudy' AND vocabulary_entry_id IS NOT NULL AND vocabulary_sense_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 2)\nOR (kind IN ('GrammarStudy', 'GrammarPractice') AND grammar_point_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 1)\nOR (kind IN ('LearningTopicStudy', 'LearningTopicPractice', 'ListeningPractice') AND learning_topic_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 1)\nOR (kind IN ('ReadingStudy', 'ReadingPractice') AND reading_passage_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 1)");
                    table.CheckConstraint("ck_learning_lesson_activities_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_learning_lesson_activities_version", "version > 0");
                    table.ForeignKey(
                        name: "FK_learning_lesson_activities_grammar_points_grammar_point_id_~",
                        columns: x => new { x.grammar_point_id, x.language_id },
                        principalTable: "grammar_points",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_lesson_activities_learning_lessons_learning_lesson~",
                        columns: x => new { x.learning_lesson_id, x.language_id },
                        principalTable: "learning_lessons",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_learning_lesson_activities_learning_topics_learning_topic_i~",
                        columns: x => new { x.learning_topic_id, x.language_id },
                        principalTable: "learning_topics",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_lesson_activities_pronunciation_rules_pronunciatio~",
                        columns: x => new { x.pronunciation_rule_id, x.language_id },
                        principalTable: "pronunciation_rules",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_lesson_activities_reading_passages_reading_passage~",
                        columns: x => new { x.reading_passage_id, x.language_id },
                        principalTable: "reading_passages",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_lesson_activities_vocabulary_entries_vocabulary_en~",
                        columns: x => new { x.vocabulary_entry_id, x.language_id },
                        principalTable: "vocabulary_entries",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_lesson_activities_vocabulary_senses_vocabulary_sen~",
                        columns: x => new { x.vocabulary_sense_id, x.vocabulary_entry_id },
                        principalTable: "vocabulary_senses",
                        principalColumns: new[] { "id", "vocabulary_entry_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_lesson_activities_writing_system_items_writing_sys~",
                        columns: x => new { x.writing_system_item_id, x.writing_system_id },
                        principalTable: "writing_system_items",
                        principalColumns: new[] { "id", "writing_system_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_lesson_activities_writing_systems_writing_system_i~",
                        columns: x => new { x.writing_system_id, x.language_id },
                        principalTable: "writing_systems",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "learning_lesson_translations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    learning_lesson_id = table.Column<long>(type: "bigint", nullable: false),
                    lesson_version = table.Column<long>(type: "bigint", nullable: false),
                    locale = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    objective = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_lesson_translations", x => x.id);
                    table.CheckConstraint("ck_learning_lesson_translations_ids", "id > 0 AND learning_lesson_id > 0");
                    table.CheckConstraint("ck_learning_lesson_translations_locale", "locale ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
                    table.CheckConstraint("ck_learning_lesson_translations_text", "title ~ '[^[:space:]]' AND objective ~ '[^[:space:]]'");
                    table.CheckConstraint("ck_learning_lesson_translations_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_learning_lesson_translations_versions", "version > 0 AND lesson_version > 0");
                    table.ForeignKey(
                        name: "FK_learning_lesson_translations_learning_lessons_learning_less~",
                        column: x => x.learning_lesson_id,
                        principalTable: "learning_lessons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ux_learning_course_translations_parent_locale",
                table: "learning_course_translations",
                columns: new[] { "learning_course_id", "locale" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_learning_courses_language_order_id",
                table: "learning_courses",
                columns: new[] { "language_id", "sort_order", "id" });

            migrationBuilder.CreateIndex(
                name: "ux_learning_courses_language_code",
                table: "learning_courses",
                columns: new[] { "language_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_learning_lesson_activities_character",
                table: "learning_lesson_activities",
                columns: new[] { "writing_system_item_id", "writing_system_id" },
                filter: "writing_system_item_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_learning_lesson_activities_grammar",
                table: "learning_lesson_activities",
                columns: new[] { "grammar_point_id", "language_id" },
                filter: "grammar_point_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_learning_lesson_activities_meaning",
                table: "learning_lesson_activities",
                columns: new[] { "vocabulary_sense_id", "vocabulary_entry_id" },
                filter: "vocabulary_sense_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_learning_lesson_activities_parent_order_id",
                table: "learning_lesson_activities",
                columns: new[] { "learning_lesson_id", "language_id", "sort_order", "id" });

            migrationBuilder.CreateIndex(
                name: "ix_learning_lesson_activities_pronunciation",
                table: "learning_lesson_activities",
                columns: new[] { "pronunciation_rule_id", "language_id" },
                filter: "pronunciation_rule_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_learning_lesson_activities_reading",
                table: "learning_lesson_activities",
                columns: new[] { "reading_passage_id", "language_id" },
                filter: "reading_passage_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_learning_lesson_activities_topic",
                table: "learning_lesson_activities",
                columns: new[] { "learning_topic_id", "language_id" },
                filter: "learning_topic_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_learning_lesson_activities_vocabulary",
                table: "learning_lesson_activities",
                columns: new[] { "vocabulary_entry_id", "language_id" },
                filter: "vocabulary_entry_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_learning_lesson_activities_writing_system",
                table: "learning_lesson_activities",
                columns: new[] { "writing_system_id", "language_id" },
                filter: "writing_system_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_learning_lesson_activities_parent_code",
                table: "learning_lesson_activities",
                columns: new[] { "learning_lesson_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_learning_lesson_translations_parent_locale",
                table: "learning_lesson_translations",
                columns: new[] { "learning_lesson_id", "locale" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_learning_lessons_parent_order_id",
                table: "learning_lessons",
                columns: new[] { "learning_unit_id", "language_id", "sort_order", "id" });

            migrationBuilder.CreateIndex(
                name: "ux_learning_lessons_parent_code",
                table: "learning_lessons",
                columns: new[] { "learning_unit_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_learning_unit_translations_parent_locale",
                table: "learning_unit_translations",
                columns: new[] { "learning_unit_id", "locale" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_learning_units_parent_order_id",
                table: "learning_units",
                columns: new[] { "learning_course_id", "language_id", "sort_order", "id" });

            migrationBuilder.CreateIndex(
                name: "ux_learning_units_parent_code",
                table: "learning_units",
                columns: new[] { "learning_course_id", "code" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Protect authored curriculum while checking and removing this catalog in one migration transaction.
            migrationBuilder.Sql("""
                LOCK TABLE learning_courses, learning_course_translations, learning_units, learning_unit_translations,
                    learning_lessons, learning_lesson_translations, learning_lesson_activities IN ACCESS EXCLUSIVE MODE;
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM learning_courses)
                        OR EXISTS (SELECT 1 FROM learning_course_translations)
                        OR EXISTS (SELECT 1 FROM learning_units)
                        OR EXISTS (SELECT 1 FROM learning_unit_translations)
                        OR EXISTS (SELECT 1 FROM learning_lessons)
                        OR EXISTS (SELECT 1 FROM learning_lesson_translations)
                        OR EXISTS (SELECT 1 FROM learning_lesson_activities) THEN
                        RAISE EXCEPTION 'Cannot roll back curriculum while authored courses, lessons or activities exist.';
                    END IF;
                END $$;
                """);

            migrationBuilder.DropTable(
                name: "learning_course_translations");

            migrationBuilder.DropTable(
                name: "learning_lesson_activities");

            migrationBuilder.DropTable(
                name: "learning_lesson_translations");

            migrationBuilder.DropTable(
                name: "learning_unit_translations");

            migrationBuilder.DropTable(
                name: "learning_lessons");

            migrationBuilder.DropTable(
                name: "learning_units");

            migrationBuilder.DropTable(
                name: "learning_courses");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_writing_systems_id_language",
                table: "writing_systems");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_writing_system_items_id_system",
                table: "writing_system_items");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_vocabulary_senses_id_entry",
                table: "vocabulary_senses");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_pronunciation_rules_id_language",
                table: "pronunciation_rules");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_grammar_points_id_language",
                table: "grammar_points");
        }
    }
}
