using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddReadingPracticeAndProgress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "ak_reading_questions_id_passage",
                table: "reading_questions",
                columns: new[] { "id", "reading_passage_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_reading_passages_id_language",
                table: "reading_passages",
                columns: new[] { "id", "language_id" });

            migrationBuilder.CreateTable(
                name: "reading_passage_progress",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    learning_profile_id = table.Column<long>(type: "bigint", nullable: false),
                    reading_passage_id = table.Column<long>(type: "bigint", nullable: false),
                    language_id = table.Column<long>(type: "bigint", nullable: false),
                    target_language = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: false),
                    completed_session_count = table.Column<long>(type: "bigint", nullable: false),
                    answered_question_count = table.Column<long>(type: "bigint", nullable: false),
                    correct_answer_count = table.Column<long>(type: "bigint", nullable: false),
                    last_practiced_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reading_passage_progress", x => x.id);
                    table.CheckConstraint("ck_reading_passage_progress_counts", "completed_session_count >= 0 AND answered_question_count >= 0\nAND correct_answer_count >= 0 AND correct_answer_count <= answered_question_count\nAND answered_question_count::numeric BETWEEN completed_session_count::numeric * 1\n    AND completed_session_count::numeric * 100");
                    table.CheckConstraint("ck_reading_passage_progress_ids", "id > 0 AND learning_profile_id > 0 AND reading_passage_id > 0 AND language_id > 0");
                    table.CheckConstraint("ck_reading_passage_progress_language", "target_language ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
                    table.CheckConstraint("ck_reading_passage_progress_last_practice", "(completed_session_count = 0 AND last_practiced_at IS NULL)\nOR (completed_session_count > 0 AND last_practiced_at IS NOT NULL AND last_practiced_at <= updated_at)");
                    table.CheckConstraint("ck_reading_passage_progress_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_reading_passage_progress_version", "version > 0");
                    table.ForeignKey(
                        name: "FK_reading_passage_progress_languages_language_id_target_langu~",
                        columns: x => new { x.language_id, x.target_language },
                        principalTable: "languages",
                        principalColumns: new[] { "id", "code" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reading_passage_progress_learning_profiles_learning_profile~",
                        columns: x => new { x.learning_profile_id, x.target_language },
                        principalTable: "learning_profiles",
                        principalColumns: new[] { "id", "target_language" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reading_passage_progress_reading_passages_reading_passage_i~",
                        columns: x => new { x.reading_passage_id, x.language_id },
                        principalTable: "reading_passages",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reading_practice_sessions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    learning_profile_id = table.Column<long>(type: "bigint", nullable: false),
                    reading_passage_id = table.Column<long>(type: "bigint", nullable: false),
                    language_id = table.Column<long>(type: "bigint", nullable: false),
                    target_language = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: false),
                    explanation_language = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: false),
                    passage_version = table.Column<long>(type: "bigint", nullable: false),
                    passage_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    native_title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    body = table.Column<string>(type: "character varying(12000)", maxLength: 12000, nullable: false),
                    translated_body = table.Column<string>(type: "character varying(12000)", maxLength: 12000, nullable: true),
                    notes = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    translation_locale = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: true),
                    translation_version = table.Column<long>(type: "bigint", nullable: true),
                    question_count = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false, defaultValue: "InProgress"),
                    ended_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    progress_recorded_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reading_practice_sessions", x => x.id);
                    table.UniqueConstraint("ak_reading_practice_sessions_id_passage", x => new { x.id, x.reading_passage_id });
                    table.CheckConstraint("ck_reading_practice_sessions_code", "passage_code ~ '^[a-z][a-z0-9-]*$'");
                    table.CheckConstraint("ck_reading_practice_sessions_end_state", "(status = 'InProgress' AND ended_at IS NULL AND progress_recorded_at IS NULL)\nOR (status = 'Abandoned' AND ended_at IS NOT NULL AND ended_at >= created_at\n    AND ended_at = updated_at AND progress_recorded_at IS NULL)\nOR (status = 'Completed' AND ended_at IS NOT NULL AND ended_at >= created_at\n    AND ended_at <= updated_at AND (\n        (progress_recorded_at IS NULL AND ended_at = updated_at)\n        OR (progress_recorded_at IS NOT NULL AND progress_recorded_at >= ended_at AND progress_recorded_at = updated_at)))");
                    table.CheckConstraint("ck_reading_practice_sessions_ids", "id > 0 AND learning_profile_id > 0 AND reading_passage_id > 0 AND language_id > 0");
                    table.CheckConstraint("ck_reading_practice_sessions_languages", "target_language ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$' AND explanation_language ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
                    table.CheckConstraint("ck_reading_practice_sessions_question_count", "question_count BETWEEN 1 AND 100");
                    table.CheckConstraint("ck_reading_practice_sessions_request", "request_id <> '00000000-0000-0000-0000-000000000000'::uuid");
                    table.CheckConstraint("ck_reading_practice_sessions_status", "status IN ('InProgress', 'Completed', 'Abandoned')");
                    table.CheckConstraint("ck_reading_practice_sessions_text", "native_title ~ '[^[:space:]]' AND title ~ '[^[:space:]]' AND body ~ '[^[:space:]]' AND (notes IS NULL OR notes ~ '[^[:space:]]')");
                    table.CheckConstraint("ck_reading_practice_sessions_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_reading_practice_sessions_translation", "(translation_locale IS NULL AND translation_version IS NULL AND translated_body IS NULL AND notes IS NULL AND title = native_title)\nOR (translation_locale IS NOT NULL AND translation_locale ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'\n    AND (translation_locale = explanation_language OR translation_locale = 'en')\n    AND translation_version IS NOT NULL AND translation_version > 0\n    AND translated_body IS NOT NULL AND translated_body ~ '[^[:space:]]')");
                    table.CheckConstraint("ck_reading_practice_sessions_versions", "version > 0 AND passage_version > 0");
                    table.ForeignKey(
                        name: "FK_reading_practice_sessions_languages_language_id_target_lang~",
                        columns: x => new { x.language_id, x.target_language },
                        principalTable: "languages",
                        principalColumns: new[] { "id", "code" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reading_practice_sessions_learning_profiles_learning_profil~",
                        columns: x => new { x.learning_profile_id, x.target_language },
                        principalTable: "learning_profiles",
                        principalColumns: new[] { "id", "target_language" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reading_practice_sessions_reading_passages_reading_passage_~",
                        columns: x => new { x.reading_passage_id, x.language_id },
                        principalTable: "reading_passages",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reading_practice_session_items",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    session_id = table.Column<long>(type: "bigint", nullable: false),
                    reading_passage_id = table.Column<long>(type: "bigint", nullable: false),
                    reading_question_id = table.Column<long>(type: "bigint", nullable: false),
                    question_version = table.Column<long>(type: "bigint", nullable: false),
                    translation_version = table.Column<long>(type: "bigint", nullable: false),
                    translation_locale = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    question_code = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    prompt = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    options = table.Column<string[]>(type: "character varying(250)[]", nullable: false),
                    explanation = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    correct_option_index = table.Column<int>(type: "integer", nullable: false),
                    selected_option_index = table.Column<int>(type: "integer", nullable: true),
                    answered_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reading_practice_session_items", x => x.id);
                    table.CheckConstraint("ck_reading_practice_items_answer_state", "(selected_option_index IS NULL AND answered_at IS NULL AND version = 1 AND updated_at = created_at)\nOR (selected_option_index IS NOT NULL AND answered_at IS NOT NULL AND version = 2\n    AND selected_option_index >= 0 AND selected_option_index < cardinality(options)\n    AND answered_at >= created_at AND answered_at = updated_at)");
                    table.CheckConstraint("ck_reading_practice_items_code", "question_code ~ '^[a-z][a-z0-9-]*$'");
                    table.CheckConstraint("ck_reading_practice_items_correct_index", "correct_option_index >= 0 AND correct_option_index < cardinality(options)");
                    table.CheckConstraint("ck_reading_practice_items_ids", "id > 0 AND session_id > 0 AND reading_passage_id > 0 AND reading_question_id > 0");
                    table.CheckConstraint("ck_reading_practice_items_locale", "translation_locale ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
                    table.CheckConstraint("ck_reading_practice_items_options_distinct", "options[1] <> options[2]\nAND (cardinality(options) < 3 OR (options[1] <> options[3] AND options[2] <> options[3]))\nAND (cardinality(options) < 4 OR (options[1] <> options[4] AND options[2] <> options[4] AND options[3] <> options[4]))");
                    table.CheckConstraint("ck_reading_practice_items_options_shape", "CASE WHEN array_ndims(options) = 1 AND array_lower(options, 1) = 1\n    THEN cardinality(options) BETWEEN 2 AND 4 AND array_position(options, NULL) IS NULL\n    ELSE FALSE END");
                    table.CheckConstraint("ck_reading_practice_items_options_text", "options[1] ~ '[^[:space:]]' AND options[2] ~ '[^[:space:]]'\nAND (cardinality(options) < 3 OR options[3] ~ '[^[:space:]]')\nAND (cardinality(options) < 4 OR options[4] ~ '[^[:space:]]')");
                    table.CheckConstraint("ck_reading_practice_items_position", "position BETWEEN 0 AND 99");
                    table.CheckConstraint("ck_reading_practice_items_text", "prompt ~ '[^[:space:]]' AND explanation ~ '[^[:space:]]'");
                    table.CheckConstraint("ck_reading_practice_items_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_reading_practice_items_versions", "version > 0 AND question_version > 0 AND translation_version > 0");
                    table.ForeignKey(
                        name: "FK_reading_practice_session_items_reading_practice_sessions_se~",
                        columns: x => new { x.session_id, x.reading_passage_id },
                        principalTable: "reading_practice_sessions",
                        principalColumns: new[] { "id", "reading_passage_id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_reading_practice_session_items_reading_questions_reading_qu~",
                        columns: x => new { x.reading_question_id, x.reading_passage_id },
                        principalTable: "reading_questions",
                        principalColumns: new[] { "id", "reading_passage_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_reading_passage_progress_language",
                table: "reading_passage_progress",
                columns: new[] { "language_id", "target_language" });

            migrationBuilder.CreateIndex(
                name: "ix_reading_passage_progress_passage",
                table: "reading_passage_progress",
                columns: new[] { "reading_passage_id", "language_id" });

            migrationBuilder.CreateIndex(
                name: "ux_reading_passage_progress_profile_language_passage",
                table: "reading_passage_progress",
                columns: new[] { "learning_profile_id", "target_language", "reading_passage_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_reading_practice_items_source",
                table: "reading_practice_session_items",
                columns: new[] { "reading_question_id", "reading_passage_id" });

            migrationBuilder.CreateIndex(
                name: "ux_reading_practice_items_session_position",
                table: "reading_practice_session_items",
                columns: new[] { "session_id", "position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_reading_practice_items_session_source",
                table: "reading_practice_session_items",
                columns: new[] { "session_id", "reading_passage_id", "reading_question_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_reading_practice_sessions_language",
                table: "reading_practice_sessions",
                columns: new[] { "language_id", "target_language" });

            migrationBuilder.CreateIndex(
                name: "ix_reading_practice_sessions_passage",
                table: "reading_practice_sessions",
                columns: new[] { "reading_passage_id", "language_id" });

            migrationBuilder.CreateIndex(
                name: "ix_reading_practice_sessions_profile_history",
                table: "reading_practice_sessions",
                columns: new[] { "learning_profile_id", "target_language", "id" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "ix_reading_practice_sessions_profile_passage_history",
                table: "reading_practice_sessions",
                columns: new[] { "learning_profile_id", "target_language", "reading_passage_id", "id" },
                descending: new[] { false, false, false, true });

            migrationBuilder.CreateIndex(
                name: "ux_reading_practice_sessions_profile_request",
                table: "reading_practice_sessions",
                columns: new[] { "learning_profile_id", "request_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Keep learner data and the emptiness check protected by the migration transaction.
            migrationBuilder.Sql("""
                LOCK TABLE reading_practice_sessions, reading_practice_session_items, reading_passage_progress
                    IN ACCESS EXCLUSIVE MODE;
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM reading_practice_sessions)
                        OR EXISTS (SELECT 1 FROM reading_practice_session_items)
                        OR EXISTS (SELECT 1 FROM reading_passage_progress) THEN
                        RAISE EXCEPTION 'Cannot roll back reading practice while learner sessions or progress exist.';
                    END IF;
                END $$;
                """);

            migrationBuilder.DropTable(
                name: "reading_passage_progress");

            migrationBuilder.DropTable(
                name: "reading_practice_session_items");

            migrationBuilder.DropTable(
                name: "reading_practice_sessions");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_reading_questions_id_passage",
                table: "reading_questions");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_reading_passages_id_language",
                table: "reading_passages");
        }
    }
}
