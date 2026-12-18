using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLearningTopicPracticeAndProgress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddUniqueConstraint(
                name: "ak_vocabulary_entries_id_language_id",
                table: "vocabulary_entries",
                columns: new[] { "id", "language_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_learning_topics_id_language_id",
                table: "learning_topics",
                columns: new[] { "id", "language_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_learning_topic_items_id_topic_vocabulary",
                table: "learning_topic_items",
                columns: new[] { "id", "learning_topic_id", "vocabulary_entry_id" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_learning_profiles_id_target_language",
                table: "learning_profiles",
                columns: new[] { "id", "target_language" });

            migrationBuilder.AddUniqueConstraint(
                name: "ak_languages_id_code",
                table: "languages",
                columns: new[] { "id", "code" });

            migrationBuilder.CreateTable(
                name: "learning_topic_practice_sessions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    learning_profile_id = table.Column<long>(type: "bigint", nullable: false),
                    learning_topic_id = table.Column<long>(type: "bigint", nullable: false),
                    language_id = table.Column<long>(type: "bigint", nullable: false),
                    target_language = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: false),
                    explanation_language = table.Column<string>(type: "character varying(35)", maxLength: 35, nullable: false),
                    topic_version = table.Column<long>(type: "bigint", nullable: false),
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
                    table.PrimaryKey("PK_learning_topic_practice_sessions", x => x.id);
                    table.UniqueConstraint("ak_topic_practice_sessions_id_topic_language", x => new { x.id, x.learning_topic_id, x.language_id });
                    table.CheckConstraint("ck_topic_practice_sessions_end_state", "(status = 'InProgress' AND ended_at IS NULL AND progress_recorded_at IS NULL)\nOR (status = 'Abandoned' AND ended_at IS NOT NULL AND ended_at >= created_at\n    AND ended_at = updated_at AND progress_recorded_at IS NULL)\nOR (status = 'Completed' AND ended_at IS NOT NULL AND ended_at >= created_at\n    AND ended_at <= updated_at AND (\n        (progress_recorded_at IS NULL AND ended_at = updated_at)\n        OR (progress_recorded_at IS NOT NULL AND progress_recorded_at >= ended_at AND progress_recorded_at = updated_at)))");
                    table.CheckConstraint("ck_topic_practice_sessions_ids", "id > 0 AND learning_profile_id > 0 AND learning_topic_id > 0 AND language_id > 0");
                    table.CheckConstraint("ck_topic_practice_sessions_languages", "target_language ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$' AND explanation_language ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
                    table.CheckConstraint("ck_topic_practice_sessions_question_count", "question_count BETWEEN 5 AND 10");
                    table.CheckConstraint("ck_topic_practice_sessions_request", "request_id <> '00000000-0000-0000-0000-000000000000'::uuid");
                    table.CheckConstraint("ck_topic_practice_sessions_status", "status IN ('InProgress', 'Completed', 'Abandoned')");
                    table.CheckConstraint("ck_topic_practice_sessions_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_topic_practice_sessions_versions", "version > 0 AND topic_version > 0");
                    table.ForeignKey(
                        name: "FK_learning_topic_practice_sessions_languages_language_id_targ~",
                        columns: x => new { x.language_id, x.target_language },
                        principalTable: "languages",
                        principalColumns: new[] { "id", "code" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_topic_practice_sessions_learning_profiles_learning~",
                        columns: x => new { x.learning_profile_id, x.target_language },
                        principalTable: "learning_profiles",
                        principalColumns: new[] { "id", "target_language" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_learning_topic_practice_sessions_learning_topics_learning_t~",
                        columns: x => new { x.learning_topic_id, x.language_id },
                        principalTable: "learning_topics",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "learning_topic_progress",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    learning_profile_id = table.Column<long>(type: "bigint", nullable: false),
                    learning_topic_id = table.Column<long>(type: "bigint", nullable: false),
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
                    table.PrimaryKey("PK_learning_topic_progress", x => x.id);
                    table.CheckConstraint("ck_topic_progress_counts", "completed_session_count >= 0 AND answered_question_count >= 0\nAND correct_answer_count >= 0 AND correct_answer_count <= answered_question_count\nAND answered_question_count::numeric BETWEEN completed_session_count::numeric * 5\n    AND completed_session_count::numeric * 10");
                    table.CheckConstraint("ck_topic_progress_ids", "id > 0 AND learning_profile_id > 0 AND learning_topic_id > 0 AND language_id > 0");
                    table.CheckConstraint("ck_topic_progress_language", "target_language ~ '^[a-z]{2,8}(-[a-z0-9]{1,8})*$'");
                    table.CheckConstraint("ck_topic_progress_last_practice", "(completed_session_count = 0 AND last_practiced_at IS NULL)\nOR (completed_session_count > 0 AND last_practiced_at IS NOT NULL AND last_practiced_at <= updated_at)");
                    table.CheckConstraint("ck_topic_progress_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_topic_progress_version", "version > 0");
                    table.ForeignKey(
                        name: "FK_learning_topic_progress_languages_language_id_target_langua~",
                        columns: x => new { x.language_id, x.target_language },
                        principalTable: "languages",
                        principalColumns: new[] { "id", "code" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_topic_progress_learning_profiles_learning_profile_~",
                        columns: x => new { x.learning_profile_id, x.target_language },
                        principalTable: "learning_profiles",
                        principalColumns: new[] { "id", "target_language" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_learning_topic_progress_learning_topics_learning_topic_id_l~",
                        columns: x => new { x.learning_topic_id, x.language_id },
                        principalTable: "learning_topics",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "learning_topic_practice_session_items",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false),
                    session_id = table.Column<long>(type: "bigint", nullable: false),
                    learning_topic_id = table.Column<long>(type: "bigint", nullable: false),
                    language_id = table.Column<long>(type: "bigint", nullable: false),
                    learning_topic_item_id = table.Column<long>(type: "bigint", nullable: false),
                    vocabulary_entry_id = table.Column<long>(type: "bigint", nullable: false),
                    topic_item_version = table.Column<long>(type: "bigint", nullable: false),
                    vocabulary_version = table.Column<long>(type: "bigint", nullable: false),
                    position = table.Column<int>(type: "integer", nullable: false),
                    display_text = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    term = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    expected_answer = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    accepted_answers = table.Column<string[]>(type: "character varying(200)[]", nullable: false),
                    options = table.Column<string[]>(type: "character varying(200)[]", nullable: false),
                    correct_option_index = table.Column<int>(type: "integer", nullable: false),
                    selected_option_index = table.Column<int>(type: "integer", nullable: true),
                    answered_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    version = table.Column<long>(type: "bigint", nullable: false, defaultValue: 1L),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "now()"),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_learning_topic_practice_session_items", x => x.id);
                    table.CheckConstraint("ck_topic_practice_items_answer_state", "(selected_option_index IS NULL AND answered_at IS NULL AND version = 1 AND updated_at = created_at)\nOR (selected_option_index IS NOT NULL AND answered_at IS NOT NULL AND version = 2\n    AND selected_option_index >= 0 AND selected_option_index < cardinality(options)\n    AND answered_at >= created_at AND answered_at = updated_at)");
                    table.CheckConstraint("ck_topic_practice_items_answers_distinct", "(cardinality(accepted_answers) < 2 OR lower(accepted_answers[1]) <> lower(accepted_answers[2])) AND (cardinality(accepted_answers) < 3 OR lower(accepted_answers[1]) <> lower(accepted_answers[3])) AND (cardinality(accepted_answers) < 4 OR lower(accepted_answers[1]) <> lower(accepted_answers[4])) AND (cardinality(accepted_answers) < 3 OR lower(accepted_answers[2]) <> lower(accepted_answers[3])) AND (cardinality(accepted_answers) < 4 OR lower(accepted_answers[2]) <> lower(accepted_answers[4])) AND (cardinality(accepted_answers) < 4 OR lower(accepted_answers[3]) <> lower(accepted_answers[4]))");
                    table.CheckConstraint("ck_topic_practice_items_answers_shape", "CASE WHEN cardinality(accepted_answers) = 0 THEN TRUE WHEN array_ndims(accepted_answers) = 1 AND array_lower(accepted_answers, 1) = 1 THEN cardinality(accepted_answers) BETWEEN 0 AND 4 AND array_position(accepted_answers, NULL) IS NULL ELSE FALSE END");
                    table.CheckConstraint("ck_topic_practice_items_answers_text", "(cardinality(accepted_answers) < 1 OR accepted_answers[1] ~ '[^[:space:]]') AND (cardinality(accepted_answers) < 2 OR accepted_answers[2] ~ '[^[:space:]]') AND (cardinality(accepted_answers) < 3 OR accepted_answers[3] ~ '[^[:space:]]') AND (cardinality(accepted_answers) < 4 OR accepted_answers[4] ~ '[^[:space:]]')");
                    table.CheckConstraint("ck_topic_practice_items_correct_index", "correct_option_index >= 0 AND correct_option_index < cardinality(options)");
                    table.CheckConstraint("ck_topic_practice_items_correct_reading", "COALESCE((lower(options[correct_option_index + 1]) = lower(expected_answer) OR lower(options[correct_option_index + 1]) = lower(accepted_answers[1]) OR lower(options[correct_option_index + 1]) = lower(accepted_answers[2]) OR lower(options[correct_option_index + 1]) = lower(accepted_answers[3]) OR lower(options[correct_option_index + 1]) = lower(accepted_answers[4])), FALSE)");
                    table.CheckConstraint("ck_topic_practice_items_ids", "id > 0 AND session_id > 0 AND learning_topic_id > 0 AND language_id > 0 AND learning_topic_item_id > 0 AND vocabulary_entry_id > 0");
                    table.CheckConstraint("ck_topic_practice_items_one_correct", "(CASE WHEN cardinality(options) >= 1 AND COALESCE((lower(options[1]) = lower(expected_answer) OR lower(options[1]) = lower(accepted_answers[1]) OR lower(options[1]) = lower(accepted_answers[2]) OR lower(options[1]) = lower(accepted_answers[3]) OR lower(options[1]) = lower(accepted_answers[4])), FALSE) THEN 1 ELSE 0 END) + (CASE WHEN cardinality(options) >= 2 AND COALESCE((lower(options[2]) = lower(expected_answer) OR lower(options[2]) = lower(accepted_answers[1]) OR lower(options[2]) = lower(accepted_answers[2]) OR lower(options[2]) = lower(accepted_answers[3]) OR lower(options[2]) = lower(accepted_answers[4])), FALSE) THEN 1 ELSE 0 END) + (CASE WHEN cardinality(options) >= 3 AND COALESCE((lower(options[3]) = lower(expected_answer) OR lower(options[3]) = lower(accepted_answers[1]) OR lower(options[3]) = lower(accepted_answers[2]) OR lower(options[3]) = lower(accepted_answers[3]) OR lower(options[3]) = lower(accepted_answers[4])), FALSE) THEN 1 ELSE 0 END) + (CASE WHEN cardinality(options) >= 4 AND COALESCE((lower(options[4]) = lower(expected_answer) OR lower(options[4]) = lower(accepted_answers[1]) OR lower(options[4]) = lower(accepted_answers[2]) OR lower(options[4]) = lower(accepted_answers[3]) OR lower(options[4]) = lower(accepted_answers[4])), FALSE) THEN 1 ELSE 0 END) = 1");
                    table.CheckConstraint("ck_topic_practice_items_options_distinct", "(cardinality(options) < 2 OR lower(options[1]) <> lower(options[2])) AND (cardinality(options) < 3 OR lower(options[1]) <> lower(options[3])) AND (cardinality(options) < 4 OR lower(options[1]) <> lower(options[4])) AND (cardinality(options) < 3 OR lower(options[2]) <> lower(options[3])) AND (cardinality(options) < 4 OR lower(options[2]) <> lower(options[4])) AND (cardinality(options) < 4 OR lower(options[3]) <> lower(options[4]))");
                    table.CheckConstraint("ck_topic_practice_items_options_shape", "CASE WHEN cardinality(options) = 0 THEN FALSE WHEN array_ndims(options) = 1 AND array_lower(options, 1) = 1 THEN cardinality(options) BETWEEN 2 AND 4 AND array_position(options, NULL) IS NULL ELSE FALSE END");
                    table.CheckConstraint("ck_topic_practice_items_options_text", "(cardinality(options) < 1 OR options[1] ~ '[^[:space:]]') AND (cardinality(options) < 2 OR options[2] ~ '[^[:space:]]') AND (cardinality(options) < 3 OR options[3] ~ '[^[:space:]]') AND (cardinality(options) < 4 OR options[4] ~ '[^[:space:]]')");
                    table.CheckConstraint("ck_topic_practice_items_position", "position BETWEEN 0 AND 9");
                    table.CheckConstraint("ck_topic_practice_items_text", "display_text ~ '[^[:space:]]' AND term ~ '[^[:space:]]' AND expected_answer ~ '[^[:space:]]'");
                    table.CheckConstraint("ck_topic_practice_items_timestamps", "updated_at >= created_at");
                    table.CheckConstraint("ck_topic_practice_items_versions", "version > 0 AND topic_item_version > 0 AND vocabulary_version > 0");
                    table.ForeignKey(
                        name: "FK_learning_topic_practice_session_items_learning_topic_items_~",
                        columns: x => new { x.learning_topic_item_id, x.learning_topic_id, x.vocabulary_entry_id },
                        principalTable: "learning_topic_items",
                        principalColumns: new[] { "id", "learning_topic_id", "vocabulary_entry_id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_learning_topic_practice_session_items_learning_topic_practi~",
                        columns: x => new { x.session_id, x.learning_topic_id, x.language_id },
                        principalTable: "learning_topic_practice_sessions",
                        principalColumns: new[] { "id", "learning_topic_id", "language_id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_learning_topic_practice_session_items_vocabulary_entries_vo~",
                        columns: x => new { x.vocabulary_entry_id, x.language_id },
                        principalTable: "vocabulary_entries",
                        principalColumns: new[] { "id", "language_id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_topic_practice_items_source",
                table: "learning_topic_practice_session_items",
                columns: new[] { "learning_topic_item_id", "learning_topic_id", "vocabulary_entry_id" });

            migrationBuilder.CreateIndex(
                name: "ix_topic_practice_items_vocabulary",
                table: "learning_topic_practice_session_items",
                columns: new[] { "vocabulary_entry_id", "language_id" });

            migrationBuilder.CreateIndex(
                name: "ux_topic_practice_items_session_position",
                table: "learning_topic_practice_session_items",
                columns: new[] { "session_id", "position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_topic_practice_items_session_source",
                table: "learning_topic_practice_session_items",
                columns: new[] { "session_id", "learning_topic_id", "language_id", "learning_topic_item_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_topic_practice_sessions_language",
                table: "learning_topic_practice_sessions",
                columns: new[] { "language_id", "target_language" });

            migrationBuilder.CreateIndex(
                name: "ix_topic_practice_sessions_profile_history",
                table: "learning_topic_practice_sessions",
                columns: new[] { "learning_profile_id", "target_language", "id" },
                descending: new[] { false, false, true });

            migrationBuilder.CreateIndex(
                name: "ix_topic_practice_sessions_profile_topic_history",
                table: "learning_topic_practice_sessions",
                columns: new[] { "learning_profile_id", "target_language", "learning_topic_id", "id" },
                descending: new[] { false, false, false, true });

            migrationBuilder.CreateIndex(
                name: "ix_topic_practice_sessions_topic",
                table: "learning_topic_practice_sessions",
                columns: new[] { "learning_topic_id", "language_id" });

            migrationBuilder.CreateIndex(
                name: "ux_topic_practice_sessions_profile_request",
                table: "learning_topic_practice_sessions",
                columns: new[] { "learning_profile_id", "request_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_topic_progress_language",
                table: "learning_topic_progress",
                columns: new[] { "language_id", "target_language" });

            migrationBuilder.CreateIndex(
                name: "ix_topic_progress_topic",
                table: "learning_topic_progress",
                columns: new[] { "learning_topic_id", "language_id" });

            migrationBuilder.CreateIndex(
                name: "ux_topic_progress_profile_language_topic",
                table: "learning_topic_progress",
                columns: new[] { "learning_profile_id", "target_language", "learning_topic_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (SELECT 1 FROM learning_topic_practice_sessions)
                        OR EXISTS (SELECT 1 FROM learning_topic_practice_session_items)
                        OR EXISTS (SELECT 1 FROM learning_topic_progress) THEN
                        RAISE EXCEPTION 'Cannot roll back LearningTopics practice while learner sessions or progress exist.';
                    END IF;
                END $$;
                """);

            migrationBuilder.DropTable(
                name: "learning_topic_practice_session_items");

            migrationBuilder.DropTable(
                name: "learning_topic_progress");

            migrationBuilder.DropTable(
                name: "learning_topic_practice_sessions");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_vocabulary_entries_id_language_id",
                table: "vocabulary_entries");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_learning_topics_id_language_id",
                table: "learning_topics");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_learning_topic_items_id_topic_vocabulary",
                table: "learning_topic_items");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_learning_profiles_id_target_language",
                table: "learning_profiles");

            migrationBuilder.DropUniqueConstraint(
                name: "ak_languages_id_code",
                table: "languages");
        }
    }
}
