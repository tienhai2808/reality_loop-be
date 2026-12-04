using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTimeAndCalendarLearningTopics : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "learning_topics",
                columns: new[] { "id", "code", "created_at", "is_published", "language_id", "native_name", "sort_order", "updated_at", "version" },
                values: new object[,]
                {
                    { 1563703640101744640L, "calendar", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "曜日と日付", 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105938944L, "calendar", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Wochentage und Datum", 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110133248L, "clock-time", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "時刻の読み方", 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114327552L, "clock-time", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Uhrzeiten", 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L }
                });

            migrationBuilder.InsertData(
                table: "pronunciation_rules",
                columns: new[] { "id", "code", "created_at", "is_published", "language_id", "native_name", "sort_order", "updated_at", "version" },
                values: new object[,]
                {
                    { 1563703640101746640L, "calendar-weekdays", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "曜日", 18, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101746641L, "calendar-months", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "月の読み方", 19, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101746642L, "calendar-days", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "日にち", 20, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101746643L, "calendar-years", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "年の読み方", 21, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101746644L, "calendar-full-date", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "日付の順序", 22, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101746645L, "calendar-relative-dates", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "今日・明日・昨日", 23, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940944L, "calendar-weekdays", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Wochentage", 18, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940945L, "calendar-months", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Monate", 19, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940946L, "calendar-ordinals", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Ordnungszahlen im Datum", 20, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940947L, "calendar-years", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Jahreszahlen", 21, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940948L, "calendar-full-date", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Datum und Präpositionen", 22, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940949L, "calendar-relative-dates", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Relative Zeitangaben", 23, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110135248L, "clock-time-hours", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "時の読み方", 24, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110135249L, "clock-time-minutes", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "分の読み方", 25, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110135250L, "clock-time-combined", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "時分の組み合わせ", 26, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110135251L, "clock-time-half", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "半", 27, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110135252L, "clock-time-am-pm", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "午前と午後", 28, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110135253L, "clock-time-questions", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "時刻を尋ねる", 29, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114329552L, "clock-time-official", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Offizielle Uhrzeit", 24, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114329553L, "clock-time-minutes", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Minuten lesen", 25, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114329554L, "clock-time-past-to", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Nach und vor", 26, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114329555L, "clock-time-half", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Halb vor der nächsten Stunde", 27, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114329556L, "clock-time-day-periods", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Tageszeiten", 28, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114329557L, "clock-time-questions", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, "Nach der Uhrzeit fragen", 29, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L }
                });

            migrationBuilder.InsertData(
                table: "vocabulary_entries",
                columns: new[] { "id", "audio_url", "code", "created_at", "is_published", "language_id", "reading", "sort_order", "term", "updated_at", "version" },
                values: new object[,]
                {
                    { 1563703640101745650L, null, "calendar-month-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "いちがつ", 510, "一月", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745651L, null, "calendar-month-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にがつ", 511, "二月", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745652L, null, "calendar-month-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんがつ", 512, "三月", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745653L, null, "calendar-month-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "しがつ", 513, "四月", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745654L, null, "calendar-month-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごがつ", 514, "五月", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745655L, null, "calendar-month-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ろくがつ", 515, "六月", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745656L, null, "calendar-month-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "しちがつ", 516, "七月", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745657L, null, "calendar-month-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "はちがつ", 517, "八月", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745658L, null, "calendar-month-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "くがつ", 518, "九月", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745659L, null, "calendar-month-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうがつ", 519, "十月", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745660L, null, "calendar-month-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅういちがつ", 520, "十一月", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745661L, null, "calendar-month-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうにがつ", 521, "十二月", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745670L, null, "calendar-day-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ついたち", 530, "一日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745671L, null, "calendar-day-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ふつか", 531, "二日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745672L, null, "calendar-day-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "みっか", 532, "三日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745673L, null, "calendar-day-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よっか", 533, "四日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745674L, null, "calendar-day-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "いつか", 534, "五日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745675L, null, "calendar-day-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "むいか", 535, "六日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745676L, null, "calendar-day-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "なのか", 536, "七日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745677L, null, "calendar-day-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ようか", 537, "八日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745678L, null, "calendar-day-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ここのか", 538, "九日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745679L, null, "calendar-day-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "とおか", 539, "十日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745680L, null, "calendar-day-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅういちにち", 540, "十一日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745681L, null, "calendar-day-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうににち", 541, "十二日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745682L, null, "calendar-day-13", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうさんにち", 542, "十三日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745683L, null, "calendar-day-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうよっか", 543, "十四日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745684L, null, "calendar-day-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうごにち", 544, "十五日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745685L, null, "calendar-day-16", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうろくにち", 545, "十六日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745686L, null, "calendar-day-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうしちにち", 546, "十七日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745687L, null, "calendar-day-18", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうはちにち", 547, "十八日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745688L, null, "calendar-day-19", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうくにち", 548, "十九日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745689L, null, "calendar-day-20", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "はつか", 549, "二十日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745690L, null, "calendar-day-21", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅういちにち", 550, "二十一日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745691L, null, "calendar-day-22", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうににち", 551, "二十二日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745692L, null, "calendar-day-23", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうさんにち", 552, "二十三日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745693L, null, "calendar-day-24", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうよっか", 553, "二十四日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745694L, null, "calendar-day-25", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうごにち", 554, "二十五日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745695L, null, "calendar-day-26", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうろくにち", 555, "二十六日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745696L, null, "calendar-day-27", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうしちにち", 556, "二十七日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745697L, null, "calendar-day-28", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうはちにち", 557, "二十八日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745698L, null, "calendar-day-29", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうくにち", 558, "二十九日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745699L, null, "calendar-day-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじゅうにち", 559, "三十日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745700L, null, "calendar-day-31", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじゅういちにち", 560, "三十一日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745713L, null, "calendar-day-after-tomorrow", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "あさって", 573, "明後日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745714L, null, "calendar-day-before-yesterday", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "おととい", 574, "一昨日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745720L, null, "calendar-year-1990", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "せんきゅうひゃくきゅうじゅうねん", 580, "千九百九十年", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745721L, null, "calendar-year-1999", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "せんきゅうひゃくきゅうじゅうきゅうねん", 581, "千九百九十九年", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745722L, null, "calendar-year-2000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にせんねん", 582, "二千年", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745723L, null, "calendar-year-2004", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にせんよねん", 583, "二千四年", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745724L, null, "calendar-year-2024", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にせんにじゅうよねん", 584, "二千二十四年", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745725L, null, "calendar-year-2026", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にせんにじゅうろくねん", 585, "二千二十六年", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745730L, null, "calendar-date-2000-01-01", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にせんねんいちがつついたち", 590, "二千年一月一日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745731L, null, "calendar-date-2026-04-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にせんにじゅうろくねんしがつじゅうよっか", 591, "二千二十六年四月十四日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745732L, null, "calendar-date-2024-12-24", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にせんにじゅうよねんじゅうにがつにじゅうよっか", 592, "二千二十四年十二月二十四日", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745740L, null, "calendar-ask-weekday", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "きょうはなんようびですか", 600, "今日は何曜日ですか", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745741L, null, "calendar-ask-date", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "きょうはなんがつなんにちですか", 601, "今日は何月何日ですか", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745742L, null, "calendar-ask-birthday", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "たんじょうびはいつですか", 602, "誕生日はいつですか", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939954L, null, "calendar-month-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 510, "Januar", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939955L, null, "calendar-month-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 511, "Februar", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939956L, null, "calendar-month-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 512, "März", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939957L, null, "calendar-month-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 513, "April", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939958L, null, "calendar-month-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 514, "Mai", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939959L, null, "calendar-month-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 515, "Juni", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939960L, null, "calendar-month-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 516, "Juli", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939961L, null, "calendar-month-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 517, "August", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939962L, null, "calendar-month-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 518, "September", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939963L, null, "calendar-month-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 519, "Oktober", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939964L, null, "calendar-month-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 520, "November", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939965L, null, "calendar-month-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 521, "Dezember", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939974L, null, "calendar-day-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 530, "der erste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939975L, null, "calendar-day-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 531, "der zweite", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939976L, null, "calendar-day-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 532, "der dritte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939977L, null, "calendar-day-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 533, "der vierte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939978L, null, "calendar-day-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 534, "der fünfte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939979L, null, "calendar-day-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 535, "der sechste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939980L, null, "calendar-day-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 536, "der siebte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939981L, null, "calendar-day-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 537, "der achte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939982L, null, "calendar-day-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 538, "der neunte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939983L, null, "calendar-day-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 539, "der zehnte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939984L, null, "calendar-day-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 540, "der elfte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939985L, null, "calendar-day-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 541, "der zwölfte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939986L, null, "calendar-day-13", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 542, "der dreizehnte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939987L, null, "calendar-day-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 543, "der vierzehnte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939988L, null, "calendar-day-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 544, "der fünfzehnte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939989L, null, "calendar-day-16", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 545, "der sechzehnte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939990L, null, "calendar-day-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 546, "der siebzehnte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939991L, null, "calendar-day-18", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 547, "der achtzehnte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939992L, null, "calendar-day-19", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 548, "der neunzehnte", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939993L, null, "calendar-day-20", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 549, "der zwanzigste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939994L, null, "calendar-day-21", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 550, "der einundzwanzigste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939995L, null, "calendar-day-22", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 551, "der zweiundzwanzigste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939996L, null, "calendar-day-23", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 552, "der dreiundzwanzigste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939997L, null, "calendar-day-24", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 553, "der vierundzwanzigste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939998L, null, "calendar-day-25", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 554, "der fünfundzwanzigste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939999L, null, "calendar-day-26", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 555, "der sechsundzwanzigste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940000L, null, "calendar-day-27", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 556, "der siebenundzwanzigste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940001L, null, "calendar-day-28", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 557, "der achtundzwanzigste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940002L, null, "calendar-day-29", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 558, "der neunundzwanzigste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940003L, null, "calendar-day-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 559, "der dreißigste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940004L, null, "calendar-day-31", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 560, "der einunddreißigste", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940017L, null, "calendar-day-after-tomorrow", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 573, "übermorgen", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940018L, null, "calendar-day-before-yesterday", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 574, "vorgestern", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940019L, null, "calendar-this-week", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 575, "diese Woche", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940020L, null, "calendar-next-week", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 576, "nächste Woche", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940024L, null, "calendar-year-1990", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 580, "neunzehnhundertneunzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940025L, null, "calendar-year-1999", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 581, "neunzehnhundertneunundneunzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940027L, null, "calendar-year-2004", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 583, "zweitausendvier", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940028L, null, "calendar-year-2024", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 584, "zweitausendvierundzwanzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940029L, null, "calendar-year-2026", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 585, "zweitausendsechsundzwanzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940034L, null, "calendar-date-2000-01-01", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 590, "der erste Januar zweitausend", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940035L, null, "calendar-date-2026-04-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 591, "der vierzehnte April zweitausendsechsundzwanzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940036L, null, "calendar-date-2024-12-24", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 592, "der vierundzwanzigste Dezember zweitausendvierundzwanzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940044L, null, "calendar-ask-weekday", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 600, "Welcher Wochentag ist heute?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940045L, null, "calendar-ask-date", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 601, "Welches Datum ist heute?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105940046L, null, "calendar-ask-birthday", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 602, "Wann hast du Geburtstag?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134248L, null, "clock-time-hour-0", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "れいじ", 700, "零時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134249L, null, "clock-time-hour-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "いちじ", 701, "一時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134250L, null, "clock-time-hour-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじ", 702, "二時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134251L, null, "clock-time-hour-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじ", 703, "三時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134252L, null, "clock-time-hour-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よじ", 704, "四時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134253L, null, "clock-time-hour-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごじ", 705, "五時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134254L, null, "clock-time-hour-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ろくじ", 706, "六時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134255L, null, "clock-time-hour-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "しちじ", 707, "七時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134256L, null, "clock-time-hour-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "はちじ", 708, "八時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134257L, null, "clock-time-hour-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "くじ", 709, "九時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134258L, null, "clock-time-hour-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうじ", 710, "十時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134259L, null, "clock-time-hour-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅういちじ", 711, "十一時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134260L, null, "clock-time-hour-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうにじ", 712, "十二時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134261L, null, "clock-time-hour-13", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうさんじ", 713, "十三時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134262L, null, "clock-time-hour-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうよじ", 714, "十四時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134263L, null, "clock-time-hour-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうごじ", 715, "十五時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134264L, null, "clock-time-hour-16", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうろくじ", 716, "十六時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134265L, null, "clock-time-hour-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうしちじ", 717, "十七時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134266L, null, "clock-time-hour-18", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうはちじ", 718, "十八時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134267L, null, "clock-time-hour-19", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうくじ", 719, "十九時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134268L, null, "clock-time-hour-20", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうじ", 720, "二十時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134269L, null, "clock-time-hour-21", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅういちじ", 721, "二十一時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134270L, null, "clock-time-hour-22", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうにじ", 722, "二十二時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134271L, null, "clock-time-hour-23", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうさんじ", 723, "二十三時", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134278L, null, "clock-time-minute-0", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "れいふん", 730, "零分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134279L, null, "clock-time-minute-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "いっぷん", 731, "一分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134280L, null, "clock-time-minute-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にふん", 732, "二分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134281L, null, "clock-time-minute-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんぷん", 733, "三分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134282L, null, "clock-time-minute-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんぷん", 734, "四分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134283L, null, "clock-time-minute-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごふん", 735, "五分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134284L, null, "clock-time-minute-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ろっぷん", 736, "六分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134285L, null, "clock-time-minute-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ななふん", 737, "七分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134286L, null, "clock-time-minute-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "はっぷん", 738, "八分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134287L, null, "clock-time-minute-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "きゅうふん", 739, "九分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134288L, null, "clock-time-minute-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅっぷん", 740, "十分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134289L, null, "clock-time-minute-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅういっぷん", 741, "十一分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134290L, null, "clock-time-minute-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうにふん", 742, "十二分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134291L, null, "clock-time-minute-13", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうさんぷん", 743, "十三分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134292L, null, "clock-time-minute-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうよんぷん", 744, "十四分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134293L, null, "clock-time-minute-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうごふん", 745, "十五分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134294L, null, "clock-time-minute-16", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうろっぷん", 746, "十六分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134295L, null, "clock-time-minute-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうななふん", 747, "十七分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134296L, null, "clock-time-minute-18", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうはっぷん", 748, "十八分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134297L, null, "clock-time-minute-19", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうきゅうふん", 749, "十九分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134298L, null, "clock-time-minute-20", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅっぷん", 750, "二十分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134299L, null, "clock-time-minute-21", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅういっぷん", 751, "二十一分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134300L, null, "clock-time-minute-22", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうにふん", 752, "二十二分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134301L, null, "clock-time-minute-23", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうさんぷん", 753, "二十三分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134302L, null, "clock-time-minute-24", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうよんぷん", 754, "二十四分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134303L, null, "clock-time-minute-25", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうごふん", 755, "二十五分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134304L, null, "clock-time-minute-26", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうろっぷん", 756, "二十六分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134305L, null, "clock-time-minute-27", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうななふん", 757, "二十七分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134306L, null, "clock-time-minute-28", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうはっぷん", 758, "二十八分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134307L, null, "clock-time-minute-29", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうきゅうふん", 759, "二十九分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134308L, null, "clock-time-minute-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじゅっぷん", 760, "三十分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134309L, null, "clock-time-minute-31", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじゅういっぷん", 761, "三十一分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134310L, null, "clock-time-minute-32", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじゅうにふん", 762, "三十二分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134311L, null, "clock-time-minute-33", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじゅうさんぷん", 763, "三十三分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134312L, null, "clock-time-minute-34", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじゅうよんぷん", 764, "三十四分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134313L, null, "clock-time-minute-35", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじゅうごふん", 765, "三十五分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134314L, null, "clock-time-minute-36", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじゅうろっぷん", 766, "三十六分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134315L, null, "clock-time-minute-37", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじゅうななふん", 767, "三十七分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134316L, null, "clock-time-minute-38", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじゅうはっぷん", 768, "三十八分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134317L, null, "clock-time-minute-39", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "さんじゅうきゅうふん", 769, "三十九分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134318L, null, "clock-time-minute-40", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんじゅっぷん", 770, "四十分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134319L, null, "clock-time-minute-41", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんじゅういっぷん", 771, "四十一分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134320L, null, "clock-time-minute-42", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんじゅうにふん", 772, "四十二分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134321L, null, "clock-time-minute-43", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんじゅうさんぷん", 773, "四十三分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134322L, null, "clock-time-minute-44", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんじゅうよんぷん", 774, "四十四分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134323L, null, "clock-time-minute-45", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんじゅうごふん", 775, "四十五分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134324L, null, "clock-time-minute-46", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんじゅうろっぷん", 776, "四十六分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134325L, null, "clock-time-minute-47", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんじゅうななふん", 777, "四十七分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134326L, null, "clock-time-minute-48", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんじゅうはっぷん", 778, "四十八分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134327L, null, "clock-time-minute-49", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よんじゅうきゅうふん", 779, "四十九分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134328L, null, "clock-time-minute-50", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごじゅっぷん", 780, "五十分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134329L, null, "clock-time-minute-51", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごじゅういっぷん", 781, "五十一分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134330L, null, "clock-time-minute-52", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごじゅうにふん", 782, "五十二分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134331L, null, "clock-time-minute-53", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごじゅうさんぷん", 783, "五十三分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134332L, null, "clock-time-minute-54", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごじゅうよんぷん", 784, "五十四分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134333L, null, "clock-time-minute-55", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごじゅうごふん", 785, "五十五分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134334L, null, "clock-time-minute-56", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごじゅうろっぷん", 786, "五十六分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134335L, null, "clock-time-minute-57", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごじゅうななふん", 787, "五十七分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134336L, null, "clock-time-minute-58", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごじゅうはっぷん", 788, "五十八分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134337L, null, "clock-time-minute-59", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごじゅうきゅうふん", 789, "五十九分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134348L, null, "clock-time-time-01-05", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "いちじごふん", 800, "一時五分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134349L, null, "clock-time-time-04-09", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "よじきゅうふん", 801, "四時九分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134350L, null, "clock-time-time-07-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "しちじはん", 802, "七時半", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134351L, null, "clock-time-time-09-45", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "くじよんじゅうごふん", 803, "九時四十五分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134352L, null, "clock-time-time-10-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうじじゅうごふん", 804, "十時十五分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134353L, null, "clock-time-time-13-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうさんじじゅうななふん", 805, "十三時十七分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134354L, null, "clock-time-time-14-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "じゅうよじさんじゅっぷん", 806, "十四時三十分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134355L, null, "clock-time-time-23-59", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "にじゅうさんじごじゅうきゅうふん", 807, "二十三時五十九分", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134358L, null, "clock-time-ask-time", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "いまなんじですか", 810, "今何時ですか", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134359L, null, "clock-time-ask-start", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "なんじにはじまりますか", 811, "何時に始まりますか", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134360L, null, "clock-time-ask-end", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "なんじにおわりますか", 812, "何時に終わりますか", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134361L, null, "clock-time-from-to", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "くじからじゅうしちじまで", 813, "九時から十七時まで", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134368L, null, "clock-time-am", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごぜん", 820, "午前", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110134369L, null, "clock-time-pm", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640068190208L, "ごご", 821, "午後", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328552L, null, "clock-time-hour-0", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 700, "null Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328553L, null, "clock-time-hour-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 701, "ein Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328554L, null, "clock-time-hour-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 702, "zwei Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328555L, null, "clock-time-hour-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 703, "drei Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328556L, null, "clock-time-hour-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 704, "vier Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328557L, null, "clock-time-hour-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 705, "fünf Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328558L, null, "clock-time-hour-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 706, "sechs Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328559L, null, "clock-time-hour-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 707, "sieben Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328560L, null, "clock-time-hour-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 708, "acht Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328561L, null, "clock-time-hour-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 709, "neun Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328562L, null, "clock-time-hour-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 710, "zehn Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328563L, null, "clock-time-hour-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 711, "elf Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328564L, null, "clock-time-hour-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 712, "zwölf Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328565L, null, "clock-time-hour-13", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 713, "dreizehn Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328566L, null, "clock-time-hour-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 714, "vierzehn Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328567L, null, "clock-time-hour-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 715, "fünfzehn Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328568L, null, "clock-time-hour-16", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 716, "sechzehn Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328569L, null, "clock-time-hour-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 717, "siebzehn Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328570L, null, "clock-time-hour-18", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 718, "achtzehn Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328571L, null, "clock-time-hour-19", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 719, "neunzehn Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328572L, null, "clock-time-hour-20", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 720, "zwanzig Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328573L, null, "clock-time-hour-21", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 721, "einundzwanzig Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328574L, null, "clock-time-hour-22", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 722, "zweiundzwanzig Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328575L, null, "clock-time-hour-23", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 723, "dreiundzwanzig Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328608L, null, "clock-time-minute-26", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 756, "sechsundzwanzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328609L, null, "clock-time-minute-27", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 757, "siebenundzwanzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328610L, null, "clock-time-minute-28", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 758, "achtundzwanzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328611L, null, "clock-time-minute-29", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 759, "neunundzwanzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328613L, null, "clock-time-minute-31", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 761, "einunddreißig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328614L, null, "clock-time-minute-32", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 762, "zweiunddreißig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328615L, null, "clock-time-minute-33", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 763, "dreiunddreißig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328616L, null, "clock-time-minute-34", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 764, "vierunddreißig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328617L, null, "clock-time-minute-35", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 765, "fünfunddreißig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328618L, null, "clock-time-minute-36", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 766, "sechsunddreißig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328619L, null, "clock-time-minute-37", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 767, "siebenunddreißig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328620L, null, "clock-time-minute-38", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 768, "achtunddreißig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328621L, null, "clock-time-minute-39", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 769, "neununddreißig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328623L, null, "clock-time-minute-41", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 771, "einundvierzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328624L, null, "clock-time-minute-42", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 772, "zweiundvierzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328625L, null, "clock-time-minute-43", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 773, "dreiundvierzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328626L, null, "clock-time-minute-44", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 774, "vierundvierzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328627L, null, "clock-time-minute-45", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 775, "fünfundvierzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328628L, null, "clock-time-minute-46", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 776, "sechsundvierzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328629L, null, "clock-time-minute-47", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 777, "siebenundvierzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328630L, null, "clock-time-minute-48", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 778, "achtundvierzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328631L, null, "clock-time-minute-49", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 779, "neunundvierzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328633L, null, "clock-time-minute-51", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 781, "einundfünfzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328634L, null, "clock-time-minute-52", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 782, "zweiundfünfzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328635L, null, "clock-time-minute-53", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 783, "dreiundfünfzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328636L, null, "clock-time-minute-54", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 784, "vierundfünfzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328637L, null, "clock-time-minute-55", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 785, "fünfundfünfzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328638L, null, "clock-time-minute-56", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 786, "sechsundfünfzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328639L, null, "clock-time-minute-57", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 787, "siebenundfünfzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328640L, null, "clock-time-minute-58", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 788, "achtundfünfzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328641L, null, "clock-time-minute-59", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 789, "neunundfünfzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328652L, null, "clock-time-time-01-05", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 800, "ein Uhr fünf", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328653L, null, "clock-time-time-04-09", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 801, "vier Uhr neun", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328654L, null, "clock-time-time-07-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 802, "sieben Uhr dreißig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328655L, null, "clock-time-time-09-45", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 803, "neun Uhr fünfundvierzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328656L, null, "clock-time-time-10-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 804, "zehn Uhr fünfzehn", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328657L, null, "clock-time-time-13-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 805, "dreizehn Uhr siebzehn", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328658L, null, "clock-time-time-14-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 806, "vierzehn Uhr dreißig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328659L, null, "clock-time-time-23-59", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 807, "dreiundzwanzig Uhr neunundfünfzig", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328662L, null, "clock-time-ask-time", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 810, "Wie spät ist es?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328663L, null, "clock-time-ask-start", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 811, "Um wie viel Uhr beginnt es?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328664L, null, "clock-time-ask-end", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 812, "Um wie viel Uhr endet es?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328665L, null, "clock-time-from-to", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 813, "von neun bis siebzehn Uhr", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328672L, null, "clock-time-morning", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 820, "vormittags", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114328673L, null, "clock-time-afternoon", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), true, 1563703640076578816L, null, 821, "nachmittags", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L }
                });

            migrationBuilder.InsertData(
                table: "learning_topic_items",
                columns: new[] { "id", "accepted_answers", "created_at", "display_text", "learning_topic_id", "sort_order", "updated_at", "version", "vocabulary_entry_id" },
                values: new object[,]
                {
                    { 1563703640101744740L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ hai · Monday", 1563703640101744640L, 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385541L },
                    { 1563703640101744741L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ ba · Tuesday", 1563703640101744640L, 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385542L },
                    { 1563703640101744742L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ tư · Wednesday", 1563703640101744640L, 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385543L },
                    { 1563703640101744743L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ năm · Thursday", 1563703640101744640L, 3, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385544L },
                    { 1563703640101744744L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ sáu · Friday", 1563703640101744640L, 4, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385545L },
                    { 1563703640101744745L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ bảy · Saturday", 1563703640101744640L, 5, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385546L },
                    { 1563703640101744746L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Chủ nhật · Sunday", 1563703640101744640L, 6, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385547L },
                    { 1563703640101744750L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 1 · January", 1563703640101744640L, 10, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745650L },
                    { 1563703640101744751L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 2 · February", 1563703640101744640L, 11, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745651L },
                    { 1563703640101744752L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 3 · March", 1563703640101744640L, 12, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745652L },
                    { 1563703640101744753L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 4 · April", 1563703640101744640L, 13, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745653L },
                    { 1563703640101744754L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 5 · May", 1563703640101744640L, 14, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745654L },
                    { 1563703640101744755L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 6 · June", 1563703640101744640L, 15, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745655L },
                    { 1563703640101744756L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 7 · July", 1563703640101744640L, 16, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745656L },
                    { 1563703640101744757L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 8 · August", 1563703640101744640L, 17, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745657L },
                    { 1563703640101744758L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 9 · September", 1563703640101744640L, 18, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745658L },
                    { 1563703640101744759L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 10 · October", 1563703640101744640L, 19, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745659L },
                    { 1563703640101744760L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 11 · November", 1563703640101744640L, 20, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745660L },
                    { 1563703640101744761L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 12 · December", 1563703640101744640L, 21, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745661L },
                    { 1563703640101744770L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 1 trong tháng · Day 1", 1563703640101744640L, 30, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745670L },
                    { 1563703640101744771L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 2 trong tháng · Day 2", 1563703640101744640L, 31, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745671L },
                    { 1563703640101744772L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 3 trong tháng · Day 3", 1563703640101744640L, 32, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745672L },
                    { 1563703640101744773L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 4 trong tháng · Day 4", 1563703640101744640L, 33, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745673L },
                    { 1563703640101744774L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 5 trong tháng · Day 5", 1563703640101744640L, 34, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745674L },
                    { 1563703640101744775L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 6 trong tháng · Day 6", 1563703640101744640L, 35, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745675L },
                    { 1563703640101744776L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 7 trong tháng · Day 7", 1563703640101744640L, 36, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745676L },
                    { 1563703640101744777L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 8 trong tháng · Day 8", 1563703640101744640L, 37, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745677L },
                    { 1563703640101744778L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 9 trong tháng · Day 9", 1563703640101744640L, 38, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745678L },
                    { 1563703640101744779L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 10 trong tháng · Day 10", 1563703640101744640L, 39, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745679L },
                    { 1563703640101744780L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 11 trong tháng · Day 11", 1563703640101744640L, 40, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745680L },
                    { 1563703640101744781L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 12 trong tháng · Day 12", 1563703640101744640L, 41, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745681L },
                    { 1563703640101744782L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 13 trong tháng · Day 13", 1563703640101744640L, 42, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745682L },
                    { 1563703640101744783L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 14 trong tháng · Day 14", 1563703640101744640L, 43, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745683L },
                    { 1563703640101744784L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 15 trong tháng · Day 15", 1563703640101744640L, 44, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745684L },
                    { 1563703640101744785L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 16 trong tháng · Day 16", 1563703640101744640L, 45, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745685L },
                    { 1563703640101744786L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 17 trong tháng · Day 17", 1563703640101744640L, 46, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745686L },
                    { 1563703640101744787L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 18 trong tháng · Day 18", 1563703640101744640L, 47, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745687L },
                    { 1563703640101744788L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 19 trong tháng · Day 19", 1563703640101744640L, 48, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745688L },
                    { 1563703640101744789L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 20 trong tháng · Day 20", 1563703640101744640L, 49, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745689L },
                    { 1563703640101744790L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 21 trong tháng · Day 21", 1563703640101744640L, 50, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745690L },
                    { 1563703640101744791L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 22 trong tháng · Day 22", 1563703640101744640L, 51, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745691L },
                    { 1563703640101744792L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 23 trong tháng · Day 23", 1563703640101744640L, 52, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745692L },
                    { 1563703640101744793L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 24 trong tháng · Day 24", 1563703640101744640L, 53, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745693L },
                    { 1563703640101744794L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 25 trong tháng · Day 25", 1563703640101744640L, 54, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745694L },
                    { 1563703640101744795L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 26 trong tháng · Day 26", 1563703640101744640L, 55, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745695L },
                    { 1563703640101744796L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 27 trong tháng · Day 27", 1563703640101744640L, 56, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745696L },
                    { 1563703640101744797L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 28 trong tháng · Day 28", 1563703640101744640L, 57, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745697L },
                    { 1563703640101744798L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 29 trong tháng · Day 29", 1563703640101744640L, 58, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745698L },
                    { 1563703640101744799L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 30 trong tháng · Day 30", 1563703640101744640L, 59, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745699L },
                    { 1563703640101744800L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 31 trong tháng · Day 31", 1563703640101744640L, 60, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745700L },
                    { 1563703640101744810L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Hôm nay · Today", 1563703640101744640L, 70, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640068192230L },
                    { 1563703640101744811L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày mai · Tomorrow", 1563703640101744640L, 71, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640068192231L },
                    { 1563703640101744812L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Hôm qua · Yesterday", 1563703640101744640L, 72, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640068192232L },
                    { 1563703640101744813L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày kia · The day after tomorrow", 1563703640101744640L, 73, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745713L },
                    { 1563703640101744814L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Hôm kia · The day before yesterday", 1563703640101744640L, 74, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745714L },
                    { 1563703640101744815L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tuần này · This week", 1563703640101744640L, 75, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385552L },
                    { 1563703640101744816L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tuần sau · Next week", 1563703640101744640L, 76, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640072385553L },
                    { 1563703640101744820L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Năm 1990 · Year 1990", 1563703640101744640L, 80, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745720L },
                    { 1563703640101744821L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Năm 1999 · Year 1999", 1563703640101744640L, 81, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745721L },
                    { 1563703640101744822L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Năm 2000 · Year 2000", 1563703640101744640L, 82, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745722L },
                    { 1563703640101744823L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Năm 2004 · Year 2004", 1563703640101744640L, 83, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745723L },
                    { 1563703640101744824L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Năm 2024 · Year 2024", 1563703640101744640L, 84, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745724L },
                    { 1563703640101744825L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Năm 2026 · Year 2026", 1563703640101744640L, 85, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745725L },
                    { 1563703640101744830L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "2000-01-01 · Ngày đầy đủ / Full date", 1563703640101744640L, 90, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745730L },
                    { 1563703640101744831L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "2026-04-14 · Ngày đầy đủ / Full date", 1563703640101744640L, 91, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745731L },
                    { 1563703640101744832L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "2024-12-24 · Ngày đầy đủ / Full date", 1563703640101744640L, 92, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745732L },
                    { 1563703640101744840L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Hôm nay là thứ mấy? · What day of the week is it today?", 1563703640101744640L, 100, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745740L },
                    { 1563703640101744841L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Hôm nay là ngày mấy? · What is the date today?", 1563703640101744640L, 101, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745741L },
                    { 1563703640101744842L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Sinh nhật bạn ngày nào? · When is your birthday?", 1563703640101744640L, 102, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745742L },
                    { 1563703640105939044L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ hai · Monday", 1563703640105938944L, 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579855L },
                    { 1563703640105939045L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ ba · Tuesday", 1563703640105938944L, 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579856L },
                    { 1563703640105939046L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ tư · Wednesday", 1563703640105938944L, 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579857L },
                    { 1563703640105939047L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ năm · Thursday", 1563703640105938944L, 3, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579858L },
                    { 1563703640105939048L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ sáu · Friday", 1563703640105938944L, 4, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579859L },
                    { 1563703640105939049L, new[] { "Sonnabend" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ bảy · Saturday", 1563703640105938944L, 5, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579860L },
                    { 1563703640105939050L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Chủ nhật · Sunday", 1563703640105938944L, 6, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579861L },
                    { 1563703640105939054L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 1 · January", 1563703640105938944L, 10, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939954L },
                    { 1563703640105939055L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 2 · February", 1563703640105938944L, 11, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939955L },
                    { 1563703640105939056L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 3 · March", 1563703640105938944L, 12, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939956L },
                    { 1563703640105939057L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 4 · April", 1563703640105938944L, 13, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939957L },
                    { 1563703640105939058L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 5 · May", 1563703640105938944L, 14, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939958L },
                    { 1563703640105939059L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 6 · June", 1563703640105938944L, 15, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939959L },
                    { 1563703640105939060L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 7 · July", 1563703640105938944L, 16, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939960L },
                    { 1563703640105939061L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 8 · August", 1563703640105938944L, 17, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939961L },
                    { 1563703640105939062L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 9 · September", 1563703640105938944L, 18, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939962L },
                    { 1563703640105939063L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 10 · October", 1563703640105938944L, 19, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939963L },
                    { 1563703640105939064L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 11 · November", 1563703640105938944L, 20, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939964L },
                    { 1563703640105939065L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tháng 12 · December", 1563703640105938944L, 21, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939965L },
                    { 1563703640105939074L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 1 · Heute ist der …", 1563703640105938944L, 30, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939974L },
                    { 1563703640105939075L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 2 · Heute ist der …", 1563703640105938944L, 31, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939975L },
                    { 1563703640105939076L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 3 · Heute ist der …", 1563703640105938944L, 32, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939976L },
                    { 1563703640105939077L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 4 · Heute ist der …", 1563703640105938944L, 33, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939977L },
                    { 1563703640105939078L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 5 · Heute ist der …", 1563703640105938944L, 34, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939978L },
                    { 1563703640105939079L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 6 · Heute ist der …", 1563703640105938944L, 35, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939979L },
                    { 1563703640105939080L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 7 · Heute ist der …", 1563703640105938944L, 36, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939980L },
                    { 1563703640105939081L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 8 · Heute ist der …", 1563703640105938944L, 37, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939981L },
                    { 1563703640105939082L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 9 · Heute ist der …", 1563703640105938944L, 38, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939982L },
                    { 1563703640105939083L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 10 · Heute ist der …", 1563703640105938944L, 39, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939983L },
                    { 1563703640105939084L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 11 · Heute ist der …", 1563703640105938944L, 40, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939984L },
                    { 1563703640105939085L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 12 · Heute ist der …", 1563703640105938944L, 41, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939985L },
                    { 1563703640105939086L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 13 · Heute ist der …", 1563703640105938944L, 42, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939986L },
                    { 1563703640105939087L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 14 · Heute ist der …", 1563703640105938944L, 43, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939987L },
                    { 1563703640105939088L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 15 · Heute ist der …", 1563703640105938944L, 44, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939988L },
                    { 1563703640105939089L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 16 · Heute ist der …", 1563703640105938944L, 45, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939989L },
                    { 1563703640105939090L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 17 · Heute ist der …", 1563703640105938944L, 46, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939990L },
                    { 1563703640105939091L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 18 · Heute ist der …", 1563703640105938944L, 47, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939991L },
                    { 1563703640105939092L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 19 · Heute ist der …", 1563703640105938944L, 48, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939992L },
                    { 1563703640105939093L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 20 · Heute ist der …", 1563703640105938944L, 49, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939993L },
                    { 1563703640105939094L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 21 · Heute ist der …", 1563703640105938944L, 50, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939994L },
                    { 1563703640105939095L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 22 · Heute ist der …", 1563703640105938944L, 51, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939995L },
                    { 1563703640105939096L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 23 · Heute ist der …", 1563703640105938944L, 52, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939996L },
                    { 1563703640105939097L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 24 · Heute ist der …", 1563703640105938944L, 53, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939997L },
                    { 1563703640105939098L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 25 · Heute ist der …", 1563703640105938944L, 54, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939998L },
                    { 1563703640105939099L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 26 · Heute ist der …", 1563703640105938944L, 55, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939999L },
                    { 1563703640105939100L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 27 · Heute ist der …", 1563703640105938944L, 56, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940000L },
                    { 1563703640105939101L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 28 · Heute ist der …", 1563703640105938944L, 57, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940001L },
                    { 1563703640105939102L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 29 · Heute ist der …", 1563703640105938944L, 58, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940002L },
                    { 1563703640105939103L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 30 · Heute ist der …", 1563703640105938944L, 59, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940003L },
                    { 1563703640105939104L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày 31 · Heute ist der …", 1563703640105938944L, 60, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940004L },
                    { 1563703640105939114L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Hôm nay · Today", 1563703640105938944L, 70, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579862L },
                    { 1563703640105939115L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày mai · Tomorrow", 1563703640105938944L, 71, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579863L },
                    { 1563703640105939116L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Hôm qua · Yesterday", 1563703640105938944L, 72, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579864L },
                    { 1563703640105939117L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày kia · The day after tomorrow", 1563703640105938944L, 73, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940017L },
                    { 1563703640105939118L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Hôm kia · The day before yesterday", 1563703640105938944L, 74, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940018L },
                    { 1563703640105939119L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tuần này · This week", 1563703640105938944L, 75, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940019L },
                    { 1563703640105939120L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tuần sau · Next week", 1563703640105938944L, 76, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940020L },
                    { 1563703640105939124L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Năm 1990 · Year 1990", 1563703640105938944L, 80, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940024L },
                    { 1563703640105939125L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Năm 1999 · Year 1999", 1563703640105938944L, 81, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940025L },
                    { 1563703640105939126L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Năm 2000 · Year 2000", 1563703640105938944L, 82, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551382L },
                    { 1563703640105939127L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Năm 2004 · Year 2004", 1563703640105938944L, 83, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940027L },
                    { 1563703640105939128L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Năm 2024 · Year 2024", 1563703640105938944L, 84, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940028L },
                    { 1563703640105939129L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Năm 2026 · Year 2026", 1563703640105938944L, 85, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940029L },
                    { 1563703640105939134L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "2000-01-01 · Heute ist …", 1563703640105938944L, 90, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940034L },
                    { 1563703640105939135L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "2026-04-14 · Heute ist …", 1563703640105938944L, 91, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940035L },
                    { 1563703640105939136L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "2024-12-24 · Heute ist …", 1563703640105938944L, 92, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940036L },
                    { 1563703640105939144L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Hôm nay là thứ mấy? · What day of the week is it today?", 1563703640105938944L, 100, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940044L },
                    { 1563703640105939145L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Hôm nay là ngày mấy? · What is the date today?", 1563703640105938944L, 101, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940045L },
                    { 1563703640105939146L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Sinh nhật bạn ngày nào? · When is your birthday?", 1563703640105938944L, 102, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940046L },
                    { 1563703640110133348L, new[] { "ぜろじ", "ゼロじ" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "00:00", 1563703640110133248L, 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134248L },
                    { 1563703640110133349L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "01:00", 1563703640110133248L, 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134249L },
                    { 1563703640110133350L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "02:00", 1563703640110133248L, 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134250L },
                    { 1563703640110133351L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "03:00", 1563703640110133248L, 3, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134251L },
                    { 1563703640110133352L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "04:00", 1563703640110133248L, 4, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134252L },
                    { 1563703640110133353L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "05:00", 1563703640110133248L, 5, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134253L },
                    { 1563703640110133354L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "06:00", 1563703640110133248L, 6, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134254L },
                    { 1563703640110133355L, new[] { "ななじ" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "07:00", 1563703640110133248L, 7, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134255L },
                    { 1563703640110133356L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "08:00", 1563703640110133248L, 8, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134256L },
                    { 1563703640110133357L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "09:00", 1563703640110133248L, 9, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134257L },
                    { 1563703640110133358L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "10:00", 1563703640110133248L, 10, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134258L },
                    { 1563703640110133359L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "11:00", 1563703640110133248L, 11, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134259L },
                    { 1563703640110133360L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "12:00", 1563703640110133248L, 12, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134260L },
                    { 1563703640110133361L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "13:00", 1563703640110133248L, 13, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134261L },
                    { 1563703640110133362L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "14:00", 1563703640110133248L, 14, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134262L },
                    { 1563703640110133363L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "15:00", 1563703640110133248L, 15, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134263L },
                    { 1563703640110133364L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "16:00", 1563703640110133248L, 16, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134264L },
                    { 1563703640110133365L, new[] { "じゅうななじ" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "17:00", 1563703640110133248L, 17, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134265L },
                    { 1563703640110133366L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "18:00", 1563703640110133248L, 18, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134266L },
                    { 1563703640110133367L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "19:00", 1563703640110133248L, 19, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134267L },
                    { 1563703640110133368L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "20:00", 1563703640110133248L, 20, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134268L },
                    { 1563703640110133369L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "21:00", 1563703640110133248L, 21, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134269L },
                    { 1563703640110133370L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "22:00", 1563703640110133248L, 22, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134270L },
                    { 1563703640110133371L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "23:00", 1563703640110133248L, 23, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134271L },
                    { 1563703640110133378L, new[] { "ぜろふん", "ゼロふん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 00 · Minute 00", 1563703640110133248L, 30, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134278L },
                    { 1563703640110133379L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 01 · Minute 01", 1563703640110133248L, 31, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134279L },
                    { 1563703640110133380L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 02 · Minute 02", 1563703640110133248L, 32, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134280L },
                    { 1563703640110133381L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 03 · Minute 03", 1563703640110133248L, 33, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134281L },
                    { 1563703640110133382L, new[] { "よんふん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 04 · Minute 04", 1563703640110133248L, 34, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134282L },
                    { 1563703640110133383L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 05 · Minute 05", 1563703640110133248L, 35, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134283L },
                    { 1563703640110133384L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 06 · Minute 06", 1563703640110133248L, 36, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134284L },
                    { 1563703640110133385L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 07 · Minute 07", 1563703640110133248L, 37, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134285L },
                    { 1563703640110133386L, new[] { "はちふん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 08 · Minute 08", 1563703640110133248L, 38, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134286L },
                    { 1563703640110133387L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 09 · Minute 09", 1563703640110133248L, 39, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134287L },
                    { 1563703640110133388L, new[] { "じっぷん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 10 · Minute 10", 1563703640110133248L, 40, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134288L },
                    { 1563703640110133389L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 11 · Minute 11", 1563703640110133248L, 41, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134289L },
                    { 1563703640110133390L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 12 · Minute 12", 1563703640110133248L, 42, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134290L },
                    { 1563703640110133391L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 13 · Minute 13", 1563703640110133248L, 43, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134291L },
                    { 1563703640110133392L, new[] { "じゅうよんふん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 14 · Minute 14", 1563703640110133248L, 44, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134292L },
                    { 1563703640110133393L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 15 · Minute 15", 1563703640110133248L, 45, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134293L },
                    { 1563703640110133394L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 16 · Minute 16", 1563703640110133248L, 46, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134294L },
                    { 1563703640110133395L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 17 · Minute 17", 1563703640110133248L, 47, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134295L },
                    { 1563703640110133396L, new[] { "じゅうはちふん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 18 · Minute 18", 1563703640110133248L, 48, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134296L },
                    { 1563703640110133397L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 19 · Minute 19", 1563703640110133248L, 49, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134297L },
                    { 1563703640110133398L, new[] { "にじっぷん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 20 · Minute 20", 1563703640110133248L, 50, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134298L },
                    { 1563703640110133399L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 21 · Minute 21", 1563703640110133248L, 51, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134299L },
                    { 1563703640110133400L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 22 · Minute 22", 1563703640110133248L, 52, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134300L },
                    { 1563703640110133401L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 23 · Minute 23", 1563703640110133248L, 53, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134301L },
                    { 1563703640110133402L, new[] { "にじゅうよんふん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 24 · Minute 24", 1563703640110133248L, 54, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134302L },
                    { 1563703640110133403L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 25 · Minute 25", 1563703640110133248L, 55, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134303L },
                    { 1563703640110133404L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 26 · Minute 26", 1563703640110133248L, 56, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134304L },
                    { 1563703640110133405L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 27 · Minute 27", 1563703640110133248L, 57, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134305L },
                    { 1563703640110133406L, new[] { "にじゅうはちふん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 28 · Minute 28", 1563703640110133248L, 58, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134306L },
                    { 1563703640110133407L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 29 · Minute 29", 1563703640110133248L, 59, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134307L },
                    { 1563703640110133408L, new[] { "さんじっぷん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 30 · Minute 30", 1563703640110133248L, 60, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134308L },
                    { 1563703640110133409L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 31 · Minute 31", 1563703640110133248L, 61, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134309L },
                    { 1563703640110133410L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 32 · Minute 32", 1563703640110133248L, 62, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134310L },
                    { 1563703640110133411L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 33 · Minute 33", 1563703640110133248L, 63, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134311L },
                    { 1563703640110133412L, new[] { "さんじゅうよんふん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 34 · Minute 34", 1563703640110133248L, 64, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134312L },
                    { 1563703640110133413L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 35 · Minute 35", 1563703640110133248L, 65, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134313L },
                    { 1563703640110133414L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 36 · Minute 36", 1563703640110133248L, 66, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134314L },
                    { 1563703640110133415L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 37 · Minute 37", 1563703640110133248L, 67, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134315L },
                    { 1563703640110133416L, new[] { "さんじゅうはちふん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 38 · Minute 38", 1563703640110133248L, 68, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134316L },
                    { 1563703640110133417L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 39 · Minute 39", 1563703640110133248L, 69, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134317L },
                    { 1563703640110133418L, new[] { "よんじっぷん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 40 · Minute 40", 1563703640110133248L, 70, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134318L },
                    { 1563703640110133419L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 41 · Minute 41", 1563703640110133248L, 71, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134319L },
                    { 1563703640110133420L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 42 · Minute 42", 1563703640110133248L, 72, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134320L },
                    { 1563703640110133421L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 43 · Minute 43", 1563703640110133248L, 73, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134321L },
                    { 1563703640110133422L, new[] { "よんじゅうよんふん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 44 · Minute 44", 1563703640110133248L, 74, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134322L },
                    { 1563703640110133423L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 45 · Minute 45", 1563703640110133248L, 75, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134323L },
                    { 1563703640110133424L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 46 · Minute 46", 1563703640110133248L, 76, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134324L },
                    { 1563703640110133425L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 47 · Minute 47", 1563703640110133248L, 77, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134325L },
                    { 1563703640110133426L, new[] { "よんじゅうはちふん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 48 · Minute 48", 1563703640110133248L, 78, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134326L },
                    { 1563703640110133427L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 49 · Minute 49", 1563703640110133248L, 79, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134327L },
                    { 1563703640110133428L, new[] { "ごじっぷん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 50 · Minute 50", 1563703640110133248L, 80, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134328L },
                    { 1563703640110133429L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 51 · Minute 51", 1563703640110133248L, 81, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134329L },
                    { 1563703640110133430L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 52 · Minute 52", 1563703640110133248L, 82, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134330L },
                    { 1563703640110133431L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 53 · Minute 53", 1563703640110133248L, 83, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134331L },
                    { 1563703640110133432L, new[] { "ごじゅうよんふん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 54 · Minute 54", 1563703640110133248L, 84, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134332L },
                    { 1563703640110133433L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 55 · Minute 55", 1563703640110133248L, 85, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134333L },
                    { 1563703640110133434L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 56 · Minute 56", 1563703640110133248L, 86, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134334L },
                    { 1563703640110133435L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 57 · Minute 57", 1563703640110133248L, 87, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134335L },
                    { 1563703640110133436L, new[] { "ごじゅうはちふん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 58 · Minute 58", 1563703640110133248L, 88, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134336L },
                    { 1563703640110133437L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 59 · Minute 59", 1563703640110133248L, 89, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134337L },
                    { 1563703640110133448L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "01:05", 1563703640110133248L, 100, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134348L },
                    { 1563703640110133449L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "04:09", 1563703640110133248L, 101, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134349L },
                    { 1563703640110133450L, new[] { "ななじはん", "しちじさんじゅっぷん", "しちじさんじっぷん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "07:30", 1563703640110133248L, 102, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134350L },
                    { 1563703640110133451L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "09:45", 1563703640110133248L, 103, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134351L },
                    { 1563703640110133452L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "10:15", 1563703640110133248L, 104, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134352L },
                    { 1563703640110133453L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "13:17", 1563703640110133248L, 105, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134353L },
                    { 1563703640110133454L, new[] { "じゅうよじさんじっぷん", "ごごにじはん" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "14:30", 1563703640110133248L, 106, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134354L },
                    { 1563703640110133455L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "23:59", 1563703640110133248L, 107, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134355L },
                    { 1563703640110133458L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bây giờ là mấy giờ? · What time is it now?", 1563703640110133248L, 110, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134358L },
                    { 1563703640110133459L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Mấy giờ bắt đầu? · What time does it start?", 1563703640110133248L, 111, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134359L },
                    { 1563703640110133460L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Mấy giờ kết thúc? · What time does it end?", 1563703640110133248L, 112, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134360L },
                    { 1563703640110133461L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Từ 9 giờ đến 17 giờ · From 9 am to 5 pm", 1563703640110133248L, 113, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134361L },
                    { 1563703640110133468L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Buổi sáng (AM) · Before noon", 1563703640110133248L, 120, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134368L },
                    { 1563703640110133469L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Buổi chiều/tối (PM) · After noon", 1563703640110133248L, 121, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134369L },
                    { 1563703640114327652L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "00:00", 1563703640114327552L, 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328552L },
                    { 1563703640114327653L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "01:00", 1563703640114327552L, 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328553L },
                    { 1563703640114327654L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "02:00", 1563703640114327552L, 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328554L },
                    { 1563703640114327655L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "03:00", 1563703640114327552L, 3, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328555L },
                    { 1563703640114327656L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "04:00", 1563703640114327552L, 4, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328556L },
                    { 1563703640114327657L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "05:00", 1563703640114327552L, 5, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328557L },
                    { 1563703640114327658L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "06:00", 1563703640114327552L, 6, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328558L },
                    { 1563703640114327659L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "07:00", 1563703640114327552L, 7, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328559L },
                    { 1563703640114327660L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "08:00", 1563703640114327552L, 8, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328560L },
                    { 1563703640114327661L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "09:00", 1563703640114327552L, 9, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328561L },
                    { 1563703640114327662L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "10:00", 1563703640114327552L, 10, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328562L },
                    { 1563703640114327663L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "11:00", 1563703640114327552L, 11, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328563L },
                    { 1563703640114327664L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "12:00", 1563703640114327552L, 12, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328564L },
                    { 1563703640114327665L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "13:00", 1563703640114327552L, 13, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328565L },
                    { 1563703640114327666L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "14:00", 1563703640114327552L, 14, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328566L },
                    { 1563703640114327667L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "15:00", 1563703640114327552L, 15, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328567L },
                    { 1563703640114327668L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "16:00", 1563703640114327552L, 16, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328568L },
                    { 1563703640114327669L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "17:00", 1563703640114327552L, 17, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328569L },
                    { 1563703640114327670L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "18:00", 1563703640114327552L, 18, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328570L },
                    { 1563703640114327671L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "19:00", 1563703640114327552L, 19, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328571L },
                    { 1563703640114327672L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "20:00", 1563703640114327552L, 20, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328572L },
                    { 1563703640114327673L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "21:00", 1563703640114327552L, 21, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328573L },
                    { 1563703640114327674L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "22:00", 1563703640114327552L, 22, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328574L },
                    { 1563703640114327675L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "23:00", 1563703640114327552L, 23, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328575L },
                    { 1563703640114327682L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 00 · Minute 00", 1563703640114327552L, 30, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579840L },
                    { 1563703640114327683L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 01 · Minute 01", 1563703640114327552L, 31, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579841L },
                    { 1563703640114327684L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 02 · Minute 02", 1563703640114327552L, 32, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579842L },
                    { 1563703640114327685L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 03 · Minute 03", 1563703640114327552L, 33, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579843L },
                    { 1563703640114327686L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 04 · Minute 04", 1563703640114327552L, 34, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579844L },
                    { 1563703640114327687L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 05 · Minute 05", 1563703640114327552L, 35, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579845L },
                    { 1563703640114327688L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 06 · Minute 06", 1563703640114327552L, 36, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579846L },
                    { 1563703640114327689L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 07 · Minute 07", 1563703640114327552L, 37, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579847L },
                    { 1563703640114327690L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 08 · Minute 08", 1563703640114327552L, 38, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579848L },
                    { 1563703640114327691L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 09 · Minute 09", 1563703640114327552L, 39, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579849L },
                    { 1563703640114327692L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 10 · Minute 10", 1563703640114327552L, 40, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579850L },
                    { 1563703640114327693L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 11 · Minute 11", 1563703640114327552L, 41, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579851L },
                    { 1563703640114327694L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 12 · Minute 12", 1563703640114327552L, 42, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579852L },
                    { 1563703640114327695L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 13 · Minute 13", 1563703640114327552L, 43, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551349L },
                    { 1563703640114327696L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 14 · Minute 14", 1563703640114327552L, 44, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551350L },
                    { 1563703640114327697L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 15 · Minute 15", 1563703640114327552L, 45, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551351L },
                    { 1563703640114327698L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 16 · Minute 16", 1563703640114327552L, 46, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551352L },
                    { 1563703640114327699L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 17 · Minute 17", 1563703640114327552L, 47, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551353L },
                    { 1563703640114327700L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 18 · Minute 18", 1563703640114327552L, 48, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551354L },
                    { 1563703640114327701L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 19 · Minute 19", 1563703640114327552L, 49, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551355L },
                    { 1563703640114327702L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 20 · Minute 20", 1563703640114327552L, 50, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640076579853L },
                    { 1563703640114327703L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 21 · Minute 21", 1563703640114327552L, 51, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551357L },
                    { 1563703640114327704L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 22 · Minute 22", 1563703640114327552L, 52, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551358L },
                    { 1563703640114327705L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 23 · Minute 23", 1563703640114327552L, 53, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551359L },
                    { 1563703640114327706L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 24 · Minute 24", 1563703640114327552L, 54, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551360L },
                    { 1563703640114327707L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 25 · Minute 25", 1563703640114327552L, 55, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551361L },
                    { 1563703640114327708L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 26 · Minute 26", 1563703640114327552L, 56, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328608L },
                    { 1563703640114327709L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 27 · Minute 27", 1563703640114327552L, 57, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328609L },
                    { 1563703640114327710L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 28 · Minute 28", 1563703640114327552L, 58, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328610L },
                    { 1563703640114327711L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 29 · Minute 29", 1563703640114327552L, 59, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328611L },
                    { 1563703640114327712L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 30 · Minute 30", 1563703640114327552L, 60, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551362L },
                    { 1563703640114327713L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 31 · Minute 31", 1563703640114327552L, 61, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328613L },
                    { 1563703640114327714L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 32 · Minute 32", 1563703640114327552L, 62, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328614L },
                    { 1563703640114327715L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 33 · Minute 33", 1563703640114327552L, 63, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328615L },
                    { 1563703640114327716L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 34 · Minute 34", 1563703640114327552L, 64, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328616L },
                    { 1563703640114327717L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 35 · Minute 35", 1563703640114327552L, 65, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328617L },
                    { 1563703640114327718L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 36 · Minute 36", 1563703640114327552L, 66, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328618L },
                    { 1563703640114327719L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 37 · Minute 37", 1563703640114327552L, 67, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328619L },
                    { 1563703640114327720L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 38 · Minute 38", 1563703640114327552L, 68, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328620L },
                    { 1563703640114327721L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 39 · Minute 39", 1563703640114327552L, 69, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328621L },
                    { 1563703640114327722L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 40 · Minute 40", 1563703640114327552L, 70, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551363L },
                    { 1563703640114327723L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 41 · Minute 41", 1563703640114327552L, 71, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328623L },
                    { 1563703640114327724L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 42 · Minute 42", 1563703640114327552L, 72, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328624L },
                    { 1563703640114327725L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 43 · Minute 43", 1563703640114327552L, 73, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328625L },
                    { 1563703640114327726L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 44 · Minute 44", 1563703640114327552L, 74, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328626L },
                    { 1563703640114327727L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 45 · Minute 45", 1563703640114327552L, 75, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328627L },
                    { 1563703640114327728L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 46 · Minute 46", 1563703640114327552L, 76, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328628L },
                    { 1563703640114327729L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 47 · Minute 47", 1563703640114327552L, 77, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328629L },
                    { 1563703640114327730L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 48 · Minute 48", 1563703640114327552L, 78, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328630L },
                    { 1563703640114327731L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 49 · Minute 49", 1563703640114327552L, 79, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328631L },
                    { 1563703640114327732L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 50 · Minute 50", 1563703640114327552L, 80, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640097551364L },
                    { 1563703640114327733L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 51 · Minute 51", 1563703640114327552L, 81, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328633L },
                    { 1563703640114327734L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 52 · Minute 52", 1563703640114327552L, 82, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328634L },
                    { 1563703640114327735L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 53 · Minute 53", 1563703640114327552L, 83, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328635L },
                    { 1563703640114327736L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 54 · Minute 54", 1563703640114327552L, 84, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328636L },
                    { 1563703640114327737L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 55 · Minute 55", 1563703640114327552L, 85, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328637L },
                    { 1563703640114327738L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 56 · Minute 56", 1563703640114327552L, 86, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328638L },
                    { 1563703640114327739L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 57 · Minute 57", 1563703640114327552L, 87, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328639L },
                    { 1563703640114327740L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 58 · Minute 58", 1563703640114327552L, 88, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328640L },
                    { 1563703640114327741L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút 59 · Minute 59", 1563703640114327552L, 89, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328641L },
                    { 1563703640114327752L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "01:05", 1563703640114327552L, 100, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328652L },
                    { 1563703640114327753L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "04:09", 1563703640114327552L, 101, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328653L },
                    { 1563703640114327754L, new[] { "halb acht" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "07:30", 1563703640114327552L, 102, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328654L },
                    { 1563703640114327755L, new[] { "Viertel vor zehn" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "09:45", 1563703640114327552L, 103, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328655L },
                    { 1563703640114327756L, new[] { "Viertel nach zehn" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "10:15", 1563703640114327552L, 104, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328656L },
                    { 1563703640114327757L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "13:17", 1563703640114327552L, 105, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328657L },
                    { 1563703640114327758L, new[] { "halb drei" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "14:30", 1563703640114327552L, 106, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328658L },
                    { 1563703640114327759L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "23:59", 1563703640114327552L, 107, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328659L },
                    { 1563703640114327762L, new[] { "Wie viel Uhr ist es?" }, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bây giờ là mấy giờ? · What time is it now?", 1563703640114327552L, 110, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328662L },
                    { 1563703640114327763L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Mấy giờ bắt đầu? · What time does it start?", 1563703640114327552L, 111, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328663L },
                    { 1563703640114327764L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Mấy giờ kết thúc? · What time does it end?", 1563703640114327552L, 112, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328664L },
                    { 1563703640114327765L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Từ 9 giờ đến 17 giờ · From 9 am to 5 pm", 1563703640114327552L, 113, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328665L },
                    { 1563703640114327772L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Buổi trước trưa · In the late morning", 1563703640114327552L, 120, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328672L },
                    { 1563703640114327773L, new string[0], new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Buổi chiều · In the afternoon", 1563703640114327552L, 121, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328673L }
                });

            migrationBuilder.InsertData(
                table: "learning_topic_rules",
                columns: new[] { "id", "created_at", "learning_topic_id", "pronunciation_rule_id", "sort_order", "updated_at", "version" },
                values: new object[,]
                {
                    { 1563703640101745040L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640101744640L, 1563703640101746640L, 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745041L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640101744640L, 1563703640101746641L, 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745042L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640101744640L, 1563703640101746642L, 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745043L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640101744640L, 1563703640101746643L, 3, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745044L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640101744640L, 1563703640101746644L, 4, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101745045L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640101744640L, 1563703640101746645L, 5, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939344L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640105938944L, 1563703640105940944L, 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939345L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640105938944L, 1563703640105940945L, 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939346L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640105938944L, 1563703640105940946L, 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939347L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640105938944L, 1563703640105940947L, 3, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939348L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640105938944L, 1563703640105940948L, 4, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105939349L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640105938944L, 1563703640105940949L, 5, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110133648L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640110133248L, 1563703640110135248L, 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110133649L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640110133248L, 1563703640110135249L, 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110133650L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640110133248L, 1563703640110135250L, 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110133651L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640110133248L, 1563703640110135251L, 3, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110133652L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640110133248L, 1563703640110135252L, 4, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110133653L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640110133248L, 1563703640110135253L, 5, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114327952L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640114327552L, 1563703640114329552L, 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114327953L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640114327552L, 1563703640114329553L, 1, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114327954L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640114327552L, 1563703640114329554L, 2, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114327955L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640114327552L, 1563703640114329555L, 3, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114327956L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640114327552L, 1563703640114329556L, 4, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114327957L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640114327552L, 1563703640114329557L, 5, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L }
                });

            migrationBuilder.InsertData(
                table: "learning_topic_translations",
                columns: new[] { "id", "created_at", "introduction", "learning_topic_id", "locale", "name", "updated_at", "version" },
                values: new object[,]
                {
                    { 1563703640101744641L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Học đủ bảy thứ, mười hai tháng và ngày 1–31 trong tháng. Đối chiếu các cách đọc đặc biệt, cách đọc năm, ngày tương đối và mẫu hỏi ngày. Các năm và ngày đầy đủ là ví dụ đại diện.", 1563703640101744640L, "vi", "Thứ, ngày tháng và năm", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640101744642L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Learn all seven weekdays, twelve months and calendar days 1–31. Study irregular readings, years, relative dates and date questions. Years and complete dates are representative examples.", 1563703640101744640L, "en", "Days, dates and years", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105938945L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Học đủ bảy thứ, mười hai tháng và cách đọc ngày 1–31 trong câu Heute ist der … . Tìm hiểu số thứ tự, am/im, năm và mẫu hỏi ngày. Các năm và ngày đầy đủ là ví dụ đại diện.", 1563703640105938944L, "vi", "Thứ, ngày tháng và năm", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640105938946L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Learn all seven weekdays, twelve months and calendar days 1–31 in the frame Heute ist der … . Study ordinal endings, am/im, years and date questions. Years and complete dates are representative examples.", 1563703640105938944L, "en", "Days, dates and years", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110133249L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tra đủ giờ 0–23 và phút 0–59, học biến âm của 分, cách dùng 午前/午後 và 半. Luyện thêm giờ ghép và mẫu hỏi giờ. Phút được đọc riêng trong bảng để nhận biết quy tắc; khi phút bằng 0 thường chỉ đọc giờ.", 1563703640110133248L, "vi", "Giờ và phút", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640110133250L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Look up every hour from 0–23 and minute from 0–59. Learn sound changes with 分, 午前/午後 and 半, then practise combined times and questions. Isolated minutes show the reading pattern; zero minutes are usually omitted in complete times.", 1563703640110133248L, "en", "Clock time", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114327553L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tra đủ giờ 0–23 và phút 0–59, đọc giờ chính thức và cách nói thông dụng với nach, vor, halb. Bảng phút luyện số đứng sau Uhr nên phút 1 dùng eins; giờ 1 dùng ein Uhr. Các giờ ghép là ví dụ đại diện.", 1563703640114327552L, "vi", "Giờ và phút", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640114327554L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Look up every hour from 0–23 and minute from 0–59. Learn official times and common forms with nach, vor and halb. The minute table gives the number after Uhr, so minute 1 uses eins; one o'clock uses ein Uhr. Combined times are representative examples.", 1563703640114327552L, "en", "Clock time", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L }
                });

            migrationBuilder.InsertData(
                table: "pronunciation_rule_translations",
                columns: new[] { "id", "created_at", "explanation", "locale", "name", "pronunciation_rule_id", "updated_at", "usage_note", "version" },
                values: new object[,]
                {
                    { 1563703640101746740L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tên thứ kết thúc bằng 曜日（ようび）. Theo thứ tự từ thứ hai đến chủ nhật là 月曜日, 火曜日, 水曜日, 木曜日, 金曜日, 土曜日, 日曜日. Hỏi thứ bằng 何曜日（なんようび）. Ví dụ 今日は何曜日ですか。今日は水曜日です。 nghĩa là Hôm nay là thứ mấy? Hôm nay là thứ tư.", "vi", "Bảy thứ trong tuần", 1563703640101746640L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640101746741L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Weekday names end in 曜日（ようび）. From Monday to Sunday they are 月曜日, 火曜日, 水曜日, 木曜日, 金曜日, 土曜日 and 日曜日. Ask with 何曜日（なんようび）. For example, 今日は何曜日ですか。今日は水曜日です。 asks the weekday and answers Wednesday.", "en", "Seven weekdays", 1563703640101746640L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640101746742L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tên tháng dùng số + 月（がつ）. Ghi nhớ 四月（しがつ）, 七月（しちがつ）, 九月（くがつ）. Các tháng còn lại ghép số thông thường với がつ, như 一月（いちがつ）, 十月（じゅうがつ）. Hỏi tháng bằng 何月（なんがつ）.", "vi", "Mười hai tháng", 1563703640101746641L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "月 còn có những cách đọc và nghĩa khác. Bảng này dùng tên tháng trong lịch; khoảng thời gian một tháng dùng 一か月（いっかげつ）.", 1L },
                    { 1563703640101746743L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Month names use a number followed by 月（がつ）. Remember 四月（しがつ）, 七月（しちがつ） and 九月（くがつ）. Other months use the regular number plus がつ, such as 一月（いちがつ） and 十月（じゅうがつ）. Ask the month with 何月（なんがつ）.", "en", "Twelve months", 1563703640101746641L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "月 has other readings and meanings. This table covers calendar months; a duration of one month uses 一か月（いっかげつ）.", 1L },
                    { 1563703640101746744L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Học riêng ngày 1–10 là ついたち, ふつか, みっか, よっか, いつか, むいか, なのか, ようか, ここのか, とおか. Ghi nhớ 14日（じゅうよっか）, 20日（はつか）, 24日（にじゅうよっか）. Các ngày khác thường dùng số + にち. Ngày 17/19/27/29 trong bảng đọc じゅうしちにち, じゅうくにち, にじゅうしちにち, にじゅうくにち. Hỏi ngày bằng 何日（なんにち）.", "vi", "Ngày trong tháng và ngoại lệ", 1563703640101746642L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "一日 trong bảng là ngày đầu tháng, đọc ついたち. Khoảng thời gian một ngày đọc いちにち. Mỗi tháng chỉ có những ngày hợp lệ theo lịch.", 1L },
                    { 1563703640101746745L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Learn days 1–10 individually as ついたち, ふつか, みっか, よっか, いつか, むいか, なのか, ようか, ここのか and とおか. Remember 14日（じゅうよっか）, 20日（はつか） and 24日（にじゅうよっか）. Other dates generally use a number plus にち. The table reads days 17/19/27/29 as じゅうしちにち, じゅうくにち, にじゅうしちにち and にじゅうくにち. Ask with 何日（なんにち）.", "en", "Calendar days and irregular readings", 1563703640101746642L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "一日 here means the first of the month, read ついたち. A duration of one day is いちにち. Each month only contains the dates valid in the calendar.", 1L },
                    { 1563703640101746746L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Năm dương lịch dùng số + 年（ねん）. Ví dụ 2000年（にせんねん）, 2026年（にせんにじゅうろくねん）. Với chữ số cuối là 4, dùng よねん, như 2004年（にせんよねん） và 2024年（にせんにじゅうよねん）. Số 1999 đọc phần nghìn, trăm, chục và đơn vị trước 年.", "vi", "Cách đọc năm", 1563703640101746643L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bộ này dùng năm dương lịch, chưa bao gồm niên hiệu như 令和.", 1L },
                    { 1563703640101746747L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Gregorian years use the number followed by 年（ねん）. Examples are 2000年（にせんねん） and 2026年（にせんにじゅうろくねん）. A final four uses よねん, as in 2004年（にせんよねん） and 2024年（にせんにじゅうよねん）. Read the thousands, hundreds, tens and units before 年 in 1999.", "en", "Reading years", 1563703640101746643L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "This set covers Gregorian years. Era names such as 令和 are outside its scope.", 1L },
                    { 1563703640101746748L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ tự là năm → tháng → ngày. Ví dụ 2026-04-14 đọc 二千二十六年四月十四日（にせんにじゅうろくねんしがつじゅうよっか）. Muốn nói sự việc vào ngày đó, thêm に sau ngày, như 四月十四日に. Có thể thêm thứ sau ngày để làm rõ lịch hẹn.", "vi", "Ghép ngày đầy đủ", 1563703640101746644L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640101746749L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Use year, then month, then day. For example, 2026-04-14 is 二千二十六年四月十四日（にせんにじゅうろくねんしがつじゅうよっか）. Add に after a date to say when an event occurs, as in 四月十四日に. A weekday can follow the date to clarify an appointment.", "en", "Combining a complete date", 1563703640101746644L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640101746750L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Hôm nay là 今日（きょう）, ngày mai 明日（あした）, hôm qua 昨日（きのう）, ngày kia 明後日（あさって）, hôm kia 一昨日（おととい）. Tuần này là 今週（こんしゅう）, tuần sau 来週（らいしゅう）. Hỏi 今日は何月何日ですか。 để biết ngày tháng hoặc 誕生日はいつですか。 để hỏi sinh nhật.", "vi", "Ngày tương đối và hỏi lịch", 1563703640101746645L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640101746751L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Today is 今日（きょう）, tomorrow 明日（あした）, yesterday 昨日（きのう）, the day after tomorrow 明後日（あさって） and the day before yesterday 一昨日（おととい）. This week is 今週（こんしゅう） and next week 来週（らいしゅう）. Ask the date with 今日は何月何日ですか。 or a birthday with 誕生日はいつですか。", "en", "Relative dates and calendar questions", 1563703640101746645L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640105941044L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Các thứ là Montag, Dienstag, Mittwoch, Donnerstag, Freitag, Samstag, Sonntag. Đây là danh từ, viết hoa và dùng mạo từ der. Samstag còn có tên Sonnabend. Một ngày cụ thể thường dùng am Montag; thói quen mỗi thứ hai dùng montags viết thường. Hỏi Welcher Wochentag ist heute?", "vi", "Bảy thứ trong tuần", 1563703640105940944L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640105941045L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The weekdays are Montag, Dienstag, Mittwoch, Donnerstag, Freitag, Samstag and Sonntag. They are capitalized nouns with the article der. Samstag is also called Sonnabend. Use am Montag for on Monday and lowercase montags for a recurring Monday habit. Ask Welcher Wochentag ist heute?", "en", "Seven weekdays", 1563703640105940944L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640105941046L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tên tháng từ đầu năm là Januar, Februar, März, April, Mai, Juni, Juli, August, September, Oktober, November, Dezember. Viết hoa tên tháng. Để nói vào tháng nào dùng im, như im März hoặc im Dezember. Bảng dùng tên tháng phổ biến tại Đức.", "vi", "Mười hai tháng và im", 1563703640105940945L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640105941047L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The months are Januar, Februar, März, April, Mai, Juni, Juli, August, September, Oktober, November and Dezember. Capitalize month names. Use im to say in a month, as in im März or im Dezember. The table uses month names common in Germany.", "en", "Twelve months and im", 1563703640105940945L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640105941048L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ngày dùng số thứ tự. Trong câu Heute ist der …, dùng erste, zweite, dritte, vierte, fünfte, … . Chú ý siebte và achte. Từ 20 thêm phần -ste, như zwanzigste, einundzwanzigste, dreißigste, einunddreißigste. Trong chữ viết, dấu chấm sau số biểu thị số thứ tự, như der 1. Mai.", "vi", "Số thứ tự cho ngày trong tháng", 1563703640105940946L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Các đáp án ngày 1–31 trong bảng thuộc khung Heute ist der … nên bao gồm der. Đuôi thay đổi theo ngữ cảnh ngữ pháp.", 1L },
                    { 1563703640105941049L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Calendar days use ordinals. In Heute ist der …, use erste, zweite, dritte, vierte, fünfte and so on. Note siebte and achte. From 20, use -ste, as in zwanzigste, einundzwanzigste, dreißigste and einunddreißigste. A dot after a written number marks the ordinal, as in der 1. Mai.", "en", "Ordinals in calendar dates", 1563703640105940946L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Day answers 1–31 include der because they belong to the frame Heute ist der … . Endings change with grammatical context.", 1L },
                    { 1563703640105941050L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Những năm 1900 thường đọc theo nhóm trăm, như 1990 = neunzehnhundertneunzig, 1999 = neunzehnhundertneunundneunzig. Từ 2000 có thể dùng zweitausend rồi thêm phần còn lại, như 2004 = zweitausendvier, 2026 = zweitausendsechsundzwanzig. Bảng dùng các dạng này làm cách đọc chính.", "vi", "Cách đọc năm", 1563703640105940947L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640105941051L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Years in the 1900s are commonly read in hundreds, such as 1990 = neunzehnhundertneunzig and 1999 = neunzehnhundertneunundneunzig. From 2000, use zweitausend followed by the remainder, as in 2004 = zweitausendvier and 2026 = zweitausendsechsundzwanzig. These are the primary forms in the table.", "en", "Reading years", 1563703640105940947L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640105941052L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Thứ tự thường là ngày, tháng, năm. Heute ist der 14. April 2026 đọc phần ngày là der vierzehnte April. Khi nói vào ngày đó, am đi với đuôi -en, như am vierzehnten April hoặc am ersten Mai. Dùng am với thứ/ngày, im với tháng và um với giờ. Các mục ngày đầy đủ trong bảng dùng khung Heute ist … .", "vi", "Ghép ngày đầy đủ và am", 1563703640105940948L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640105941053L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The usual order is day, month, year. In Heute ist der 14. April 2026, read the date portion as der vierzehnte April. To say on that date, use am with -en, as in am vierzehnten April or am ersten Mai. Use am with weekdays/dates, im with months and um with clock times. Complete-date items use the frame Heute ist … .", "en", "Complete dates and am", 1563703640105940948L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640105941054L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "heute là hôm nay, morgen ngày mai, gestern hôm qua, übermorgen ngày kia, vorgestern hôm kia. Tuần này là diese Woche, tuần sau nächste Woche. Những cụm này thường dùng trực tiếp, như Ich komme morgen. Hỏi ngày bằng Welches Datum ist heute? và sinh nhật bằng Wann hast du Geburtstag?", "vi", "Ngày tương đối và hỏi lịch", 1563703640105940949L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640105941055L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "heute means today, morgen tomorrow, gestern yesterday, übermorgen the day after tomorrow and vorgestern the day before yesterday. This week is diese Woche and next week nächste Woche. These expressions commonly stand directly in a sentence, as in Ich komme morgen. Ask the date with Welches Datum ist heute? and a birthday with Wann hast du Geburtstag?", "en", "Relative dates and calendar questions", 1563703640105940949L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640110135348L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Đọc số giờ rồi thêm 時（じ）. Ghi nhớ 四時（よじ）, 七時（しちじ）, 九時（くじ）. Trong giờ 24 tiếng, 14時 là じゅうよじ, 17時 là じゅうしちじ, 19時 là じゅうくじ. Bảng có đủ 0–23 giờ. 0時 đọc れいじ; phút bằng 0 thường được bỏ khi đọc giờ tròn.", "vi", "Giờ và cách đọc đặc biệt", 1563703640110135248L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640110135349L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Read the hour number followed by 時（じ）. Remember 四時（よじ）, 七時（しちじ） and 九時（くじ）. On a 24-hour clock, 14時 is じゅうよじ, 17時 じゅうしちじ and 19時 じゅうくじ. The table covers hours 0–23. Read 0時 as れいじ and normally omit zero minutes for exact hours.", "en", "Hours and special readings", 1563703640110135248L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640110135350L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Phút dùng 分, đọc ふん hoặc ぷん. Học các dạng 1分（いっぷん）, 2分（にふん）, 3分（さんぷん）, 4分（よんぷん）, 5分（ごふん）, 6分（ろっぷん）, 7分（ななふん）, 8分（はっぷん）, 9分（きゅうふん）, 10分（じゅっぷん）. Ghép phần chục rồi dùng dạng phút cuối, như 14分（じゅうよんぷん）, 17分（じゅうななふん）. Các chục phút dùng にじゅっぷん, さんじゅっぷん, よんじゅっぷん, ごじゅっぷん; các dạng với じっぷん cũng được liệt kê.", "vi", "Phút và biến âm", 1563703640110135249L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640110135351L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Minutes use 分, read ふん or ぷん. Learn 1分（いっぷん）, 2分（にふん）, 3分（さんぷん）, 4分（よんぷん）, 5分（ごふん）, 6分（ろっぷん）, 7分（ななふん）, 8分（はっぷん）, 9分（きゅうふん） and 10分（じゅっぷん）. Add the tens before the final minute form, as in 14分（じゅうよんぷん） and 17分（じゅうななふん）. Exact tens use にじゅっぷん, さんじゅっぷん, よんじゅっぷん and ごじゅっぷん; alternatives with じっぷん are also listed.", "en", "Minutes and sound changes", 1563703640110135249L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640110135352L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Đọc giờ trước rồi đến phút. 01:05 là 一時五分（いちじごふん）; 04:09 là 四時九分（よじきゅうふん）; 23:59 là 二十三時五十九分（にじゅうさんじごじゅうきゅうふん）. Không đọc từng chữ số như số điện thoại. Số 0 đứng đầu ở định dạng số không thêm âm vào cách đọc tự nhiên.", "vi", "Ghép giờ và phút", 1563703640110135250L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640110135353L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Read the hour before the minutes. 01:05 is 一時五分（いちじごふん）, 04:09 四時九分（よじきゅうふん） and 23:59 二十三時五十九分（にじゅうさんじごじゅうきゅうふん）. Read the value as a time. Leading zeroes in the numeric format add no extra syllables.", "en", "Combining hours and minutes", 1563703640110135250L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640110135354L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "半（はん） đặt sau giờ để chỉ 30 phút. 七時半（しちじはん） là 07:30, 午後二時半（ごごにじはん） là 14:30. Có thể nói đầy đủ 三十分（さんじゅっぷん） thay cho 半. Bài luyện chấp nhận những cách đọc thay thế đã liệt kê theo từng mục.", "vi", "Giờ rưỡi", 1563703640110135251L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640110135355L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Place 半（はん） after an hour to mean thirty minutes past. 七時半（しちじはん） is 07:30 and 午後二時半（ごごにじはん） is 14:30. 三十分（さんじゅっぷん） can replace 半. Practice accepts the alternatives explicitly listed for each item.", "en", "Half past", 1563703640110135251L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640110135356L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "午前（ごぜん） và 午後（ごご） đặt trước giờ khi dùng hệ 12 tiếng. 午前九時 là 9 giờ sáng, 午後二時 là 14 giờ. Hệ 24 tiếng dùng 十四時 trực tiếp. Để tránh nhầm 12 giờ trưa và nửa đêm, có thể nói rõ 正午（しょうご） và 午前零時（ごぜんれいじ）.", "vi", "Buổi sáng, chiều và giờ 24 tiếng", 1563703640110135252L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640110135357L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Place 午前（ごぜん） or 午後（ごご） before an hour on a 12-hour clock. 午前九時 is 9 am and 午後二時 is 14:00. A 24-hour expression can use 十四時 directly. To clarify noon and midnight, use 正午（しょうご） and 午前零時（ごぜんれいじ）.", "en", "AM, PM and the 24-hour clock", 1563703640110135252L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640110135358L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "今何時ですか（いまなんじですか） hỏi giờ hiện tại. 何時に始まりますか hỏi mấy giờ bắt đầu; 何時に終わりますか hỏi mấy giờ kết thúc. Với giờ xảy ra sự việc dùng に, như 九時に始まります. Dùng から và まで cho điểm đầu và cuối, như 九時から十七時まで.", "vi", "Hỏi giờ và khoảng giờ", 1563703640110135253L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640110135359L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "今何時ですか（いまなんじですか） asks the current time. 何時に始まりますか asks the start time and 何時に終わりますか the end time. Use に for the time of an event, as in 九時に始まります. Use から and まで for the start and end, as in 九時から十七時まで.", "en", "Time questions and intervals", 1563703640110135253L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640114329652L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Cấu trúc là giờ + Uhr + phút. 01:05 đọc ein Uhr fünf, 13:17 đọc dreizehn Uhr siebzehn. Giờ tròn chỉ cần giờ + Uhr, như sieben Uhr. Trước Uhr dùng ein cho giờ 1; phần phút 1 đứng sau Uhr dùng eins. Bảng giờ bao phủ 0–23; 24 Uhr đôi khi chỉ cuối ngày trong thông báo hoặc lịch trình.", "vi", "Giờ chính thức và hệ 24 tiếng", 1563703640114329552L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640114329653L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Use hour + Uhr + minutes. Read 01:05 as ein Uhr fünf and 13:17 as dreizehn Uhr siebzehn. Exact hours only need the hour + Uhr, such as sieben Uhr. Use ein before Uhr for hour one; minute one after Uhr uses eins. The hour table covers 0–23; 24 Uhr can mark the end of a day in notices or schedules.", "en", "Official and 24-hour time", 1563703640114329552L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640114329654L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Sau Uhr đọc số phút như số đếm. 04:09 đọc vier Uhr neun, 23:59 là dreiundzwanzig Uhr neunundfünfzig. Không thêm số 0 ở đầu khi đọc tự nhiên. Bảng phút 0–59 luyện riêng phần số này. Khi nói khoảng thời gian, một phút dùng eine Minute, hai phút dùng zwei Minuten.", "vi", "Đọc phần phút", 1563703640114329553L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640114329655L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "After Uhr, read the minute value as a cardinal number. Thus 04:09 is vier Uhr neun and 23:59 is dreiundzwanzig Uhr neunundfünfzig. Leading zeroes are normally omitted in speech. The 0–59 minute table practises this numeric part. For a duration, use eine Minute for one minute and zwei Minuten for two minutes.", "en", "Reading the minute value", 1563703640114329553L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640114329656L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Trong giao tiếp, nach nghĩa là quá giờ hiện tại, vor nghĩa là còn thiếu tới giờ tiếp theo. 10:15 có thể nói Viertel nach zehn; 09:45 là Viertel vor zehn. 09:05 là fünf nach neun, 09:55 là fünf vor zehn. Các ví dụ dùng hệ 12 tiếng nên cần ngữ cảnh để biết sáng hay chiều.", "vi", "Hơn, kém và một phần tư giờ", 1563703640114329554L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Có cách nói vùng miền với viertel/dreiviertel. Bài này dùng nach/vor để giữ một mẫu phổ biến và nhất quán.", 1L },
                    { 1563703640114329657L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "In everyday speech, nach counts minutes past the current hour and vor counts minutes until the next hour. 10:15 can be Viertel nach zehn and 09:45 Viertel vor zehn. 09:05 is fünf nach neun and 09:55 fünf vor zehn. These 12-hour forms need context to distinguish morning and afternoon.", "en", "Past, to and quarter hours", 1563703640114329554L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Regional forms with viertel/dreiviertel also exist. This lesson uses nach/vor as a consistent, widely understood pattern.", 1L },
                    { 1563703640114329658L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "halb đi với giờ kế tiếp. halb acht là 07:30; halb drei là 02:30 hoặc 14:30 tùy ngữ cảnh. Bảng 14:30 chấp nhận halb drei với ngữ cảnh buổi chiều của mục đó. Muốn nói rõ theo hệ 24 tiếng dùng vierzehn Uhr dreißig.", "vi", "Giờ rưỡi với halb", 1563703640114329555L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640114329659L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "halb refers to the next hour. halb acht means 07:30; halb drei means 02:30 or 14:30 depending on context. The 14:30 item accepts halb drei in its afternoon context. Use vierzehn Uhr dreißig for an explicit 24-hour expression.", "en", "Half hours with halb", 1563703640114329555L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640114329660L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Các trạng từ thời gian gồm morgens, vormittags, mittags, nachmittags, abends, nachts. vormittags chỉ buổi trước trưa, nachmittags chỉ buổi chiều; chúng có phạm vi hẹp hơn AM/PM. Để giờ hẹn rõ ràng, dùng hệ 24 tiếng hoặc thêm ngữ cảnh như um zwei Uhr nachmittags.", "vi", "Buổi trong ngày", 1563703640114329556L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640114329661L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Time-of-day adverbs include morgens, vormittags, mittags, nachmittags, abends and nachts. vormittags means late morning and nachmittags afternoon; they cover narrower periods than AM/PM. Specify appointments with a 24-hour time or context such as um zwei Uhr nachmittags.", "en", "Parts of the day", 1563703640114329556L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640114329662L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Hỏi giờ bằng Wie spät ist es? hoặc Wie viel Uhr ist es? Hỏi giờ bắt đầu bằng Um wie viel Uhr beginnt es? và kết thúc bằng Um wie viel Uhr endet es? Dùng um cho thời điểm, như um neun Uhr. Dùng von … bis … cho khoảng giờ, như von neun bis siebzehn Uhr.", "vi", "Hỏi giờ và khoảng giờ", 1563703640114329557L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L },
                    { 1563703640114329663L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Ask the time with Wie spät ist es? or Wie viel Uhr ist es? Ask the start with Um wie viel Uhr beginnt es? and the end with Um wie viel Uhr endet es? Use um for a point in time, as in um neun Uhr. Use von … bis … for an interval, as in von neun bis siebzehn Uhr.", "en", "Time questions and intervals", 1563703640114329557L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L }
                });

            migrationBuilder.InsertData(
                table: "vocabulary_senses",
                columns: new[] { "id", "code", "created_at", "part_of_speech", "sort_order", "updated_at", "version", "vocabulary_entry_id" },
                values: new object[,]
                {
                    { 1563703640101745850L, "month-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745650L },
                    { 1563703640101745851L, "month-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745651L },
                    { 1563703640101745852L, "month-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745652L },
                    { 1563703640101745853L, "month-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745653L },
                    { 1563703640101745854L, "month-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745654L },
                    { 1563703640101745855L, "month-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745655L },
                    { 1563703640101745856L, "month-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745656L },
                    { 1563703640101745857L, "month-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745657L },
                    { 1563703640101745858L, "month-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745658L },
                    { 1563703640101745859L, "month-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745659L },
                    { 1563703640101745860L, "month-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745660L },
                    { 1563703640101745861L, "month-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745661L },
                    { 1563703640101745870L, "day-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745670L },
                    { 1563703640101745871L, "day-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745671L },
                    { 1563703640101745872L, "day-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745672L },
                    { 1563703640101745873L, "day-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745673L },
                    { 1563703640101745874L, "day-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745674L },
                    { 1563703640101745875L, "day-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745675L },
                    { 1563703640101745876L, "day-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745676L },
                    { 1563703640101745877L, "day-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745677L },
                    { 1563703640101745878L, "day-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745678L },
                    { 1563703640101745879L, "day-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745679L },
                    { 1563703640101745880L, "day-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745680L },
                    { 1563703640101745881L, "day-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745681L },
                    { 1563703640101745882L, "day-13", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745682L },
                    { 1563703640101745883L, "day-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745683L },
                    { 1563703640101745884L, "day-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745684L },
                    { 1563703640101745885L, "day-16", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745685L },
                    { 1563703640101745886L, "day-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745686L },
                    { 1563703640101745887L, "day-18", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745687L },
                    { 1563703640101745888L, "day-19", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745688L },
                    { 1563703640101745889L, "day-20", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745689L },
                    { 1563703640101745890L, "day-21", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745690L },
                    { 1563703640101745891L, "day-22", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745691L },
                    { 1563703640101745892L, "day-23", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745692L },
                    { 1563703640101745893L, "day-24", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745693L },
                    { 1563703640101745894L, "day-25", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745694L },
                    { 1563703640101745895L, "day-26", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745695L },
                    { 1563703640101745896L, "day-27", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745696L },
                    { 1563703640101745897L, "day-28", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745697L },
                    { 1563703640101745898L, "day-29", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745698L },
                    { 1563703640101745899L, "day-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745699L },
                    { 1563703640101745900L, "day-31", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745700L },
                    { 1563703640101745913L, "day-after-tomorrow", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745713L },
                    { 1563703640101745914L, "day-before-yesterday", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745714L },
                    { 1563703640101745920L, "year-1990", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745720L },
                    { 1563703640101745921L, "year-1999", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745721L },
                    { 1563703640101745922L, "year-2000", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745722L },
                    { 1563703640101745923L, "year-2004", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745723L },
                    { 1563703640101745924L, "year-2024", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745724L },
                    { 1563703640101745925L, "year-2026", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745725L },
                    { 1563703640101745930L, "date-2000-01-01", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745730L },
                    { 1563703640101745931L, "date-2026-04-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745731L },
                    { 1563703640101745932L, "date-2024-12-24", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745732L },
                    { 1563703640101745940L, "ask-weekday", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745740L },
                    { 1563703640101745941L, "ask-date", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745741L },
                    { 1563703640101745942L, "ask-birthday", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640101745742L },
                    { 1563703640105940154L, "month-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939954L },
                    { 1563703640105940155L, "month-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939955L },
                    { 1563703640105940156L, "month-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939956L },
                    { 1563703640105940157L, "month-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939957L },
                    { 1563703640105940158L, "month-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939958L },
                    { 1563703640105940159L, "month-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939959L },
                    { 1563703640105940160L, "month-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939960L },
                    { 1563703640105940161L, "month-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939961L },
                    { 1563703640105940162L, "month-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939962L },
                    { 1563703640105940163L, "month-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939963L },
                    { 1563703640105940164L, "month-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939964L },
                    { 1563703640105940165L, "month-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939965L },
                    { 1563703640105940174L, "day-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939974L },
                    { 1563703640105940175L, "day-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939975L },
                    { 1563703640105940176L, "day-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939976L },
                    { 1563703640105940177L, "day-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939977L },
                    { 1563703640105940178L, "day-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939978L },
                    { 1563703640105940179L, "day-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939979L },
                    { 1563703640105940180L, "day-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939980L },
                    { 1563703640105940181L, "day-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939981L },
                    { 1563703640105940182L, "day-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939982L },
                    { 1563703640105940183L, "day-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939983L },
                    { 1563703640105940184L, "day-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939984L },
                    { 1563703640105940185L, "day-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939985L },
                    { 1563703640105940186L, "day-13", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939986L },
                    { 1563703640105940187L, "day-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939987L },
                    { 1563703640105940188L, "day-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939988L },
                    { 1563703640105940189L, "day-16", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939989L },
                    { 1563703640105940190L, "day-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939990L },
                    { 1563703640105940191L, "day-18", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939991L },
                    { 1563703640105940192L, "day-19", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939992L },
                    { 1563703640105940193L, "day-20", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939993L },
                    { 1563703640105940194L, "day-21", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939994L },
                    { 1563703640105940195L, "day-22", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939995L },
                    { 1563703640105940196L, "day-23", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939996L },
                    { 1563703640105940197L, "day-24", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939997L },
                    { 1563703640105940198L, "day-25", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939998L },
                    { 1563703640105940199L, "day-26", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105939999L },
                    { 1563703640105940200L, "day-27", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940000L },
                    { 1563703640105940201L, "day-28", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940001L },
                    { 1563703640105940202L, "day-29", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940002L },
                    { 1563703640105940203L, "day-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940003L },
                    { 1563703640105940204L, "day-31", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940004L },
                    { 1563703640105940217L, "day-after-tomorrow", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Adverb", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940017L },
                    { 1563703640105940218L, "day-before-yesterday", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Adverb", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940018L },
                    { 1563703640105940219L, "this-week", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940019L },
                    { 1563703640105940220L, "next-week", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940020L },
                    { 1563703640105940224L, "year-1990", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940024L },
                    { 1563703640105940225L, "year-1999", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940025L },
                    { 1563703640105940227L, "year-2004", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940027L },
                    { 1563703640105940228L, "year-2024", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940028L },
                    { 1563703640105940229L, "year-2026", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940029L },
                    { 1563703640105940234L, "date-2000-01-01", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940034L },
                    { 1563703640105940235L, "date-2026-04-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940035L },
                    { 1563703640105940236L, "date-2024-12-24", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940036L },
                    { 1563703640105940244L, "ask-weekday", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940044L },
                    { 1563703640105940245L, "ask-date", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940045L },
                    { 1563703640105940246L, "ask-birthday", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640105940046L },
                    { 1563703640110134448L, "hour-0", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134248L },
                    { 1563703640110134449L, "hour-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134249L },
                    { 1563703640110134450L, "hour-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134250L },
                    { 1563703640110134451L, "hour-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134251L },
                    { 1563703640110134452L, "hour-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134252L },
                    { 1563703640110134453L, "hour-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134253L },
                    { 1563703640110134454L, "hour-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134254L },
                    { 1563703640110134455L, "hour-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134255L },
                    { 1563703640110134456L, "hour-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134256L },
                    { 1563703640110134457L, "hour-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134257L },
                    { 1563703640110134458L, "hour-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134258L },
                    { 1563703640110134459L, "hour-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134259L },
                    { 1563703640110134460L, "hour-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134260L },
                    { 1563703640110134461L, "hour-13", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134261L },
                    { 1563703640110134462L, "hour-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134262L },
                    { 1563703640110134463L, "hour-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134263L },
                    { 1563703640110134464L, "hour-16", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134264L },
                    { 1563703640110134465L, "hour-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134265L },
                    { 1563703640110134466L, "hour-18", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134266L },
                    { 1563703640110134467L, "hour-19", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134267L },
                    { 1563703640110134468L, "hour-20", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134268L },
                    { 1563703640110134469L, "hour-21", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134269L },
                    { 1563703640110134470L, "hour-22", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134270L },
                    { 1563703640110134471L, "hour-23", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134271L },
                    { 1563703640110134478L, "minute-0", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134278L },
                    { 1563703640110134479L, "minute-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134279L },
                    { 1563703640110134480L, "minute-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134280L },
                    { 1563703640110134481L, "minute-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134281L },
                    { 1563703640110134482L, "minute-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134282L },
                    { 1563703640110134483L, "minute-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134283L },
                    { 1563703640110134484L, "minute-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134284L },
                    { 1563703640110134485L, "minute-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134285L },
                    { 1563703640110134486L, "minute-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134286L },
                    { 1563703640110134487L, "minute-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134287L },
                    { 1563703640110134488L, "minute-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134288L },
                    { 1563703640110134489L, "minute-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134289L },
                    { 1563703640110134490L, "minute-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134290L },
                    { 1563703640110134491L, "minute-13", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134291L },
                    { 1563703640110134492L, "minute-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134292L },
                    { 1563703640110134493L, "minute-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134293L },
                    { 1563703640110134494L, "minute-16", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134294L },
                    { 1563703640110134495L, "minute-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134295L },
                    { 1563703640110134496L, "minute-18", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134296L },
                    { 1563703640110134497L, "minute-19", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134297L },
                    { 1563703640110134498L, "minute-20", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134298L },
                    { 1563703640110134499L, "minute-21", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134299L },
                    { 1563703640110134500L, "minute-22", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134300L },
                    { 1563703640110134501L, "minute-23", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134301L },
                    { 1563703640110134502L, "minute-24", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134302L },
                    { 1563703640110134503L, "minute-25", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134303L },
                    { 1563703640110134504L, "minute-26", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134304L },
                    { 1563703640110134505L, "minute-27", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134305L },
                    { 1563703640110134506L, "minute-28", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134306L },
                    { 1563703640110134507L, "minute-29", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134307L },
                    { 1563703640110134508L, "minute-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134308L },
                    { 1563703640110134509L, "minute-31", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134309L },
                    { 1563703640110134510L, "minute-32", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134310L },
                    { 1563703640110134511L, "minute-33", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134311L },
                    { 1563703640110134512L, "minute-34", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134312L },
                    { 1563703640110134513L, "minute-35", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134313L },
                    { 1563703640110134514L, "minute-36", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134314L },
                    { 1563703640110134515L, "minute-37", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134315L },
                    { 1563703640110134516L, "minute-38", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134316L },
                    { 1563703640110134517L, "minute-39", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134317L },
                    { 1563703640110134518L, "minute-40", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134318L },
                    { 1563703640110134519L, "minute-41", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134319L },
                    { 1563703640110134520L, "minute-42", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134320L },
                    { 1563703640110134521L, "minute-43", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134321L },
                    { 1563703640110134522L, "minute-44", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134322L },
                    { 1563703640110134523L, "minute-45", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134323L },
                    { 1563703640110134524L, "minute-46", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134324L },
                    { 1563703640110134525L, "minute-47", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134325L },
                    { 1563703640110134526L, "minute-48", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134326L },
                    { 1563703640110134527L, "minute-49", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134327L },
                    { 1563703640110134528L, "minute-50", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134328L },
                    { 1563703640110134529L, "minute-51", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134329L },
                    { 1563703640110134530L, "minute-52", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134330L },
                    { 1563703640110134531L, "minute-53", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134331L },
                    { 1563703640110134532L, "minute-54", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134332L },
                    { 1563703640110134533L, "minute-55", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134333L },
                    { 1563703640110134534L, "minute-56", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134334L },
                    { 1563703640110134535L, "minute-57", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134335L },
                    { 1563703640110134536L, "minute-58", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134336L },
                    { 1563703640110134537L, "minute-59", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134337L },
                    { 1563703640110134548L, "time-01-05", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134348L },
                    { 1563703640110134549L, "time-04-09", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134349L },
                    { 1563703640110134550L, "time-07-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134350L },
                    { 1563703640110134551L, "time-09-45", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134351L },
                    { 1563703640110134552L, "time-10-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134352L },
                    { 1563703640110134553L, "time-13-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134353L },
                    { 1563703640110134554L, "time-14-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134354L },
                    { 1563703640110134555L, "time-23-59", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134355L },
                    { 1563703640110134558L, "ask-time", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134358L },
                    { 1563703640110134559L, "ask-start", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134359L },
                    { 1563703640110134560L, "ask-end", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134360L },
                    { 1563703640110134561L, "from-to", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134361L },
                    { 1563703640110134568L, "am", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134368L },
                    { 1563703640110134569L, "pm", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Noun", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640110134369L },
                    { 1563703640114328752L, "hour-0", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328552L },
                    { 1563703640114328753L, "hour-1", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328553L },
                    { 1563703640114328754L, "hour-2", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328554L },
                    { 1563703640114328755L, "hour-3", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328555L },
                    { 1563703640114328756L, "hour-4", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328556L },
                    { 1563703640114328757L, "hour-5", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328557L },
                    { 1563703640114328758L, "hour-6", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328558L },
                    { 1563703640114328759L, "hour-7", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328559L },
                    { 1563703640114328760L, "hour-8", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328560L },
                    { 1563703640114328761L, "hour-9", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328561L },
                    { 1563703640114328762L, "hour-10", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328562L },
                    { 1563703640114328763L, "hour-11", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328563L },
                    { 1563703640114328764L, "hour-12", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328564L },
                    { 1563703640114328765L, "hour-13", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328565L },
                    { 1563703640114328766L, "hour-14", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328566L },
                    { 1563703640114328767L, "hour-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328567L },
                    { 1563703640114328768L, "hour-16", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328568L },
                    { 1563703640114328769L, "hour-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328569L },
                    { 1563703640114328770L, "hour-18", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328570L },
                    { 1563703640114328771L, "hour-19", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328571L },
                    { 1563703640114328772L, "hour-20", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328572L },
                    { 1563703640114328773L, "hour-21", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328573L },
                    { 1563703640114328774L, "hour-22", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328574L },
                    { 1563703640114328775L, "hour-23", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328575L },
                    { 1563703640114328808L, "minute-26", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328608L },
                    { 1563703640114328809L, "minute-27", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328609L },
                    { 1563703640114328810L, "minute-28", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328610L },
                    { 1563703640114328811L, "minute-29", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328611L },
                    { 1563703640114328813L, "minute-31", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328613L },
                    { 1563703640114328814L, "minute-32", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328614L },
                    { 1563703640114328815L, "minute-33", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328615L },
                    { 1563703640114328816L, "minute-34", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328616L },
                    { 1563703640114328817L, "minute-35", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328617L },
                    { 1563703640114328818L, "minute-36", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328618L },
                    { 1563703640114328819L, "minute-37", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328619L },
                    { 1563703640114328820L, "minute-38", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328620L },
                    { 1563703640114328821L, "minute-39", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328621L },
                    { 1563703640114328823L, "minute-41", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328623L },
                    { 1563703640114328824L, "minute-42", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328624L },
                    { 1563703640114328825L, "minute-43", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328625L },
                    { 1563703640114328826L, "minute-44", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328626L },
                    { 1563703640114328827L, "minute-45", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328627L },
                    { 1563703640114328828L, "minute-46", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328628L },
                    { 1563703640114328829L, "minute-47", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328629L },
                    { 1563703640114328830L, "minute-48", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328630L },
                    { 1563703640114328831L, "minute-49", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328631L },
                    { 1563703640114328833L, "minute-51", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328633L },
                    { 1563703640114328834L, "minute-52", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328634L },
                    { 1563703640114328835L, "minute-53", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328635L },
                    { 1563703640114328836L, "minute-54", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328636L },
                    { 1563703640114328837L, "minute-55", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328637L },
                    { 1563703640114328838L, "minute-56", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328638L },
                    { 1563703640114328839L, "minute-57", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328639L },
                    { 1563703640114328840L, "minute-58", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328640L },
                    { 1563703640114328841L, "minute-59", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Numeral", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328641L },
                    { 1563703640114328852L, "time-01-05", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328652L },
                    { 1563703640114328853L, "time-04-09", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328653L },
                    { 1563703640114328854L, "time-07-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328654L },
                    { 1563703640114328855L, "time-09-45", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328655L },
                    { 1563703640114328856L, "time-10-15", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328656L },
                    { 1563703640114328857L, "time-13-17", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328657L },
                    { 1563703640114328858L, "time-14-30", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328658L },
                    { 1563703640114328859L, "time-23-59", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328659L },
                    { 1563703640114328862L, "ask-time", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328662L },
                    { 1563703640114328863L, "ask-start", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328663L },
                    { 1563703640114328864L, "ask-end", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328664L },
                    { 1563703640114328865L, "from-to", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Other", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328665L },
                    { 1563703640114328872L, "morning", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Adverb", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328672L },
                    { 1563703640114328873L, "afternoon", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Adverb", 0, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L, 1563703640114328673L }
                });

            migrationBuilder.InsertData(
                table: "vocabulary_sense_translations",
                columns: new[] { "id", "created_at", "locale", "meaning", "updated_at", "usage_note", "version", "vocabulary_sense_id" },
                values: new object[,]
                {
                    { 1563703640101746050L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 1.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745850L },
                    { 1563703640101746051L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 2.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745851L },
                    { 1563703640101746052L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 3.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745852L },
                    { 1563703640101746053L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 4.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745853L },
                    { 1563703640101746054L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 5.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745854L },
                    { 1563703640101746055L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 6.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745855L },
                    { 1563703640101746056L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 7.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745856L },
                    { 1563703640101746057L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 8.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745857L },
                    { 1563703640101746058L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 9.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745858L },
                    { 1563703640101746059L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 10.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745859L },
                    { 1563703640101746060L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 11.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745860L },
                    { 1563703640101746061L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 12.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745861L },
                    { 1563703640101746070L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 1 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745870L },
                    { 1563703640101746071L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 2 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745871L },
                    { 1563703640101746072L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 3 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745872L },
                    { 1563703640101746073L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 4 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745873L },
                    { 1563703640101746074L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 5 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745874L },
                    { 1563703640101746075L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 6 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745875L },
                    { 1563703640101746076L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 7 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745876L },
                    { 1563703640101746077L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 8 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745877L },
                    { 1563703640101746078L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 9 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745878L },
                    { 1563703640101746079L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 10 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745879L },
                    { 1563703640101746080L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 11 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745880L },
                    { 1563703640101746081L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 12 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745881L },
                    { 1563703640101746082L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 13 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745882L },
                    { 1563703640101746083L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 14 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745883L },
                    { 1563703640101746084L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 15 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745884L },
                    { 1563703640101746085L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 16 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745885L },
                    { 1563703640101746086L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 17 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745886L },
                    { 1563703640101746087L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 18 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745887L },
                    { 1563703640101746088L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 19 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745888L },
                    { 1563703640101746089L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 20 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745889L },
                    { 1563703640101746090L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 21 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745890L },
                    { 1563703640101746091L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 22 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745891L },
                    { 1563703640101746092L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 23 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745892L },
                    { 1563703640101746093L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 24 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745893L },
                    { 1563703640101746094L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 25 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745894L },
                    { 1563703640101746095L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 26 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745895L },
                    { 1563703640101746096L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 27 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745896L },
                    { 1563703640101746097L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 28 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745897L },
                    { 1563703640101746098L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 29 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745898L },
                    { 1563703640101746099L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 30 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745899L },
                    { 1563703640101746100L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 31 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745900L },
                    { 1563703640101746113L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày kia.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745913L },
                    { 1563703640101746114L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Hôm kia.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745914L },
                    { 1563703640101746120L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Năm 1990.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745920L },
                    { 1563703640101746121L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Năm 1999.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745921L },
                    { 1563703640101746122L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Năm 2000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745922L },
                    { 1563703640101746123L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Năm 2004.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745923L },
                    { 1563703640101746124L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Năm 2024.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745924L },
                    { 1563703640101746125L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Năm 2026.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745925L },
                    { 1563703640101746130L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc ngày 2000-01-01.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745930L },
                    { 1563703640101746131L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc ngày 2026-04-14.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745931L },
                    { 1563703640101746132L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc ngày 2024-12-24.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745932L },
                    { 1563703640101746140L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Hôm nay là thứ mấy?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745940L },
                    { 1563703640101746141L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Hôm nay là ngày mấy?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745941L },
                    { 1563703640101746142L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Sinh nhật bạn ngày nào?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745942L },
                    { 1563703640101746250L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "January.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745850L },
                    { 1563703640101746251L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "February.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745851L },
                    { 1563703640101746252L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "March.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745852L },
                    { 1563703640101746253L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "April.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745853L },
                    { 1563703640101746254L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "May.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745854L },
                    { 1563703640101746255L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "June.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745855L },
                    { 1563703640101746256L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "July.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745856L },
                    { 1563703640101746257L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "August.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745857L },
                    { 1563703640101746258L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "September.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745858L },
                    { 1563703640101746259L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "October.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745859L },
                    { 1563703640101746260L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "November.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745860L },
                    { 1563703640101746261L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "December.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745861L },
                    { 1563703640101746270L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 1 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745870L },
                    { 1563703640101746271L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 2 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745871L },
                    { 1563703640101746272L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 3 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745872L },
                    { 1563703640101746273L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 4 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745873L },
                    { 1563703640101746274L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 5 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745874L },
                    { 1563703640101746275L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 6 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745875L },
                    { 1563703640101746276L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 7 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745876L },
                    { 1563703640101746277L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 8 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745877L },
                    { 1563703640101746278L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 9 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745878L },
                    { 1563703640101746279L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 10 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745879L },
                    { 1563703640101746280L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 11 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745880L },
                    { 1563703640101746281L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 12 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745881L },
                    { 1563703640101746282L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 13 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745882L },
                    { 1563703640101746283L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 14 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745883L },
                    { 1563703640101746284L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 15 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745884L },
                    { 1563703640101746285L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 16 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745885L },
                    { 1563703640101746286L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 17 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745886L },
                    { 1563703640101746287L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 18 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745887L },
                    { 1563703640101746288L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 19 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745888L },
                    { 1563703640101746289L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 20 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745889L },
                    { 1563703640101746290L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 21 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745890L },
                    { 1563703640101746291L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 22 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745891L },
                    { 1563703640101746292L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 23 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745892L },
                    { 1563703640101746293L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 24 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745893L },
                    { 1563703640101746294L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 25 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745894L },
                    { 1563703640101746295L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 26 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745895L },
                    { 1563703640101746296L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 27 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745896L },
                    { 1563703640101746297L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 28 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745897L },
                    { 1563703640101746298L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 29 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745898L },
                    { 1563703640101746299L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 30 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745899L },
                    { 1563703640101746300L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 31 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745900L },
                    { 1563703640101746313L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The day after tomorrow.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745913L },
                    { 1563703640101746314L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The day before yesterday.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745914L },
                    { 1563703640101746320L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The year 1990.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745920L },
                    { 1563703640101746321L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The year 1999.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745921L },
                    { 1563703640101746322L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The year 2000.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745922L },
                    { 1563703640101746323L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The year 2004.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745923L },
                    { 1563703640101746324L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The year 2024.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745924L },
                    { 1563703640101746325L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The year 2026.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745925L },
                    { 1563703640101746330L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of the date 2000-01-01.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745930L },
                    { 1563703640101746331L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of the date 2026-04-14.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745931L },
                    { 1563703640101746332L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of the date 2024-12-24.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745932L },
                    { 1563703640101746340L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "What day of the week is it today?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745940L },
                    { 1563703640101746341L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "What is the date today?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745941L },
                    { 1563703640101746342L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "When is your birthday?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640101745942L },
                    { 1563703640105940354L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 1.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940154L },
                    { 1563703640105940355L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 2.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940155L },
                    { 1563703640105940356L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 3.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940156L },
                    { 1563703640105940357L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 4.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940157L },
                    { 1563703640105940358L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 5.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940158L },
                    { 1563703640105940359L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 6.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940159L },
                    { 1563703640105940360L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 7.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940160L },
                    { 1563703640105940361L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 8.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940161L },
                    { 1563703640105940362L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 9.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940162L },
                    { 1563703640105940363L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 10.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940163L },
                    { 1563703640105940364L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 11.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940164L },
                    { 1563703640105940365L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tháng 12.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940165L },
                    { 1563703640105940374L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 1 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940174L },
                    { 1563703640105940375L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 2 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940175L },
                    { 1563703640105940376L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 3 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940176L },
                    { 1563703640105940377L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 4 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940177L },
                    { 1563703640105940378L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 5 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940178L },
                    { 1563703640105940379L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 6 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940179L },
                    { 1563703640105940380L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 7 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940180L },
                    { 1563703640105940381L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 8 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940181L },
                    { 1563703640105940382L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 9 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940182L },
                    { 1563703640105940383L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 10 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940183L },
                    { 1563703640105940384L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 11 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940184L },
                    { 1563703640105940385L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 12 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940185L },
                    { 1563703640105940386L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 13 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940186L },
                    { 1563703640105940387L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 14 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940187L },
                    { 1563703640105940388L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 15 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940188L },
                    { 1563703640105940389L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 16 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940189L },
                    { 1563703640105940390L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 17 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940190L },
                    { 1563703640105940391L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 18 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940191L },
                    { 1563703640105940392L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 19 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940192L },
                    { 1563703640105940393L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 20 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940193L },
                    { 1563703640105940394L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 21 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940194L },
                    { 1563703640105940395L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 22 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940195L },
                    { 1563703640105940396L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 23 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940196L },
                    { 1563703640105940397L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 24 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940197L },
                    { 1563703640105940398L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 25 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940198L },
                    { 1563703640105940399L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 26 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940199L },
                    { 1563703640105940400L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 27 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940200L },
                    { 1563703640105940401L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 28 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940201L },
                    { 1563703640105940402L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 29 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940202L },
                    { 1563703640105940403L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 30 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940203L },
                    { 1563703640105940404L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày 31 trong tháng.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940204L },
                    { 1563703640105940417L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Ngày kia.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940217L },
                    { 1563703640105940418L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Hôm kia.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940218L },
                    { 1563703640105940419L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tuần này.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940219L },
                    { 1563703640105940420L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Tuần sau.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940220L },
                    { 1563703640105940424L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Năm 1990.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940224L },
                    { 1563703640105940425L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Năm 1999.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940225L },
                    { 1563703640105940427L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Năm 2004.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940227L },
                    { 1563703640105940428L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Năm 2024.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940228L },
                    { 1563703640105940429L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Năm 2026.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940229L },
                    { 1563703640105940434L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc ngày 2000-01-01.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940234L },
                    { 1563703640105940435L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc ngày 2026-04-14.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940235L },
                    { 1563703640105940436L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc ngày 2024-12-24.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940236L },
                    { 1563703640105940444L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Hôm nay là thứ mấy?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940244L },
                    { 1563703640105940445L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Hôm nay là ngày mấy?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940245L },
                    { 1563703640105940446L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Sinh nhật bạn ngày nào?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940246L },
                    { 1563703640105940554L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "January.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940154L },
                    { 1563703640105940555L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "February.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940155L },
                    { 1563703640105940556L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "March.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940156L },
                    { 1563703640105940557L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "April.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940157L },
                    { 1563703640105940558L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "May.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940158L },
                    { 1563703640105940559L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "June.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940159L },
                    { 1563703640105940560L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "July.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940160L },
                    { 1563703640105940561L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "August.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940161L },
                    { 1563703640105940562L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "September.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940162L },
                    { 1563703640105940563L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "October.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940163L },
                    { 1563703640105940564L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "November.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940164L },
                    { 1563703640105940565L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "December.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940165L },
                    { 1563703640105940574L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 1 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940174L },
                    { 1563703640105940575L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 2 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940175L },
                    { 1563703640105940576L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 3 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940176L },
                    { 1563703640105940577L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 4 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940177L },
                    { 1563703640105940578L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 5 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940178L },
                    { 1563703640105940579L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 6 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940179L },
                    { 1563703640105940580L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 7 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940180L },
                    { 1563703640105940581L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 8 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940181L },
                    { 1563703640105940582L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 9 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940182L },
                    { 1563703640105940583L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 10 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940183L },
                    { 1563703640105940584L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 11 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940184L },
                    { 1563703640105940585L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 12 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940185L },
                    { 1563703640105940586L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 13 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940186L },
                    { 1563703640105940587L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 14 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940187L },
                    { 1563703640105940588L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 15 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940188L },
                    { 1563703640105940589L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 16 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940189L },
                    { 1563703640105940590L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 17 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940190L },
                    { 1563703640105940591L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 18 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940191L },
                    { 1563703640105940592L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 19 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940192L },
                    { 1563703640105940593L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 20 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940193L },
                    { 1563703640105940594L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 21 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940194L },
                    { 1563703640105940595L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 22 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940195L },
                    { 1563703640105940596L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 23 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940196L },
                    { 1563703640105940597L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 24 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940197L },
                    { 1563703640105940598L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 25 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940198L },
                    { 1563703640105940599L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 26 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940199L },
                    { 1563703640105940600L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 27 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940200L },
                    { 1563703640105940601L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 28 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940201L },
                    { 1563703640105940602L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 29 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940202L },
                    { 1563703640105940603L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 30 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940203L },
                    { 1563703640105940604L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Day 31 of the month.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940204L },
                    { 1563703640105940617L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The day after tomorrow.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940217L },
                    { 1563703640105940618L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The day before yesterday.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940218L },
                    { 1563703640105940619L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "This week.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940219L },
                    { 1563703640105940620L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Next week.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940220L },
                    { 1563703640105940624L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The year 1990.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940224L },
                    { 1563703640105940625L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The year 1999.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940225L },
                    { 1563703640105940627L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The year 2004.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940227L },
                    { 1563703640105940628L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The year 2024.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940228L },
                    { 1563703640105940629L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "The year 2026.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940229L },
                    { 1563703640105940634L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of the date 2000-01-01.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940234L },
                    { 1563703640105940635L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of the date 2026-04-14.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940235L },
                    { 1563703640105940636L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of the date 2024-12-24.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940236L },
                    { 1563703640105940644L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "What day of the week is it today?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940244L },
                    { 1563703640105940645L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "What is the date today?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940245L },
                    { 1563703640105940646L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "When is your birthday?", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640105940246L },
                    { 1563703640110134648L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 0 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134448L },
                    { 1563703640110134649L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 1 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134449L },
                    { 1563703640110134650L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 2 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134450L },
                    { 1563703640110134651L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 3 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134451L },
                    { 1563703640110134652L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 4 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134452L },
                    { 1563703640110134653L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 5 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134453L },
                    { 1563703640110134654L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 6 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134454L },
                    { 1563703640110134655L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 7 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134455L },
                    { 1563703640110134656L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 8 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134456L },
                    { 1563703640110134657L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 9 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134457L },
                    { 1563703640110134658L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 10 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134458L },
                    { 1563703640110134659L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 11 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134459L },
                    { 1563703640110134660L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 12 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134460L },
                    { 1563703640110134661L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 13 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134461L },
                    { 1563703640110134662L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 14 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134462L },
                    { 1563703640110134663L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 15 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134463L },
                    { 1563703640110134664L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 16 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134464L },
                    { 1563703640110134665L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 17 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134465L },
                    { 1563703640110134666L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 18 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134466L },
                    { 1563703640110134667L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 19 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134467L },
                    { 1563703640110134668L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 20 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134468L },
                    { 1563703640110134669L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 21 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134469L },
                    { 1563703640110134670L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 22 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134470L },
                    { 1563703640110134671L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 23 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134471L },
                    { 1563703640110134678L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 0 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134478L },
                    { 1563703640110134679L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 1 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134479L },
                    { 1563703640110134680L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 2 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134480L },
                    { 1563703640110134681L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 3 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134481L },
                    { 1563703640110134682L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 4 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134482L },
                    { 1563703640110134683L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 5 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134483L },
                    { 1563703640110134684L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 6 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134484L },
                    { 1563703640110134685L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 7 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134485L },
                    { 1563703640110134686L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 8 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134486L },
                    { 1563703640110134687L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 9 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134487L },
                    { 1563703640110134688L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 10 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134488L },
                    { 1563703640110134689L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 11 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134489L },
                    { 1563703640110134690L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 12 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134490L },
                    { 1563703640110134691L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 13 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134491L },
                    { 1563703640110134692L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 14 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134492L },
                    { 1563703640110134693L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 15 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134493L },
                    { 1563703640110134694L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 16 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134494L },
                    { 1563703640110134695L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 17 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134495L },
                    { 1563703640110134696L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 18 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134496L },
                    { 1563703640110134697L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 19 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134497L },
                    { 1563703640110134698L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 20 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134498L },
                    { 1563703640110134699L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 21 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134499L },
                    { 1563703640110134700L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 22 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134500L },
                    { 1563703640110134701L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 23 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134501L },
                    { 1563703640110134702L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 24 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134502L },
                    { 1563703640110134703L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 25 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134503L },
                    { 1563703640110134704L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 26 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134504L },
                    { 1563703640110134705L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 27 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134505L },
                    { 1563703640110134706L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 28 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134506L },
                    { 1563703640110134707L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 29 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134507L },
                    { 1563703640110134708L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 30 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134508L },
                    { 1563703640110134709L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 31 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134509L },
                    { 1563703640110134710L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 32 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134510L },
                    { 1563703640110134711L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 33 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134511L },
                    { 1563703640110134712L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 34 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134512L },
                    { 1563703640110134713L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 35 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134513L },
                    { 1563703640110134714L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 36 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134514L },
                    { 1563703640110134715L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 37 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134515L },
                    { 1563703640110134716L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 38 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134516L },
                    { 1563703640110134717L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 39 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134517L },
                    { 1563703640110134718L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 40 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134518L },
                    { 1563703640110134719L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 41 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134519L },
                    { 1563703640110134720L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 42 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134520L },
                    { 1563703640110134721L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 43 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134521L },
                    { 1563703640110134722L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 44 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134522L },
                    { 1563703640110134723L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 45 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134523L },
                    { 1563703640110134724L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 46 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134524L },
                    { 1563703640110134725L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 47 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134525L },
                    { 1563703640110134726L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 48 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134526L },
                    { 1563703640110134727L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 49 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134527L },
                    { 1563703640110134728L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 50 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134528L },
                    { 1563703640110134729L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 51 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134529L },
                    { 1563703640110134730L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 52 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134530L },
                    { 1563703640110134731L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 53 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134531L },
                    { 1563703640110134732L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 54 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134532L },
                    { 1563703640110134733L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 55 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134533L },
                    { 1563703640110134734L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 56 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134534L },
                    { 1563703640110134735L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 57 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134535L },
                    { 1563703640110134736L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 58 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134536L },
                    { 1563703640110134737L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 59 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134537L },
                    { 1563703640110134748L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 01:05.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134548L },
                    { 1563703640110134749L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 04:09.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134549L },
                    { 1563703640110134750L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 07:30.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134550L },
                    { 1563703640110134751L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 09:45.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134551L },
                    { 1563703640110134752L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 10:15.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134552L },
                    { 1563703640110134753L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 13:17.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134553L },
                    { 1563703640110134754L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 14:30.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134554L },
                    { 1563703640110134755L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 23:59.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134555L },
                    { 1563703640110134758L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Bây giờ là mấy giờ?.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134558L },
                    { 1563703640110134759L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Mấy giờ bắt đầu?.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134559L },
                    { 1563703640110134760L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Mấy giờ kết thúc?.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134560L },
                    { 1563703640110134761L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Từ 9 giờ đến 17 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134561L },
                    { 1563703640110134768L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Trước buổi trưa.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134568L },
                    { 1563703640110134769L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Sau buổi trưa.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134569L },
                    { 1563703640110134848L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 0 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134448L },
                    { 1563703640110134849L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 1 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134449L },
                    { 1563703640110134850L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 2 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134450L },
                    { 1563703640110134851L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 3 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134451L },
                    { 1563703640110134852L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 4 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134452L },
                    { 1563703640110134853L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 5 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134453L },
                    { 1563703640110134854L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 6 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134454L },
                    { 1563703640110134855L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 7 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134455L },
                    { 1563703640110134856L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 8 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134456L },
                    { 1563703640110134857L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 9 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134457L },
                    { 1563703640110134858L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 10 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134458L },
                    { 1563703640110134859L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 11 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134459L },
                    { 1563703640110134860L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 12 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134460L },
                    { 1563703640110134861L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 13 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134461L },
                    { 1563703640110134862L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 14 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134462L },
                    { 1563703640110134863L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 15 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134463L },
                    { 1563703640110134864L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 16 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134464L },
                    { 1563703640110134865L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 17 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134465L },
                    { 1563703640110134866L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 18 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134466L },
                    { 1563703640110134867L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 19 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134467L },
                    { 1563703640110134868L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 20 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134468L },
                    { 1563703640110134869L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 21 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134469L },
                    { 1563703640110134870L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 22 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134470L },
                    { 1563703640110134871L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 23 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134471L },
                    { 1563703640110134878L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 0 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134478L },
                    { 1563703640110134879L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 1 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134479L },
                    { 1563703640110134880L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 2 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134480L },
                    { 1563703640110134881L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 3 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134481L },
                    { 1563703640110134882L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 4 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134482L },
                    { 1563703640110134883L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 5 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134483L },
                    { 1563703640110134884L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 6 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134484L },
                    { 1563703640110134885L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 7 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134485L },
                    { 1563703640110134886L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 8 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134486L },
                    { 1563703640110134887L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 9 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134487L },
                    { 1563703640110134888L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 10 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134488L },
                    { 1563703640110134889L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 11 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134489L },
                    { 1563703640110134890L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 12 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134490L },
                    { 1563703640110134891L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 13 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134491L },
                    { 1563703640110134892L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 14 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134492L },
                    { 1563703640110134893L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 15 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134493L },
                    { 1563703640110134894L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 16 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134494L },
                    { 1563703640110134895L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 17 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134495L },
                    { 1563703640110134896L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 18 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134496L },
                    { 1563703640110134897L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 19 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134497L },
                    { 1563703640110134898L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 20 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134498L },
                    { 1563703640110134899L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 21 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134499L },
                    { 1563703640110134900L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 22 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134500L },
                    { 1563703640110134901L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 23 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134501L },
                    { 1563703640110134902L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 24 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134502L },
                    { 1563703640110134903L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 25 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134503L },
                    { 1563703640110134904L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 26 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134504L },
                    { 1563703640110134905L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 27 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134505L },
                    { 1563703640110134906L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 28 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134506L },
                    { 1563703640110134907L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 29 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134507L },
                    { 1563703640110134908L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 30 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134508L },
                    { 1563703640110134909L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 31 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134509L },
                    { 1563703640110134910L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 32 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134510L },
                    { 1563703640110134911L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 33 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134511L },
                    { 1563703640110134912L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 34 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134512L },
                    { 1563703640110134913L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 35 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134513L },
                    { 1563703640110134914L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 36 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134514L },
                    { 1563703640110134915L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 37 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134515L },
                    { 1563703640110134916L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 38 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134516L },
                    { 1563703640110134917L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 39 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134517L },
                    { 1563703640110134918L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 40 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134518L },
                    { 1563703640110134919L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 41 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134519L },
                    { 1563703640110134920L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 42 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134520L },
                    { 1563703640110134921L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 43 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134521L },
                    { 1563703640110134922L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 44 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134522L },
                    { 1563703640110134923L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 45 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134523L },
                    { 1563703640110134924L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 46 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134524L },
                    { 1563703640110134925L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 47 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134525L },
                    { 1563703640110134926L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 48 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134526L },
                    { 1563703640110134927L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 49 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134527L },
                    { 1563703640110134928L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 50 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134528L },
                    { 1563703640110134929L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 51 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134529L },
                    { 1563703640110134930L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 52 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134530L },
                    { 1563703640110134931L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 53 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134531L },
                    { 1563703640110134932L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 54 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134532L },
                    { 1563703640110134933L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 55 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134533L },
                    { 1563703640110134934L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 56 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134534L },
                    { 1563703640110134935L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 57 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134535L },
                    { 1563703640110134936L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 58 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134536L },
                    { 1563703640110134937L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 59 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134537L },
                    { 1563703640110134948L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 01:05.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134548L },
                    { 1563703640110134949L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 04:09.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134549L },
                    { 1563703640110134950L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 07:30.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134550L },
                    { 1563703640110134951L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 09:45.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134551L },
                    { 1563703640110134952L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 10:15.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134552L },
                    { 1563703640110134953L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 13:17.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134553L },
                    { 1563703640110134954L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 14:30.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134554L },
                    { 1563703640110134955L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 23:59.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134555L },
                    { 1563703640110134958L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "What time is it now?.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134558L },
                    { 1563703640110134959L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "What time does it start?.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134559L },
                    { 1563703640110134960L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "What time does it end?.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134560L },
                    { 1563703640110134961L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "From 9 am to 5 pm.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134561L },
                    { 1563703640110134968L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Before noon.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134568L },
                    { 1563703640110134969L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "After noon.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640110134569L },
                    { 1563703640114328952L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 0 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328752L },
                    { 1563703640114328953L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 1 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328753L },
                    { 1563703640114328954L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 2 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328754L },
                    { 1563703640114328955L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 3 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328755L },
                    { 1563703640114328956L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 4 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328756L },
                    { 1563703640114328957L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 5 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328757L },
                    { 1563703640114328958L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 6 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328758L },
                    { 1563703640114328959L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 7 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328759L },
                    { 1563703640114328960L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 8 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328760L },
                    { 1563703640114328961L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 9 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328761L },
                    { 1563703640114328962L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 10 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328762L },
                    { 1563703640114328963L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 11 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328763L },
                    { 1563703640114328964L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 12 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328764L },
                    { 1563703640114328965L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 13 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328765L },
                    { 1563703640114328966L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 14 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328766L },
                    { 1563703640114328967L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 15 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328767L },
                    { 1563703640114328968L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 16 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328768L },
                    { 1563703640114328969L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 17 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328769L },
                    { 1563703640114328970L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 18 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328770L },
                    { 1563703640114328971L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 19 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328771L },
                    { 1563703640114328972L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 20 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328772L },
                    { 1563703640114328973L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 21 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328773L },
                    { 1563703640114328974L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 22 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328774L },
                    { 1563703640114328975L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Đúng 23 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328775L },
                    { 1563703640114329008L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 26 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328808L },
                    { 1563703640114329009L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 27 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328809L },
                    { 1563703640114329010L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 28 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328810L },
                    { 1563703640114329011L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 29 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328811L },
                    { 1563703640114329013L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 31 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328813L },
                    { 1563703640114329014L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 32 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328814L },
                    { 1563703640114329015L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 33 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328815L },
                    { 1563703640114329016L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 34 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328816L },
                    { 1563703640114329017L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 35 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328817L },
                    { 1563703640114329018L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 36 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328818L },
                    { 1563703640114329019L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 37 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328819L },
                    { 1563703640114329020L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 38 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328820L },
                    { 1563703640114329021L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 39 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328821L },
                    { 1563703640114329023L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 41 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328823L },
                    { 1563703640114329024L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 42 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328824L },
                    { 1563703640114329025L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 43 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328825L },
                    { 1563703640114329026L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 44 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328826L },
                    { 1563703640114329027L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 45 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328827L },
                    { 1563703640114329028L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 46 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328828L },
                    { 1563703640114329029L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 47 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328829L },
                    { 1563703640114329030L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 48 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328830L },
                    { 1563703640114329031L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 49 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328831L },
                    { 1563703640114329033L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 51 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328833L },
                    { 1563703640114329034L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 52 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328834L },
                    { 1563703640114329035L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 53 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328835L },
                    { 1563703640114329036L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 54 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328836L },
                    { 1563703640114329037L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 55 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328837L },
                    { 1563703640114329038L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 56 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328838L },
                    { 1563703640114329039L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 57 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328839L },
                    { 1563703640114329040L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 58 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328840L },
                    { 1563703640114329041L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Phút thứ 59 khi đọc giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328841L },
                    { 1563703640114329052L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 01:05.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328852L },
                    { 1563703640114329053L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 04:09.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328853L },
                    { 1563703640114329054L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 07:30.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328854L },
                    { 1563703640114329055L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 09:45.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328855L },
                    { 1563703640114329056L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 10:15.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328856L },
                    { 1563703640114329057L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 13:17.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328857L },
                    { 1563703640114329058L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 14:30.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328858L },
                    { 1563703640114329059L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Cách đọc giờ 23:59.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328859L },
                    { 1563703640114329062L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Bây giờ là mấy giờ?.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328862L },
                    { 1563703640114329063L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Mấy giờ bắt đầu?.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328863L },
                    { 1563703640114329064L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Mấy giờ kết thúc?.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328864L },
                    { 1563703640114329065L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Từ 9 giờ đến 17 giờ.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328865L },
                    { 1563703640114329072L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Vào buổi trước trưa.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328872L },
                    { 1563703640114329073L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "vi", "Vào buổi chiều.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328873L },
                    { 1563703640114329152L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 0 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328752L },
                    { 1563703640114329153L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 1 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328753L },
                    { 1563703640114329154L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 2 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328754L },
                    { 1563703640114329155L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 3 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328755L },
                    { 1563703640114329156L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 4 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328756L },
                    { 1563703640114329157L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 5 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328757L },
                    { 1563703640114329158L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 6 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328758L },
                    { 1563703640114329159L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 7 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328759L },
                    { 1563703640114329160L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 8 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328760L },
                    { 1563703640114329161L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 9 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328761L },
                    { 1563703640114329162L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 10 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328762L },
                    { 1563703640114329163L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 11 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328763L },
                    { 1563703640114329164L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 12 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328764L },
                    { 1563703640114329165L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 13 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328765L },
                    { 1563703640114329166L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 14 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328766L },
                    { 1563703640114329167L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 15 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328767L },
                    { 1563703640114329168L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 16 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328768L },
                    { 1563703640114329169L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 17 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328769L },
                    { 1563703640114329170L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 18 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328770L },
                    { 1563703640114329171L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 19 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328771L },
                    { 1563703640114329172L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 20 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328772L },
                    { 1563703640114329173L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 21 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328773L },
                    { 1563703640114329174L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 22 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328774L },
                    { 1563703640114329175L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Exactly 23 on the 24-hour clock.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328775L },
                    { 1563703640114329208L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 26 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328808L },
                    { 1563703640114329209L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 27 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328809L },
                    { 1563703640114329210L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 28 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328810L },
                    { 1563703640114329211L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 29 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328811L },
                    { 1563703640114329213L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 31 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328813L },
                    { 1563703640114329214L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 32 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328814L },
                    { 1563703640114329215L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 33 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328815L },
                    { 1563703640114329216L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 34 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328816L },
                    { 1563703640114329217L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 35 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328817L },
                    { 1563703640114329218L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 36 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328818L },
                    { 1563703640114329219L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 37 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328819L },
                    { 1563703640114329220L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 38 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328820L },
                    { 1563703640114329221L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 39 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328821L },
                    { 1563703640114329223L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 41 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328823L },
                    { 1563703640114329224L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 42 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328824L },
                    { 1563703640114329225L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 43 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328825L },
                    { 1563703640114329226L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 44 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328826L },
                    { 1563703640114329227L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 45 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328827L },
                    { 1563703640114329228L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 46 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328828L },
                    { 1563703640114329229L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 47 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328829L },
                    { 1563703640114329230L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 48 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328830L },
                    { 1563703640114329231L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 49 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328831L },
                    { 1563703640114329233L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 51 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328833L },
                    { 1563703640114329234L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 52 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328834L },
                    { 1563703640114329235L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 53 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328835L },
                    { 1563703640114329236L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 54 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328836L },
                    { 1563703640114329237L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 55 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328837L },
                    { 1563703640114329238L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 56 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328838L },
                    { 1563703640114329239L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 57 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328839L },
                    { 1563703640114329240L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 58 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328840L },
                    { 1563703640114329241L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Minute 59 when telling the time.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328841L },
                    { 1563703640114329252L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 01:05.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328852L },
                    { 1563703640114329253L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 04:09.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328853L },
                    { 1563703640114329254L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 07:30.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328854L },
                    { 1563703640114329255L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 09:45.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328855L },
                    { 1563703640114329256L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 10:15.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328856L },
                    { 1563703640114329257L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 13:17.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328857L },
                    { 1563703640114329258L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 14:30.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328858L },
                    { 1563703640114329259L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "Reading of 23:59.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328859L },
                    { 1563703640114329262L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "What time is it now?.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328862L },
                    { 1563703640114329263L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "What time does it start?.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328863L },
                    { 1563703640114329264L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "What time does it end?.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328864L },
                    { 1563703640114329265L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "From 9 am to 5 pm.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328865L },
                    { 1563703640114329272L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "In the late morning.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328872L },
                    { 1563703640114329273L, new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "en", "In the afternoon.", new DateTimeOffset(new DateTime(2026, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, 1L, 1563703640114328873L }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744740L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744741L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744742L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744743L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744744L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744745L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744746L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744750L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744751L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744752L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744753L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744754L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744755L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744756L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744757L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744758L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744759L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744760L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744761L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744770L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744771L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744772L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744773L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744774L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744775L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744776L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744777L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744778L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744779L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744780L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744781L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744782L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744783L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744784L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744785L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744786L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744787L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744788L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744789L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744790L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744791L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744792L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744793L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744794L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744795L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744796L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744797L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744798L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744799L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744800L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744810L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744811L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744812L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744813L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744814L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744815L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744816L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744820L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744821L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744822L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744823L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744824L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744825L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744830L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744831L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744832L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744840L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744841L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640101744842L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939044L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939045L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939046L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939047L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939048L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939049L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939050L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939054L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939055L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939056L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939057L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939058L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939059L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939060L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939061L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939062L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939063L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939064L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939065L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939074L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939075L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939076L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939077L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939078L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939079L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939080L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939081L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939082L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939083L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939084L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939085L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939086L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939087L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939088L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939089L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939090L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939091L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939092L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939093L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939094L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939095L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939096L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939097L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939098L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939099L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939100L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939101L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939102L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939103L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939104L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939114L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939115L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939116L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939117L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939118L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939119L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939120L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939124L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939125L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939126L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939127L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939128L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939129L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939134L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939135L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939136L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939144L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939145L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640105939146L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133348L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133349L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133350L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133351L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133352L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133353L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133354L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133355L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133356L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133357L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133358L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133359L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133360L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133361L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133362L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133363L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133364L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133365L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133366L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133367L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133368L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133369L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133370L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133371L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133378L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133379L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133380L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133381L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133382L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133383L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133384L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133385L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133386L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133387L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133388L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133389L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133390L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133391L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133392L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133393L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133394L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133395L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133396L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133397L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133398L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133399L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133400L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133401L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133402L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133403L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133404L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133405L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133406L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133407L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133408L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133409L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133410L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133411L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133412L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133413L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133414L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133415L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133416L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133417L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133418L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133419L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133420L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133421L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133422L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133423L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133424L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133425L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133426L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133427L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133428L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133429L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133430L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133431L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133432L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133433L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133434L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133435L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133436L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133437L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133448L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133449L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133450L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133451L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133452L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133453L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133454L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133455L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133458L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133459L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133460L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133461L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133468L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640110133469L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327652L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327653L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327654L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327655L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327656L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327657L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327658L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327659L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327660L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327661L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327662L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327663L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327664L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327665L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327666L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327667L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327668L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327669L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327670L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327671L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327672L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327673L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327674L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327675L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327682L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327683L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327684L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327685L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327686L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327687L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327688L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327689L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327690L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327691L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327692L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327693L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327694L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327695L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327696L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327697L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327698L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327699L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327700L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327701L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327702L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327703L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327704L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327705L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327706L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327707L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327708L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327709L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327710L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327711L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327712L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327713L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327714L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327715L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327716L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327717L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327718L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327719L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327720L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327721L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327722L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327723L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327724L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327725L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327726L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327727L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327728L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327729L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327730L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327731L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327732L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327733L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327734L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327735L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327736L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327737L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327738L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327739L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327740L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327741L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327752L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327753L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327754L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327755L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327756L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327757L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327758L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327759L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327762L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327763L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327764L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327765L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327772L);

            migrationBuilder.DeleteData(
                table: "learning_topic_items",
                keyColumn: "id",
                keyValue: 1563703640114327773L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640101745040L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640101745041L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640101745042L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640101745043L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640101745044L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640101745045L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640105939344L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640105939345L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640105939346L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640105939347L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640105939348L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640105939349L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640110133648L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640110133649L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640110133650L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640110133651L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640110133652L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640110133653L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640114327952L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640114327953L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640114327954L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640114327955L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640114327956L);

            migrationBuilder.DeleteData(
                table: "learning_topic_rules",
                keyColumn: "id",
                keyValue: 1563703640114327957L);

            migrationBuilder.DeleteData(
                table: "learning_topic_translations",
                keyColumn: "id",
                keyValue: 1563703640101744641L);

            migrationBuilder.DeleteData(
                table: "learning_topic_translations",
                keyColumn: "id",
                keyValue: 1563703640101744642L);

            migrationBuilder.DeleteData(
                table: "learning_topic_translations",
                keyColumn: "id",
                keyValue: 1563703640105938945L);

            migrationBuilder.DeleteData(
                table: "learning_topic_translations",
                keyColumn: "id",
                keyValue: 1563703640105938946L);

            migrationBuilder.DeleteData(
                table: "learning_topic_translations",
                keyColumn: "id",
                keyValue: 1563703640110133249L);

            migrationBuilder.DeleteData(
                table: "learning_topic_translations",
                keyColumn: "id",
                keyValue: 1563703640110133250L);

            migrationBuilder.DeleteData(
                table: "learning_topic_translations",
                keyColumn: "id",
                keyValue: 1563703640114327553L);

            migrationBuilder.DeleteData(
                table: "learning_topic_translations",
                keyColumn: "id",
                keyValue: 1563703640114327554L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640101746740L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640101746741L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640101746742L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640101746743L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640101746744L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640101746745L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640101746746L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640101746747L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640101746748L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640101746749L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640101746750L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640101746751L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640105941044L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640105941045L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640105941046L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640105941047L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640105941048L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640105941049L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640105941050L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640105941051L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640105941052L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640105941053L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640105941054L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640105941055L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640110135348L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640110135349L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640110135350L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640110135351L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640110135352L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640110135353L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640110135354L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640110135355L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640110135356L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640110135357L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640110135358L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640110135359L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640114329652L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640114329653L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640114329654L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640114329655L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640114329656L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640114329657L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640114329658L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640114329659L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640114329660L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640114329661L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640114329662L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rule_translations",
                keyColumn: "id",
                keyValue: 1563703640114329663L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746050L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746051L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746052L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746053L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746054L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746055L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746056L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746057L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746058L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746059L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746060L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746061L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746070L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746071L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746072L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746073L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746074L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746075L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746076L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746077L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746078L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746079L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746080L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746081L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746082L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746083L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746084L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746085L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746086L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746087L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746088L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746089L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746090L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746091L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746092L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746093L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746094L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746095L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746096L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746097L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746098L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746099L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746100L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746113L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746114L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746120L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746121L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746122L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746123L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746124L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746125L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746130L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746131L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746132L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746140L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746141L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746142L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746250L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746251L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746252L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746253L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746254L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746255L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746256L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746257L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746258L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746259L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746260L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746261L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746270L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746271L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746272L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746273L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746274L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746275L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746276L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746277L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746278L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746279L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746280L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746281L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746282L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746283L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746284L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746285L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746286L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746287L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746288L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746289L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746290L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746291L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746292L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746293L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746294L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746295L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746296L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746297L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746298L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746299L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746300L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746313L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746314L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746320L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746321L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746322L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746323L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746324L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746325L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746330L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746331L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746332L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746340L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746341L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640101746342L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940354L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940355L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940356L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940357L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940358L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940359L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940360L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940361L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940362L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940363L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940364L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940365L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940374L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940375L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940376L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940377L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940378L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940379L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940380L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940381L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940382L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940383L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940384L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940385L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940386L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940387L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940388L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940389L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940390L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940391L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940392L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940393L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940394L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940395L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940396L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940397L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940398L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940399L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940400L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940401L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940402L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940403L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940404L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940417L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940418L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940419L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940420L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940424L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940425L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940427L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940428L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940429L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940434L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940435L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940436L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940444L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940445L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940446L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940554L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940555L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940556L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940557L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940558L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940559L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940560L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940561L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940562L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940563L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940564L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940565L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940574L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940575L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940576L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940577L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940578L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940579L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940580L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940581L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940582L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940583L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940584L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940585L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940586L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940587L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940588L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940589L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940590L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940591L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940592L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940593L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940594L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940595L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940596L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940597L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940598L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940599L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940600L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940601L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940602L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940603L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940604L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940617L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940618L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940619L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940620L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940624L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940625L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940627L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940628L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940629L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940634L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940635L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940636L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940644L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940645L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640105940646L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134648L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134649L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134650L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134651L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134652L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134653L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134654L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134655L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134656L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134657L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134658L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134659L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134660L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134661L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134662L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134663L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134664L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134665L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134666L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134667L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134668L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134669L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134670L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134671L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134678L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134679L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134680L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134681L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134682L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134683L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134684L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134685L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134686L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134687L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134688L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134689L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134690L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134691L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134692L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134693L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134694L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134695L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134696L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134697L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134698L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134699L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134700L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134701L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134702L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134703L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134704L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134705L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134706L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134707L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134708L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134709L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134710L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134711L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134712L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134713L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134714L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134715L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134716L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134717L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134718L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134719L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134720L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134721L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134722L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134723L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134724L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134725L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134726L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134727L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134728L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134729L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134730L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134731L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134732L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134733L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134734L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134735L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134736L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134737L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134748L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134749L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134750L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134751L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134752L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134753L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134754L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134755L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134758L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134759L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134760L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134761L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134768L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134769L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134848L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134849L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134850L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134851L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134852L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134853L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134854L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134855L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134856L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134857L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134858L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134859L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134860L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134861L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134862L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134863L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134864L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134865L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134866L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134867L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134868L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134869L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134870L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134871L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134878L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134879L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134880L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134881L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134882L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134883L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134884L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134885L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134886L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134887L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134888L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134889L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134890L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134891L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134892L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134893L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134894L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134895L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134896L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134897L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134898L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134899L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134900L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134901L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134902L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134903L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134904L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134905L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134906L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134907L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134908L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134909L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134910L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134911L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134912L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134913L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134914L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134915L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134916L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134917L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134918L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134919L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134920L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134921L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134922L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134923L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134924L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134925L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134926L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134927L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134928L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134929L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134930L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134931L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134932L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134933L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134934L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134935L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134936L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134937L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134948L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134949L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134950L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134951L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134952L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134953L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134954L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134955L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134958L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134959L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134960L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134961L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134968L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640110134969L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328952L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328953L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328954L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328955L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328956L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328957L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328958L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328959L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328960L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328961L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328962L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328963L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328964L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328965L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328966L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328967L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328968L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328969L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328970L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328971L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328972L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328973L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328974L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114328975L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329008L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329009L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329010L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329011L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329013L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329014L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329015L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329016L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329017L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329018L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329019L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329020L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329021L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329023L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329024L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329025L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329026L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329027L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329028L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329029L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329030L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329031L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329033L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329034L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329035L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329036L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329037L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329038L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329039L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329040L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329041L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329052L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329053L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329054L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329055L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329056L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329057L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329058L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329059L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329062L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329063L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329064L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329065L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329072L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329073L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329152L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329153L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329154L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329155L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329156L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329157L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329158L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329159L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329160L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329161L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329162L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329163L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329164L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329165L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329166L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329167L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329168L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329169L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329170L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329171L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329172L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329173L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329174L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329175L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329208L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329209L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329210L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329211L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329213L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329214L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329215L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329216L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329217L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329218L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329219L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329220L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329221L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329223L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329224L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329225L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329226L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329227L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329228L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329229L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329230L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329231L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329233L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329234L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329235L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329236L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329237L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329238L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329239L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329240L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329241L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329252L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329253L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329254L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329255L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329256L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329257L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329258L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329259L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329262L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329263L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329264L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329265L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329272L);

            migrationBuilder.DeleteData(
                table: "vocabulary_sense_translations",
                keyColumn: "id",
                keyValue: 1563703640114329273L);

            migrationBuilder.DeleteData(
                table: "learning_topics",
                keyColumn: "id",
                keyValue: 1563703640101744640L);

            migrationBuilder.DeleteData(
                table: "learning_topics",
                keyColumn: "id",
                keyValue: 1563703640105938944L);

            migrationBuilder.DeleteData(
                table: "learning_topics",
                keyColumn: "id",
                keyValue: 1563703640110133248L);

            migrationBuilder.DeleteData(
                table: "learning_topics",
                keyColumn: "id",
                keyValue: 1563703640114327552L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640101746640L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640101746641L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640101746642L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640101746643L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640101746644L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640101746645L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640105940944L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640105940945L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640105940946L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640105940947L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640105940948L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640105940949L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640110135248L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640110135249L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640110135250L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640110135251L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640110135252L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640110135253L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640114329552L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640114329553L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640114329554L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640114329555L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640114329556L);

            migrationBuilder.DeleteData(
                table: "pronunciation_rules",
                keyColumn: "id",
                keyValue: 1563703640114329557L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745850L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745851L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745852L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745853L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745854L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745855L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745856L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745857L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745858L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745859L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745860L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745861L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745870L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745871L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745872L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745873L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745874L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745875L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745876L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745877L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745878L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745879L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745880L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745881L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745882L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745883L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745884L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745885L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745886L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745887L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745888L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745889L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745890L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745891L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745892L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745893L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745894L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745895L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745896L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745897L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745898L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745899L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745900L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745913L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745914L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745920L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745921L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745922L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745923L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745924L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745925L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745930L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745931L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745932L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745940L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745941L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640101745942L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940154L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940155L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940156L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940157L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940158L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940159L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940160L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940161L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940162L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940163L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940164L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940165L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940174L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940175L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940176L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940177L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940178L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940179L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940180L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940181L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940182L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940183L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940184L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940185L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940186L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940187L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940188L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940189L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940190L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940191L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940192L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940193L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940194L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940195L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940196L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940197L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940198L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940199L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940200L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940201L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940202L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940203L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940204L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940217L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940218L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940219L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940220L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940224L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940225L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940227L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940228L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940229L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940234L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940235L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940236L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940244L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940245L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640105940246L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134448L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134449L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134450L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134451L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134452L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134453L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134454L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134455L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134456L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134457L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134458L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134459L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134460L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134461L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134462L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134463L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134464L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134465L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134466L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134467L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134468L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134469L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134470L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134471L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134478L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134479L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134480L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134481L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134482L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134483L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134484L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134485L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134486L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134487L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134488L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134489L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134490L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134491L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134492L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134493L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134494L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134495L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134496L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134497L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134498L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134499L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134500L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134501L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134502L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134503L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134504L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134505L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134506L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134507L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134508L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134509L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134510L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134511L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134512L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134513L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134514L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134515L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134516L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134517L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134518L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134519L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134520L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134521L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134522L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134523L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134524L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134525L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134526L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134527L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134528L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134529L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134530L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134531L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134532L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134533L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134534L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134535L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134536L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134537L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134548L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134549L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134550L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134551L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134552L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134553L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134554L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134555L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134558L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134559L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134560L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134561L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134568L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640110134569L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328752L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328753L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328754L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328755L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328756L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328757L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328758L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328759L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328760L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328761L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328762L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328763L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328764L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328765L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328766L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328767L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328768L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328769L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328770L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328771L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328772L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328773L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328774L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328775L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328808L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328809L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328810L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328811L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328813L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328814L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328815L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328816L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328817L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328818L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328819L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328820L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328821L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328823L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328824L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328825L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328826L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328827L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328828L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328829L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328830L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328831L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328833L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328834L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328835L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328836L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328837L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328838L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328839L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328840L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328841L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328852L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328853L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328854L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328855L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328856L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328857L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328858L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328859L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328862L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328863L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328864L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328865L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328872L);

            migrationBuilder.DeleteData(
                table: "vocabulary_senses",
                keyColumn: "id",
                keyValue: 1563703640114328873L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745650L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745651L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745652L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745653L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745654L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745655L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745656L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745657L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745658L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745659L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745660L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745661L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745670L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745671L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745672L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745673L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745674L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745675L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745676L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745677L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745678L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745679L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745680L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745681L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745682L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745683L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745684L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745685L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745686L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745687L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745688L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745689L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745690L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745691L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745692L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745693L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745694L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745695L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745696L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745697L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745698L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745699L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745700L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745713L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745714L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745720L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745721L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745722L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745723L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745724L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745725L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745730L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745731L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745732L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745740L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745741L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640101745742L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939954L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939955L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939956L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939957L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939958L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939959L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939960L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939961L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939962L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939963L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939964L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939965L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939974L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939975L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939976L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939977L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939978L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939979L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939980L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939981L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939982L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939983L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939984L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939985L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939986L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939987L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939988L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939989L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939990L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939991L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939992L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939993L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939994L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939995L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939996L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939997L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939998L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105939999L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940000L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940001L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940002L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940003L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940004L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940017L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940018L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940019L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940020L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940024L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940025L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940027L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940028L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940029L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940034L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940035L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940036L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940044L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940045L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640105940046L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134248L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134249L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134250L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134251L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134252L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134253L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134254L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134255L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134256L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134257L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134258L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134259L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134260L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134261L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134262L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134263L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134264L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134265L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134266L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134267L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134268L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134269L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134270L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134271L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134278L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134279L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134280L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134281L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134282L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134283L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134284L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134285L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134286L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134287L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134288L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134289L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134290L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134291L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134292L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134293L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134294L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134295L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134296L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134297L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134298L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134299L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134300L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134301L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134302L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134303L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134304L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134305L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134306L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134307L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134308L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134309L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134310L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134311L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134312L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134313L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134314L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134315L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134316L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134317L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134318L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134319L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134320L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134321L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134322L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134323L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134324L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134325L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134326L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134327L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134328L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134329L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134330L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134331L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134332L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134333L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134334L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134335L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134336L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134337L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134348L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134349L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134350L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134351L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134352L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134353L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134354L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134355L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134358L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134359L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134360L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134361L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134368L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640110134369L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328552L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328553L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328554L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328555L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328556L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328557L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328558L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328559L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328560L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328561L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328562L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328563L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328564L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328565L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328566L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328567L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328568L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328569L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328570L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328571L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328572L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328573L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328574L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328575L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328608L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328609L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328610L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328611L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328613L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328614L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328615L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328616L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328617L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328618L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328619L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328620L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328621L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328623L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328624L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328625L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328626L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328627L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328628L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328629L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328630L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328631L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328633L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328634L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328635L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328636L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328637L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328638L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328639L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328640L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328641L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328652L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328653L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328654L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328655L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328656L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328657L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328658L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328659L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328662L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328663L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328664L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328665L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328672L);

            migrationBuilder.DeleteData(
                table: "vocabulary_entries",
                keyColumn: "id",
                keyValue: 1563703640114328673L);
        }
    }
}
