using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLearningLessonSessionsAndProgress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "ak_writing_system_session_lesson_scope",
                table: "writing_system_practice_sessions",
                columns: new[] { "id", "learning_profile_id", "writing_system_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_reading_session_lesson_scope",
                table: "reading_practice_sessions",
                columns: new[] { "id", "learning_profile_id", "reading_passage_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_listening_session_lesson_scope",
                table: "listening_practice_sessions",
                columns: new[] { "id", "learning_profile_id", "learning_topic_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_learning_topic_session_lesson_scope",
                table: "learning_topic_practice_sessions",
                columns: new[] { "id", "learning_profile_id", "learning_topic_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_lesson_activities_session_scope",
                table: "learning_lesson_activities",
                columns: new[] { "id", "learning_lesson_id", "language_id", "kind" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_handwriting_templates_id_item",
                table: "handwriting_templates",
                columns: new[] { "id", "writing_system_item_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_handwriting_characters_result_scope",
                table: "handwriting_practice_characters",
                columns: new[] { "id", "attempt_id", "template_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_handwriting_attempt_lesson_scope",
                table: "handwriting_practice_attempts",
                columns: new[] { "id", "learning_profile_id", "writing_system_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_grammar_session_lesson_scope",
                table: "grammar_practice_sessions",
                columns: new[] { "id", "learning_profile_id", "language_id" });

            migrationBuilder.CreateTable(
                name: "learning_lesson_progress",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    learning_profile_id = table.Column<long>(type: "bigint", nullable: false),
                    learning_lesson_id = table.Column<long>(type: "bigint", nullable: false),
                    language_id = table.Column<long>(type: "bigint", nullable: false),
                    target_language = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: false),
                    completed_session_count = table.Column<long>(type: "bigint", nullable: false),
                    first_completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    last_completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    last_completed_lesson_version = table.Column<long>(type: "bigint", nullable: true),
                    last_completed_content_revision = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: true),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_lesson_progress", x => x.id);
                    table.CheckConstraint("ck_learning_lesson_progress_ids", "id > 0 AND learning_profile_id > 0 AND learning_lesson_id > 0 AND language_id > 0");
                    table.CheckConstraint("ck_learning_lesson_progress_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_learning_lesson_progress_version", "version > 0");
                    table.CheckConstraint("ck_lesson_progress_completion", "(completed_session_count = 0 AND first_completed_at IS NULL AND last_completed_at IS NULL\n    AND last_completed_lesson_version IS NULL AND last_completed_content_revision IS NULL)\nOR (completed_session_count > 0 AND first_completed_at IS NOT NULL AND last_completed_at IS NOT NULL\n    AND first_completed_at <= last_completed_at AND last_completed_at <= updated_at\n    AND last_completed_lesson_version IS NOT NULL AND last_completed_lesson_version > 0\n    AND last_completed_content_revision IS NOT NULL AND last_completed_content_revision ~ '^[0-9a-f]{64}$')");
                    table.CheckConstraint("ck_lesson_progress_language", "target_language ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
                    table.ForeignKey(
                        name: "FK_learning_lesson_progress_languages_language_id_target_langu~",
                        columns: x => new { x.language_id, x.target_language },
                        principalTable: "languages",
                        principalColumns: new[] { "id", "code" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_lesson_progress_learning_lessons_learning_lesson_i~",
                        columns: x => new { x.learning_lesson_id, x.language_id },
                        principalTable: "learning_lessons",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_lesson_progress_learning_profiles_learning_profile~",
                        columns: x => new { x.learning_profile_id, x.target_language },
                        principalTable: "learning_profiles",
                        principalColumns: new[] { "id", "target_language" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "learning_lesson_sessions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    learning_profile_id = table.Column<long>(type: "bigint", nullable: false),
                    learning_lesson_id = table.Column<long>(type: "bigint", nullable: false),
                    language_id = table.Column<long>(type: "bigint", nullable: false),
                    target_language = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: false),
                    explanation_language = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: false),
                    lesson_version = table.Column<long>(type: "bigint", nullable: false),
                    unit_version = table.Column<long>(type: "bigint", nullable: false),
                    course_version = table.Column<long>(type: "bigint", nullable: false),
                    lesson_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    native_title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    native_objective = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    objective = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    translation_locale = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    translation_version = table.Column<long>(type: "bigint", nullable: true),
                    content_revision = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    activity_count = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    ended_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    progress_recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_lesson_sessions", x => x.id);
                    table.UniqueConstraint("ak_lesson_sessions_scope", x => new { x.id, x.learning_profile_id, x.learning_lesson_id, x.language_id });
                    table.CheckConstraint("ck_learning_lesson_sessions_ids", "id > 0 AND learning_profile_id > 0 AND learning_lesson_id > 0 AND language_id > 0");
                    table.CheckConstraint("ck_learning_lesson_sessions_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_learning_lesson_sessions_version", "version > 0");
                    table.CheckConstraint("ck_lesson_sessions_code", "lesson_code ~ '^[a-z][a-z0-9-]*$'");
                    table.CheckConstraint("ck_lesson_sessions_editions", "lesson_version > 0 AND unit_version > 0 AND course_version > 0 AND content_revision ~ '^[0-9a-f]{64}$'");
                    table.CheckConstraint("ck_lesson_sessions_end_state", "(status = 'InProgress' AND ended_at IS NULL AND progress_recorded_at IS NULL)\nOR (status = 'Abandoned' AND ended_at IS NOT NULL AND ended_at >= created_at\n    AND ended_at = updated_at AND progress_recorded_at IS NULL)\nOR (status = 'Completed' AND ended_at IS NOT NULL AND ended_at >= created_at AND ended_at <= updated_at\n    AND ((progress_recorded_at IS NULL AND ended_at = updated_at)\n        OR (progress_recorded_at IS NOT NULL AND progress_recorded_at >= ended_at AND progress_recorded_at = updated_at)))");
                    table.CheckConstraint("ck_lesson_sessions_languages", "target_language ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$' AND explanation_language ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
                    table.CheckConstraint("ck_lesson_sessions_request", "request_id <> '00000000-0000-0000-0000-000000000000'::uuid");
                    table.CheckConstraint("ck_lesson_sessions_size", "activity_count BETWEEN 1 AND 100");
                    table.CheckConstraint("ck_lesson_sessions_status", "status IN ('InProgress', 'Completed', 'Abandoned')");
                    table.CheckConstraint("ck_lesson_sessions_text", "native_title ~ '[^[:space:]]' AND native_objective ~ '[^[:space:]]' AND title ~ '[^[:space:]]' AND objective ~ '[^[:space:]]'");
                    table.CheckConstraint("ck_lesson_sessions_translation", "(translation_locale IS NULL AND translation_version IS NULL AND title = native_title AND objective = native_objective)\nOR (translation_locale IS NOT NULL AND translation_locale ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'\n    AND translation_locale IN (explanation_language, 'en') AND translation_version IS NOT NULL AND translation_version > 0)");
                    table.ForeignKey(
                        name: "FK_learning_lesson_sessions_languages_language_id_target_langu~",
                        columns: x => new { x.language_id, x.target_language },
                        principalTable: "languages",
                        principalColumns: new[] { "id", "code" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_lesson_sessions_learning_lessons_learning_lesson_i~",
                        columns: x => new { x.learning_lesson_id, x.language_id },
                        principalTable: "learning_lessons",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_lesson_sessions_learning_profiles_learning_profile~",
                        columns: x => new { x.learning_profile_id, x.target_language },
                        principalTable: "learning_profiles",
                        principalColumns: new[] { "id", "target_language" },
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "learning_lesson_session_items",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    session_id = table.Column<long>(type: "bigint", nullable: false),
                    learning_profile_id = table.Column<long>(type: "bigint", nullable: false),
                    learning_lesson_id = table.Column<long>(type: "bigint", nullable: false),
                    language_id = table.Column<long>(type: "bigint", nullable: false),
                    learning_lesson_activity_id = table.Column<long>(type: "bigint", nullable: false),
                    activity_version = table.Column<long>(type: "bigint", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    activity_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    kind = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    source_version = table.Column<long>(type: "bigint", nullable: false),
                    related_source_version = table.Column<long>(type: "bigint", nullable: true),
                    template_id = table.Column<long>(type: "bigint", nullable: true),
                    template_version = table.Column<long>(type: "bigint", nullable: true),
                    writing_system_id = table.Column<long>(type: "bigint", nullable: true),
                    writing_system_item_id = table.Column<long>(type: "bigint", nullable: true),
                    pronunciation_rule_id = table.Column<long>(type: "bigint", nullable: true),
                    vocabulary_entry_id = table.Column<long>(type: "bigint", nullable: true),
                    vocabulary_sense_id = table.Column<long>(type: "bigint", nullable: true),
                    grammar_point_id = table.Column<long>(type: "bigint", nullable: true),
                    learning_topic_id = table.Column<long>(type: "bigint", nullable: true),
                    reading_passage_id = table.Column<long>(type: "bigint", nullable: true),
                    writing_practice_session_id = table.Column<long>(type: "bigint", nullable: true),
                    handwriting_attempt_id = table.Column<long>(type: "bigint", nullable: true),
                    handwriting_character_id = table.Column<long>(type: "bigint", nullable: true),
                    grammar_practice_session_id = table.Column<long>(type: "bigint", nullable: true),
                    topic_practice_session_id = table.Column<long>(type: "bigint", nullable: true),
                    listening_practice_session_id = table.Column<long>(type: "bigint", nullable: true),
                    reading_practice_session_id = table.Column<long>(type: "bigint", nullable: true),
                    evidence_version = table.Column<long>(type: "bigint", nullable: true),
                    evidence_completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    completed_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_lesson_session_items", x => x.id);
                    table.CheckConstraint("ck_lesson_items_code", "activity_code ~ '^[a-z][a-z0-9-]*$'");
                    table.CheckConstraint("ck_lesson_items_evidence", "(completed_at IS NULL AND version = 1 AND updated_at = created_at AND num_nonnulls(writing_practice_session_id, handwriting_attempt_id, grammar_practice_session_id, topic_practice_session_id, listening_practice_session_id, reading_practice_session_id) = 0\n    AND handwriting_character_id IS NULL AND evidence_version IS NULL AND evidence_completed_at IS NULL)\nOR (completed_at IS NOT NULL AND completed_at >= created_at AND completed_at = updated_at AND version > 1 AND (\n    (kind IN ('WritingSystemStudy','PronunciationStudy','VocabularyStudy','GrammarStudy','LearningTopicStudy','ReadingStudy')\n        AND num_nonnulls(writing_practice_session_id, handwriting_attempt_id, grammar_practice_session_id, topic_practice_session_id, listening_practice_session_id, reading_practice_session_id) = 0 AND handwriting_character_id IS NULL AND evidence_version IS NULL AND evidence_completed_at IS NULL)\n    OR (num_nonnulls(writing_practice_session_id, handwriting_attempt_id, grammar_practice_session_id, topic_practice_session_id, listening_practice_session_id, reading_practice_session_id) = 1 AND evidence_version IS NOT NULL AND evidence_version > 0\n        AND evidence_completed_at IS NOT NULL AND evidence_completed_at >= created_at AND evidence_completed_at <= completed_at\n        AND (\n            (kind = 'WritingSystemPractice' AND writing_practice_session_id IS NOT NULL AND handwriting_character_id IS NULL)\n            OR (kind = 'HandwritingPractice' AND handwriting_attempt_id IS NOT NULL AND handwriting_character_id IS NOT NULL)\n            OR (kind = 'GrammarPractice' AND grammar_practice_session_id IS NOT NULL AND handwriting_character_id IS NULL)\n            OR (kind = 'LearningTopicPractice' AND topic_practice_session_id IS NOT NULL AND handwriting_character_id IS NULL)\n            OR (kind = 'ListeningPractice' AND listening_practice_session_id IS NOT NULL AND handwriting_character_id IS NULL)\n            OR (kind = 'ReadingPractice' AND reading_practice_session_id IS NOT NULL AND handwriting_character_id IS NULL)\n        ))))");
                    table.CheckConstraint("ck_lesson_items_ids", "id > 0 AND session_id > 0 AND learning_profile_id > 0 AND learning_lesson_id > 0 AND language_id > 0 AND learning_lesson_activity_id > 0");
                    table.CheckConstraint("ck_lesson_items_kind", "kind IN ('WritingSystemStudy', 'WritingSystemPractice', 'HandwritingPractice', 'PronunciationStudy', 'VocabularyStudy', 'GrammarStudy', 'GrammarPractice', 'LearningTopicStudy', 'LearningTopicPractice', 'ListeningPractice', 'ReadingStudy', 'ReadingPractice')");
                    table.CheckConstraint("ck_lesson_items_optional_ids", "(writing_system_id IS NULL OR writing_system_id > 0) AND (writing_system_item_id IS NULL OR writing_system_item_id > 0) AND (pronunciation_rule_id IS NULL OR pronunciation_rule_id > 0) AND (vocabulary_entry_id IS NULL OR vocabulary_entry_id > 0) AND (vocabulary_sense_id IS NULL OR vocabulary_sense_id > 0) AND (grammar_point_id IS NULL OR grammar_point_id > 0) AND (learning_topic_id IS NULL OR learning_topic_id > 0) AND (reading_passage_id IS NULL OR reading_passage_id > 0) AND (writing_practice_session_id IS NULL OR writing_practice_session_id > 0) AND (handwriting_attempt_id IS NULL OR handwriting_attempt_id > 0) AND (grammar_practice_session_id IS NULL OR grammar_practice_session_id > 0) AND (topic_practice_session_id IS NULL OR topic_practice_session_id > 0) AND (listening_practice_session_id IS NULL OR listening_practice_session_id > 0) AND (reading_practice_session_id IS NULL OR reading_practice_session_id > 0) AND (handwriting_character_id IS NULL OR handwriting_character_id > 0)");
                    table.CheckConstraint("ck_lesson_items_paired_version", "(kind IN ('HandwritingPractice','VocabularyStudy')) = (related_source_version IS NOT NULL)");
                    table.CheckConstraint("ck_lesson_items_position", "position BETWEEN 0 AND 99");
                    table.CheckConstraint("ck_lesson_items_source", "(kind IN ('WritingSystemStudy', 'WritingSystemPractice') AND writing_system_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 1)\nOR (kind = 'HandwritingPractice' AND writing_system_id IS NOT NULL AND writing_system_item_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 2)\nOR (kind = 'PronunciationStudy' AND pronunciation_rule_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 1)\nOR (kind = 'VocabularyStudy' AND vocabulary_entry_id IS NOT NULL AND vocabulary_sense_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 2)\nOR (kind IN ('GrammarStudy', 'GrammarPractice') AND grammar_point_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 1)\nOR (kind IN ('LearningTopicStudy', 'LearningTopicPractice', 'ListeningPractice') AND learning_topic_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 1)\nOR (kind IN ('ReadingStudy', 'ReadingPractice') AND reading_passage_id IS NOT NULL AND num_nonnulls(writing_system_id, writing_system_item_id, pronunciation_rule_id, vocabulary_entry_id, vocabulary_sense_id, grammar_point_id, learning_topic_id, reading_passage_id) = 1)");
                    table.CheckConstraint("ck_lesson_items_template", "(kind = 'HandwritingPractice' AND template_id IS NOT NULL AND template_id > 0 AND template_version IS NOT NULL AND template_version > 0)\nOR (kind <> 'HandwritingPractice' AND template_id IS NULL AND template_version IS NULL)");
                    table.CheckConstraint("ck_lesson_items_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_lesson_items_versions", "version > 0 AND activity_version > 0 AND source_version > 0 AND (related_source_version IS NULL OR related_source_version > 0)");
                    table.ForeignKey(
                        name: "fk_lesson_items_grammar_result",
                        columns: x => new { x.grammar_practice_session_id, x.learning_profile_id, x.language_id },
                        principalTable: "grammar_practice_sessions",
                        principalColumns: new[] { "id", "learning_profile_id", "language_id" },
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "fk_lesson_items_handwriting_result",
                        columns: x => new { x.handwriting_attempt_id, x.learning_profile_id, x.writing_system_id },
                        principalTable: "handwriting_practice_attempts",
                        principalColumns: new[] { "id", "learning_profile_id", "writing_system_id" },
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "fk_lesson_items_handwriting_character",
                        columns: x => new { x.handwriting_character_id, x.handwriting_attempt_id, x.template_id },
                        principalTable: "handwriting_practice_characters",
                        principalColumns: new[] { "id", "attempt_id", "template_id" },
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "FK_learning_lesson_session_items_handwriting_templates_templat~",
                        columns: x => new { x.template_id, x.writing_system_item_id },
                        principalTable: "handwriting_templates",
                        principalColumns: new[] { "id", "writing_system_item_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_lesson_session_items_learning_lesson_activities_le~",
                        columns: x => new { x.learning_lesson_activity_id, x.learning_lesson_id, x.language_id, x.kind },
                        principalTable: "learning_lesson_activities",
                        principalColumns: new[] { "id", "learning_lesson_id", "language_id", "kind" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_lesson_session_items_learning_lesson_sessions_sess~",
                        columns: x => new { x.session_id, x.learning_profile_id, x.learning_lesson_id, x.language_id },
                        principalTable: "learning_lesson_sessions",
                        principalColumns: new[] { "id", "learning_profile_id", "learning_lesson_id", "language_id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_lesson_items_topic_result",
                        columns: x => new { x.topic_practice_session_id, x.learning_profile_id, x.learning_topic_id },
                        principalTable: "learning_topic_practice_sessions",
                        principalColumns: new[] { "id", "learning_profile_id", "learning_topic_id" },
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "fk_lesson_items_listening_result",
                        columns: x => new { x.listening_practice_session_id, x.learning_profile_id, x.learning_topic_id },
                        principalTable: "listening_practice_sessions",
                        principalColumns: new[] { "id", "learning_profile_id", "learning_topic_id" },
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "fk_lesson_items_reading_result",
                        columns: x => new { x.reading_practice_session_id, x.learning_profile_id, x.reading_passage_id },
                        principalTable: "reading_practice_sessions",
                        principalColumns: new[] { "id", "learning_profile_id", "reading_passage_id" },
                        onDelete: ReferentialAction.NoAction);
                    table.ForeignKey(
                        name: "fk_lesson_items_writing_result",
                        columns: x => new { x.writing_practice_session_id, x.learning_profile_id, x.writing_system_id },
                        principalTable: "writing_system_practice_sessions",
                        principalColumns: new[] { "id", "learning_profile_id", "writing_system_id" },
                        onDelete: ReferentialAction.NoAction);
                });

            migrationBuilder.CreateIndex(
                name: "ix_learning_lesson_progress_language",
                table: "learning_lesson_progress",
                columns: new[] { "language_id", "target_language" });

            migrationBuilder.CreateIndex(
                name: "ix_learning_lesson_progress_lesson",
                table: "learning_lesson_progress",
                columns: new[] { "learning_lesson_id", "language_id" });

            migrationBuilder.CreateIndex(
                name: "ux_lesson_progress_profile_lesson",
                table: "learning_lesson_progress",
                columns: new[] { "learning_profile_id", "target_language", "learning_lesson_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_lesson_items_activity",
                table: "learning_lesson_session_items",
                columns: new[] { "learning_lesson_activity_id", "learning_lesson_id", "language_id", "kind" });

            migrationBuilder.CreateIndex(
                name: "ix_lesson_items_handwriting_attempt_id",
                table: "learning_lesson_session_items",
                columns: new[] { "handwriting_attempt_id", "learning_profile_id", "writing_system_id" },
                filter: "handwriting_attempt_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_lesson_items_template",
                table: "learning_lesson_session_items",
                columns: new[] { "template_id", "writing_system_item_id" },
                filter: "template_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_lesson_items_grammar_practice_session_id",
                table: "learning_lesson_session_items",
                columns: new[] { "grammar_practice_session_id", "learning_profile_id", "language_id" },
                unique: true,
                filter: "grammar_practice_session_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_lesson_items_handwriting_character",
                table: "learning_lesson_session_items",
                columns: new[] { "handwriting_character_id", "handwriting_attempt_id", "template_id" },
                unique: true,
                filter: "handwriting_character_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_lesson_items_listening_practice_session_id",
                table: "learning_lesson_session_items",
                columns: new[] { "listening_practice_session_id", "learning_profile_id", "learning_topic_id" },
                unique: true,
                filter: "listening_practice_session_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_lesson_items_position",
                table: "learning_lesson_session_items",
                columns: new[] { "session_id", "position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_lesson_items_reading_practice_session_id",
                table: "learning_lesson_session_items",
                columns: new[] { "reading_practice_session_id", "learning_profile_id", "reading_passage_id" },
                unique: true,
                filter: "reading_practice_session_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_lesson_items_source",
                table: "learning_lesson_session_items",
                columns: new[] { "session_id", "learning_profile_id", "learning_lesson_id", "language_id", "learning_lesson_activity_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_lesson_items_topic_practice_session_id",
                table: "learning_lesson_session_items",
                columns: new[] { "topic_practice_session_id", "learning_profile_id", "learning_topic_id" },
                unique: true,
                filter: "topic_practice_session_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ux_lesson_items_writing_practice_session_id",
                table: "learning_lesson_session_items",
                columns: new[] { "writing_practice_session_id", "learning_profile_id", "writing_system_id" },
                unique: true,
                filter: "writing_practice_session_id IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_learning_lesson_sessions_language",
                table: "learning_lesson_sessions",
                columns: new[] { "language_id", "target_language" });

            migrationBuilder.CreateIndex(
                name: "IX_learning_lesson_sessions_learning_profile_id_target_language",
                table: "learning_lesson_sessions",
                columns: new[] { "learning_profile_id", "target_language" });

            migrationBuilder.CreateIndex(
                name: "ix_learning_lesson_sessions_lesson",
                table: "learning_lesson_sessions",
                columns: new[] { "learning_lesson_id", "language_id" });

            migrationBuilder.CreateIndex(
                name: "ix_lesson_sessions_history",
                table: "learning_lesson_sessions",
                columns: new[] { "learning_profile_id", "id" },
                descending: new[] { false, true });

            migrationBuilder.CreateIndex(
                name: "ix_lesson_sessions_lesson_history",
                table: "learning_lesson_sessions",
                columns: new[] { "learning_profile_id", "learning_lesson_id", "id" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "ux_lesson_sessions_active",
                table: "learning_lesson_sessions",
                columns: new[] { "learning_profile_id", "learning_lesson_id" },
                unique: true,
                filter: "status = 'InProgress'");

            migrationBuilder.CreateIndex(
                name: "ux_lesson_sessions_profile_request",
                table: "learning_lesson_sessions",
                columns: new[] { "learning_profile_id", "request_id" },
                unique: true);

            // PostgreSQL checks these FKs at commit so profile cascade can delete result and lesson rows in either trigger order.
            migrationBuilder.Sql("""
                ALTER TABLE learning_lesson_session_items ALTER CONSTRAINT fk_lesson_items_writing_result DEFERRABLE INITIALLY DEFERRED;
                ALTER TABLE learning_lesson_session_items ALTER CONSTRAINT fk_lesson_items_handwriting_result DEFERRABLE INITIALLY DEFERRED;
                ALTER TABLE learning_lesson_session_items ALTER CONSTRAINT fk_lesson_items_handwriting_character DEFERRABLE INITIALLY DEFERRED;
                ALTER TABLE learning_lesson_session_items ALTER CONSTRAINT fk_lesson_items_grammar_result DEFERRABLE INITIALLY DEFERRED;
                ALTER TABLE learning_lesson_session_items ALTER CONSTRAINT fk_lesson_items_topic_result DEFERRABLE INITIALLY DEFERRED;
                ALTER TABLE learning_lesson_session_items ALTER CONSTRAINT fk_lesson_items_listening_result DEFERRABLE INITIALLY DEFERRED;
                ALTER TABLE learning_lesson_session_items ALTER CONSTRAINT fk_lesson_items_reading_result DEFERRABLE INITIALLY DEFERRED;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Guard the emptiness check and table removal with the same migration transaction.
            migrationBuilder.Sql("""
                LOCK TABLE learning_lesson_sessions, learning_lesson_session_items, learning_lesson_progress IN ACCESS EXCLUSIVE MODE;
                DO $$ BEGIN
                    IF EXISTS (SELECT 1 FROM learning_lesson_sessions)
                        OR EXISTS (SELECT 1 FROM learning_lesson_session_items)
                        OR EXISTS (SELECT 1 FROM learning_lesson_progress) THEN
                        RAISE EXCEPTION 'Cannot roll back learning lessons while learner sessions, completions or progress exist.';
                    END IF;
                END $$;
                """);

            migrationBuilder.DropTable(
                name: "learning_lesson_progress");

            migrationBuilder.DropTable(
                name: "learning_lesson_session_items");

            migrationBuilder.DropTable(
                name: "learning_lesson_sessions");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_writing_system_session_lesson_scope",
                table: "writing_system_practice_sessions");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_reading_session_lesson_scope",
                table: "reading_practice_sessions");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_listening_session_lesson_scope",
                table: "listening_practice_sessions");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_learning_topic_session_lesson_scope",
                table: "learning_topic_practice_sessions");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_lesson_activities_session_scope",
                table: "learning_lesson_activities");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_handwriting_templates_id_item",
                table: "handwriting_templates");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_handwriting_characters_result_scope",
                table: "handwriting_practice_characters");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_handwriting_attempt_lesson_scope",
                table: "handwriting_practice_attempts");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_grammar_session_lesson_scope",
                table: "grammar_practice_sessions");
        }
    }
}
