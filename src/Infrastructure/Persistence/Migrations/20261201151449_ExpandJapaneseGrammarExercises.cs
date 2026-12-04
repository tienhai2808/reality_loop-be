using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ExpandJapaneseGrammarExercises : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "grammar_exercises",
                columns: new[] { "id", "code", "correct_option_index", "created_at", "grammar_point_id", "is_published", "options", "prompt", "sort_order", "updated_at", "version" },
                values: new object[,]
                {
                    { 1563703640089161728L, "fill-0", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193718L, true, new[] { "に", "を", "の", "へ" }, "わたしは六時{blank}起きます。", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161729L, "fill-1", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193718L, true, new[] { "を", "の", "へ", "に" }, "わたしは七時半{blank}朝ご飯を食べます。", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161730L, "fill-2", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193718L, true, new[] { "の", "へ", "に", "を" }, "わたしは八時{blank}家を出ます。", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161731L, "fill-3", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193718L, true, new[] { "へ", "に", "を", "の" }, "わたしは九時{blank}仕事を始めます。", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161732L, "fill-4", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193718L, true, new[] { "に", "を", "の", "へ" }, "わたしは十二時{blank}昼ご飯を食べます。", 4, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161733L, "fill-5", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193718L, true, new[] { "を", "の", "へ", "に" }, "わたしは三時{blank}友達に会います。", 5, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161734L, "fill-6", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193718L, true, new[] { "の", "へ", "に", "を" }, "わたしは五時{blank}仕事が終わります。", 6, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161735L, "fill-7", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193718L, true, new[] { "へ", "に", "を", "の" }, "わたしは六時半{blank}晩ご飯を食べます。", 7, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161736L, "fill-8", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193718L, true, new[] { "に", "を", "の", "へ" }, "わたしは八時半{blank}日本語を勉強します。", 8, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161737L, "fill-9", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193718L, true, new[] { "を", "の", "へ", "に" }, "わたしは十一時{blank}寝ます。", 9, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161738L, "fill-10", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193719L, true, new[] { "を", "の", "で", "に" }, "わたしは図書館{blank}本を読みます。", 10, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161739L, "fill-11", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193719L, true, new[] { "の", "で", "に", "を" }, "わたしは食堂{blank}昼ご飯を食べます。", 11, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161740L, "fill-12", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193719L, true, new[] { "で", "に", "を", "の" }, "わたしは公園{blank}テニスをします。", 12, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161741L, "fill-13", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193719L, true, new[] { "に", "を", "の", "で" }, "わたしは台所{blank}料理をします。", 13, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161742L, "fill-14", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193719L, true, new[] { "を", "の", "で", "に" }, "わたしは教室{blank}日本語を勉強します。", 14, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161743L, "fill-15", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193719L, true, new[] { "の", "で", "に", "を" }, "わたしは会社{blank}働きます。", 15, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161744L, "fill-16", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193719L, true, new[] { "で", "に", "を", "の" }, "わたしはスーパー{blank}野菜を買います。", 16, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161745L, "fill-17", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193719L, true, new[] { "に", "を", "の", "で" }, "わたしは駅{blank}友達を待ちます。", 17, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161746L, "fill-18", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193719L, true, new[] { "を", "の", "で", "に" }, "わたしは家{blank}映画を見ます。", 18, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161747L, "fill-19", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193719L, true, new[] { "の", "で", "に", "を" }, "わたしはプール{blank}泳ぎます。", 19, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161748L, "fill-20", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193720L, true, new[] { "あります", "います", "ありません", "いません" }, "机の上に本が{blank}。", 20, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161749L, "fill-21", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193720L, true, new[] { "います", "ありません", "いません", "あります" }, "部屋に椅子が{blank}。", 21, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161750L, "fill-22", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193720L, true, new[] { "ありません", "いません", "あります", "います" }, "庭に木が{blank}。", 22, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161751L, "fill-23", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193720L, true, new[] { "いません", "あります", "います", "ありません" }, "駅の前に銀行が{blank}。", 23, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161752L, "fill-24", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193720L, true, new[] { "あります", "います", "ありません", "いません" }, "かばんの中に財布が{blank}。", 24, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161753L, "fill-25", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193720L, true, new[] { "います", "ありません", "いません", "あります" }, "冷蔵庫に牛乳が{blank}。", 25, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161754L, "fill-26", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193720L, true, new[] { "ありません", "いません", "あります", "います" }, "学校の近くに公園が{blank}。", 26, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161755L, "fill-27", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193720L, true, new[] { "いません", "あります", "います", "ありません" }, "箱の中に時計が{blank}。", 27, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161756L, "fill-28", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193720L, true, new[] { "あります", "います", "ありません", "いません" }, "窓のそばに花が{blank}。", 28, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161757L, "fill-29", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193720L, true, new[] { "います", "ありません", "いません", "あります" }, "棚の上に写真が{blank}。", 29, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161758L, "fill-30", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193721L, true, new[] { "いません", "ありません", "います", "あります" }, "教室に先生が{blank}。", 30, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161759L, "fill-31", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193721L, true, new[] { "ありません", "います", "あります", "いません" }, "公園に子どもが{blank}。", 31, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161760L, "fill-32", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193721L, true, new[] { "います", "あります", "いません", "ありません" }, "庭に猫が{blank}。", 32, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161761L, "fill-33", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193721L, true, new[] { "あります", "いません", "ありません", "います" }, "家に母が{blank}。", 33, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161762L, "fill-34", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193721L, true, new[] { "いません", "ありません", "います", "あります" }, "駅の前に友達が{blank}。", 34, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161763L, "fill-35", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193721L, true, new[] { "ありません", "います", "あります", "いません" }, "池に魚が{blank}。", 35, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161764L, "fill-36", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193721L, true, new[] { "います", "あります", "いません", "ありません" }, "木の上に鳥が{blank}。", 36, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161765L, "fill-37", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193721L, true, new[] { "あります", "いません", "ありません", "います" }, "動物園に象が{blank}。", 37, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161766L, "fill-38", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193721L, true, new[] { "いません", "ありません", "います", "あります" }, "図書館に学生が{blank}。", 38, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161767L, "fill-39", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640068193721L, true, new[] { "ありません", "います", "あります", "いません" }, "部屋に妹が{blank}。", 39, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161768L, "fill-40", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386512L, true, new[] { "おもしろい", "おもしろな", "おもしろく", "おもしろかった" }, "この本は{blank}です。", 40, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161769L, "fill-41", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386512L, true, new[] { "おいしな", "おいしく", "おいしかった", "おいしい" }, "この料理は{blank}です。", 41, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161770L, "fill-42", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386512L, true, new[] { "寒く", "寒かった", "寒い", "寒な" }, "今日は{blank}です。", 42, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161771L, "fill-43", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386512L, true, new[] { "広かった", "広い", "広な", "広く" }, "この部屋は{blank}です。", 43, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161772L, "fill-44", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386512L, true, new[] { "重い", "重な", "重く", "重かった" }, "このかばんは{blank}です。", 44, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161773L, "fill-45", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386512L, true, new[] { "安な", "安く", "安かった", "安い" }, "このシャツは{blank}です。", 45, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161774L, "fill-46", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386512L, true, new[] { "長く", "長かった", "長い", "長な" }, "この道は{blank}です。", 46, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161775L, "fill-47", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386512L, true, new[] { "難しかった", "難しい", "難しな", "難しく" }, "この問題は{blank}です。", 47, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161776L, "fill-48", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386512L, true, new[] { "新しい", "新しな", "新しく", "新しかった" }, "この店は{blank}です。", 48, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161777L, "fill-49", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386512L, true, new[] { "いな", "いく", "いかった", "いい" }, "この公園は{blank}です。", 49, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161778L, "fill-50", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386513L, true, new[] { "おもしろかった", "おもしろくなかった", "おもしろくない", "おもしろい" }, "この本は{blank}です。", 50, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161779L, "fill-51", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386513L, true, new[] { "おいしくなかった", "おいしくない", "おいしい", "おいしかった" }, "この料理は{blank}です。", 51, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161780L, "fill-52", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386513L, true, new[] { "寒くない", "寒い", "寒かった", "寒くなかった" }, "今日は{blank}です。", 52, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161781L, "fill-53", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386513L, true, new[] { "広い", "広かった", "広くなかった", "広くない" }, "この部屋は{blank}です。", 53, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161782L, "fill-54", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386513L, true, new[] { "重かった", "重くなかった", "重くない", "重い" }, "このかばんは{blank}です。", 54, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161783L, "fill-55", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386513L, true, new[] { "安くなかった", "安くない", "安い", "安かった" }, "このシャツは{blank}です。", 55, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161784L, "fill-56", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386513L, true, new[] { "長くない", "長い", "長かった", "長くなかった" }, "この道は{blank}です。", 56, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161785L, "fill-57", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386513L, true, new[] { "難しい", "難しかった", "難しくなかった", "難しくない" }, "この問題は{blank}です。", 57, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161786L, "fill-58", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386513L, true, new[] { "新しかった", "新しくなかった", "新しくない", "新しい" }, "この店は{blank}です。", 58, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161787L, "fill-59", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386513L, true, new[] { "よくなかった", "よくない", "いい", "よかった" }, "この公園は{blank}です。", 59, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161788L, "fill-60", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386514L, true, new[] { "おもしろかった", "おもしろくなかった", "おもしろい", "おもしろくない" }, "昨日、この本は{blank}です。", 60, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161789L, "fill-61", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386514L, true, new[] { "おいしかった", "おいしい", "おいしくない", "おいしくなかった" }, "昨日、この料理は{blank}です。", 61, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161790L, "fill-62", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386514L, true, new[] { "寒い", "寒くない", "寒かった", "寒くなかった" }, "昨日は{blank}です。", 62, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161791L, "fill-63", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386514L, true, new[] { "広くない", "広くなかった", "広かった", "広い" }, "昨日、この部屋は{blank}です。", 63, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161792L, "fill-64", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386514L, true, new[] { "重かった", "重くなかった", "重い", "重くない" }, "昨日、このかばんは{blank}です。", 64, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161793L, "fill-65", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386514L, true, new[] { "安かった", "安い", "安くない", "安くなかった" }, "昨日、このシャツは{blank}です。", 65, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161794L, "fill-66", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386514L, true, new[] { "長い", "長くない", "長かった", "長くなかった" }, "昨日、この道は{blank}です。", 66, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161795L, "fill-67", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386514L, true, new[] { "難しくない", "難しくなかった", "難しかった", "難しい" }, "昨日、この問題は{blank}です。", 67, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161796L, "fill-68", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386514L, true, new[] { "新しかった", "新しくなかった", "新しい", "新しくない" }, "昨日、この店は{blank}です。", 68, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161797L, "fill-69", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386514L, true, new[] { "よかった", "いい", "よくない", "よくなかった" }, "昨日、この公園は{blank}です。", 69, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161798L, "fill-70", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386515L, true, new[] { "いです", "くないです", "です", "なです" }, "この部屋は静か{blank}。", 70, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161799L, "fill-71", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386515L, true, new[] { "だ", "な", "い", "く" }, "これはにぎやか{blank}町です。", 71, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161800L, "fill-72", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386515L, true, new[] { "です", "なです", "いです", "くないです" }, "この駅は便利{blank}。", 72, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161801L, "fill-73", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386515L, true, new[] { "い", "く", "だ", "な" }, "これはきれい{blank}庭です。", 73, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161802L, "fill-74", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386515L, true, new[] { "いです", "くないです", "です", "なです" }, "田中さんは親切{blank}。", 74, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161803L, "fill-75", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386515L, true, new[] { "だ", "な", "い", "く" }, "これは有名{blank}歌です。", 75, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161804L, "fill-76", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386515L, true, new[] { "です", "なです", "いです", "くないです" }, "妹は元気{blank}。", 76, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161805L, "fill-77", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386515L, true, new[] { "い", "く", "だ", "な" }, "これは暇{blank}日です。", 77, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161806L, "fill-78", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386515L, true, new[] { "いです", "くないです", "です", "なです" }, "この問題は簡単{blank}。", 78, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161807L, "fill-79", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386515L, true, new[] { "だ", "な", "い", "く" }, "こちらは正直{blank}人です。", 79, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161808L, "fill-80", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386516L, true, new[] { "新しい", "新しな", "新しく", "新しだ" }, "これは{blank}車です。", 80, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161809L, "fill-81", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386516L, true, new[] { "静かい", "静かく", "静かだ", "静かな" }, "これは{blank}部屋です。", 81, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161810L, "fill-82", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386516L, true, new[] { "高く", "高だ", "高い", "高な" }, "これは{blank}山です。", 82, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161811L, "fill-83", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386516L, true, new[] { "便利だ", "便利な", "便利い", "便利く" }, "これは{blank}店です。", 83, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161812L, "fill-84", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386516L, true, new[] { "おいしい", "おいしな", "おいしく", "おいしだ" }, "これは{blank}パンです。", 84, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161813L, "fill-85", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386516L, true, new[] { "きれいい", "きれいく", "きれいだ", "きれいな" }, "これは{blank}花です。", 85, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161814L, "fill-86", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386516L, true, new[] { "小さく", "小さだ", "小さい", "小さな" }, "これは{blank}かばんです。", 86, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161815L, "fill-87", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386516L, true, new[] { "親切だ", "親切な", "親切い", "親切く" }, "こちらは{blank}先生です。", 87, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161816L, "fill-88", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386516L, true, new[] { "忙しい", "忙しな", "忙しく", "忙しだ" }, "こちらは{blank}人です。", 88, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161817L, "fill-89", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386516L, true, new[] { "にぎやかい", "にぎやかく", "にぎやかだ", "にぎやかな" }, "これは{blank}町です。", 89, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161818L, "fill-90", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386517L, true, new[] { "好きな", "好きく", "好き", "嫌い" }, "わたしは猫が{blank}です。", 90, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161819L, "fill-91", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386517L, true, new[] { "嫌いく", "嫌い", "好き", "嫌いな" }, "わたしは魚が{blank}です。", 91, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161820L, "fill-92", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386517L, true, new[] { "好き", "嫌い", "好きな", "好きく" }, "わたしは音楽が{blank}です。", 92, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161821L, "fill-93", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386517L, true, new[] { "好き", "嫌いな", "嫌いく", "嫌い" }, "わたしは雨が{blank}です。", 93, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161822L, "fill-94", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386517L, true, new[] { "好きな", "好きく", "好き", "嫌い" }, "わたしは映画が{blank}です。", 94, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161823L, "fill-95", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386517L, true, new[] { "嫌いく", "嫌い", "好き", "嫌いな" }, "わたしは虫が{blank}です。", 95, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161824L, "fill-96", 0, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386517L, true, new[] { "好き", "嫌い", "好きな", "好きく" }, "わたしは野菜が{blank}です。", 96, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161825L, "fill-97", 3, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386517L, true, new[] { "好き", "嫌いな", "嫌いく", "嫌い" }, "わたしは寒い天気が{blank}です。", 97, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161826L, "fill-98", 2, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386517L, true, new[] { "好きな", "好きく", "好き", "嫌い" }, "わたしは日本語が{blank}です。", 98, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161827L, "fill-99", 1, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1563703640072386517L, true, new[] { "嫌いく", "嫌い", "好き", "嫌いな" }, "わたしはうるさい音が{blank}です。", 99, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L }
                });

            migrationBuilder.InsertData(
                table: "grammar_exercise_translations",
                columns: new[] { "id", "created_at", "explanation", "grammar_exercise_id", "instruction", "locale", "updated_at", "version" },
                values: new object[,]
                {
                    { 1563703640089161928L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "六時 là một giờ cụ thể. に đứng sau giờ để chỉ thời điểm hành động xảy ra. Câu hoàn chỉnh là わたしは六時に起きます。", 1563703640089161728L, "Chọn trợ từ đánh dấu thời điểm xác định của hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161929L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "六時 is a specific clock time. に follows it to mark when the action takes place. The completed sentence is わたしは六時に起きます。", 1563703640089161728L, "Choose the particle marking the specific time of the action.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161930L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "七時半 là một giờ cụ thể. に đứng sau giờ để chỉ thời điểm hành động xảy ra. Câu hoàn chỉnh là わたしは七時半に朝ご飯を食べます。", 1563703640089161729L, "Chọn trợ từ đánh dấu thời điểm xác định của hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161931L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "七時半 is a specific clock time. に follows it to mark when the action takes place. The completed sentence is わたしは七時半に朝ご飯を食べます。", 1563703640089161729L, "Choose the particle marking the specific time of the action.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161932L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "八時 là một giờ cụ thể. に đứng sau giờ để chỉ thời điểm hành động xảy ra. Câu hoàn chỉnh là わたしは八時に家を出ます。", 1563703640089161730L, "Chọn trợ từ đánh dấu thời điểm xác định của hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161933L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "八時 is a specific clock time. に follows it to mark when the action takes place. The completed sentence is わたしは八時に家を出ます。", 1563703640089161730L, "Choose the particle marking the specific time of the action.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161934L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "九時 là một giờ cụ thể. に đứng sau giờ để chỉ thời điểm hành động xảy ra. Câu hoàn chỉnh là わたしは九時に仕事を始めます。", 1563703640089161731L, "Chọn trợ từ đánh dấu thời điểm xác định của hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161935L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "九時 is a specific clock time. に follows it to mark when the action takes place. The completed sentence is わたしは九時に仕事を始めます。", 1563703640089161731L, "Choose the particle marking the specific time of the action.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161936L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "十二時 là một giờ cụ thể. に đứng sau giờ để chỉ thời điểm hành động xảy ra. Câu hoàn chỉnh là わたしは十二時に昼ご飯を食べます。", 1563703640089161732L, "Chọn trợ từ đánh dấu thời điểm xác định của hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161937L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "十二時 is a specific clock time. に follows it to mark when the action takes place. The completed sentence is わたしは十二時に昼ご飯を食べます。", 1563703640089161732L, "Choose the particle marking the specific time of the action.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161938L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "三時 là một giờ cụ thể. に đứng sau giờ để chỉ thời điểm hành động xảy ra. Câu hoàn chỉnh là わたしは三時に友達に会います。", 1563703640089161733L, "Chọn trợ từ đánh dấu thời điểm xác định của hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161939L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "三時 is a specific clock time. に follows it to mark when the action takes place. The completed sentence is わたしは三時に友達に会います。", 1563703640089161733L, "Choose the particle marking the specific time of the action.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161940L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "五時 là một giờ cụ thể. に đứng sau giờ để chỉ thời điểm hành động xảy ra. Câu hoàn chỉnh là わたしは五時に仕事が終わります。", 1563703640089161734L, "Chọn trợ từ đánh dấu thời điểm xác định của hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161941L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "五時 is a specific clock time. に follows it to mark when the action takes place. The completed sentence is わたしは五時に仕事が終わります。", 1563703640089161734L, "Choose the particle marking the specific time of the action.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161942L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "六時半 là một giờ cụ thể. に đứng sau giờ để chỉ thời điểm hành động xảy ra. Câu hoàn chỉnh là わたしは六時半に晩ご飯を食べます。", 1563703640089161735L, "Chọn trợ từ đánh dấu thời điểm xác định của hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161943L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "六時半 is a specific clock time. に follows it to mark when the action takes place. The completed sentence is わたしは六時半に晩ご飯を食べます。", 1563703640089161735L, "Choose the particle marking the specific time of the action.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161944L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "八時半 là một giờ cụ thể. に đứng sau giờ để chỉ thời điểm hành động xảy ra. Câu hoàn chỉnh là わたしは八時半に日本語を勉強します。", 1563703640089161736L, "Chọn trợ từ đánh dấu thời điểm xác định của hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161945L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "八時半 is a specific clock time. に follows it to mark when the action takes place. The completed sentence is わたしは八時半に日本語を勉強します。", 1563703640089161736L, "Choose the particle marking the specific time of the action.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161946L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "十一時 là một giờ cụ thể. に đứng sau giờ để chỉ thời điểm hành động xảy ra. Câu hoàn chỉnh là わたしは十一時に寝ます。", 1563703640089161737L, "Chọn trợ từ đánh dấu thời điểm xác định của hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161947L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "十一時 is a specific clock time. に follows it to mark when the action takes place. The completed sentence is わたしは十一時に寝ます。", 1563703640089161737L, "Choose the particle marking the specific time of the action.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161948L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "図書館 là nơi diễn ra hành động. Dùng で sau địa điểm trong mẫu câu này. Câu hoàn chỉnh là わたしは図書館で本を読みます。", 1563703640089161738L, "Chọn trợ từ chỉ nơi diễn ra hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161949L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "図書館 is where the action takes place. Use で after the location in this pattern. The completed sentence is わたしは図書館で本を読みます。", 1563703640089161738L, "Choose the particle marking where the action takes place.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161950L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "食堂 là nơi diễn ra hành động. Dùng で sau địa điểm trong mẫu câu này. Câu hoàn chỉnh là わたしは食堂で昼ご飯を食べます。", 1563703640089161739L, "Chọn trợ từ chỉ nơi diễn ra hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161951L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "食堂 is where the action takes place. Use で after the location in this pattern. The completed sentence is わたしは食堂で昼ご飯を食べます。", 1563703640089161739L, "Choose the particle marking where the action takes place.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161952L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "公園 là nơi diễn ra hành động. Dùng で sau địa điểm trong mẫu câu này. Câu hoàn chỉnh là わたしは公園でテニスをします。", 1563703640089161740L, "Chọn trợ từ chỉ nơi diễn ra hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161953L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "公園 is where the action takes place. Use で after the location in this pattern. The completed sentence is わたしは公園でテニスをします。", 1563703640089161740L, "Choose the particle marking where the action takes place.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161954L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "台所 là nơi diễn ra hành động. Dùng で sau địa điểm trong mẫu câu này. Câu hoàn chỉnh là わたしは台所で料理をします。", 1563703640089161741L, "Chọn trợ từ chỉ nơi diễn ra hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161955L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "台所 is where the action takes place. Use で after the location in this pattern. The completed sentence is わたしは台所で料理をします。", 1563703640089161741L, "Choose the particle marking where the action takes place.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161956L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "教室 là nơi diễn ra hành động. Dùng で sau địa điểm trong mẫu câu này. Câu hoàn chỉnh là わたしは教室で日本語を勉強します。", 1563703640089161742L, "Chọn trợ từ chỉ nơi diễn ra hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161957L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "教室 is where the action takes place. Use で after the location in this pattern. The completed sentence is わたしは教室で日本語を勉強します。", 1563703640089161742L, "Choose the particle marking where the action takes place.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161958L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "会社 là nơi diễn ra hành động. Dùng で sau địa điểm trong mẫu câu này. Câu hoàn chỉnh là わたしは会社で働きます。", 1563703640089161743L, "Chọn trợ từ chỉ nơi diễn ra hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161959L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "会社 is where the action takes place. Use で after the location in this pattern. The completed sentence is わたしは会社で働きます。", 1563703640089161743L, "Choose the particle marking where the action takes place.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161960L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "スーパー là nơi diễn ra hành động. Dùng で sau địa điểm trong mẫu câu này. Câu hoàn chỉnh là わたしはスーパーで野菜を買います。", 1563703640089161744L, "Chọn trợ từ chỉ nơi diễn ra hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161961L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "スーパー is where the action takes place. Use で after the location in this pattern. The completed sentence is わたしはスーパーで野菜を買います。", 1563703640089161744L, "Choose the particle marking where the action takes place.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161962L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "駅 là nơi diễn ra hành động. Dùng で sau địa điểm trong mẫu câu này. Câu hoàn chỉnh là わたしは駅で友達を待ちます。", 1563703640089161745L, "Chọn trợ từ chỉ nơi diễn ra hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161963L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "駅 is where the action takes place. Use で after the location in this pattern. The completed sentence is わたしは駅で友達を待ちます。", 1563703640089161745L, "Choose the particle marking where the action takes place.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161964L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "家 là nơi diễn ra hành động. Dùng で sau địa điểm trong mẫu câu này. Câu hoàn chỉnh là わたしは家で映画を見ます。", 1563703640089161746L, "Chọn trợ từ chỉ nơi diễn ra hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161965L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "家 is where the action takes place. Use で after the location in this pattern. The completed sentence is わたしは家で映画を見ます。", 1563703640089161746L, "Choose the particle marking where the action takes place.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161966L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "プール là nơi diễn ra hành động. Dùng で sau địa điểm trong mẫu câu này. Câu hoàn chỉnh là わたしはプールで泳ぎます。", 1563703640089161747L, "Chọn trợ từ chỉ nơi diễn ra hành động.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161967L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "プール is where the action takes place. Use で after the location in this pattern. The completed sentence is わたしはプールで泳ぎます。", 1563703640089161747L, "Choose the particle marking where the action takes place.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161968L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "本 được giới thiệu bằng が và thuộc nhóm dùng あります. Địa điểm tồn tại được đánh dấu bằng に. Câu hoàn chỉnh là 机の上に本があります。", 1563703640089161748L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có đồ vật, cây cối hoặc địa điểm.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161969L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "本 takes あります in this existence statement. が introduces it and に marks its location. The completed sentence is 机の上に本があります。", 1563703640089161748L, "Choose the polite affirmative non-past form stating that an object, plant or place exists.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161970L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "椅子 được giới thiệu bằng が và thuộc nhóm dùng あります. Địa điểm tồn tại được đánh dấu bằng に. Câu hoàn chỉnh là 部屋に椅子があります。", 1563703640089161749L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có đồ vật, cây cối hoặc địa điểm.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161971L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "椅子 takes あります in this existence statement. が introduces it and に marks its location. The completed sentence is 部屋に椅子があります。", 1563703640089161749L, "Choose the polite affirmative non-past form stating that an object, plant or place exists.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161972L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "木 được giới thiệu bằng が và thuộc nhóm dùng あります. Địa điểm tồn tại được đánh dấu bằng に. Câu hoàn chỉnh là 庭に木があります。", 1563703640089161750L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có đồ vật, cây cối hoặc địa điểm.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161973L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "木 takes あります in this existence statement. が introduces it and に marks its location. The completed sentence is 庭に木があります。", 1563703640089161750L, "Choose the polite affirmative non-past form stating that an object, plant or place exists.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161974L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "銀行 được giới thiệu bằng が và thuộc nhóm dùng あります. Địa điểm tồn tại được đánh dấu bằng に. Câu hoàn chỉnh là 駅の前に銀行があります。", 1563703640089161751L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có đồ vật, cây cối hoặc địa điểm.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161975L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "銀行 takes あります in this existence statement. が introduces it and に marks its location. The completed sentence is 駅の前に銀行があります。", 1563703640089161751L, "Choose the polite affirmative non-past form stating that an object, plant or place exists.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161976L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "財布 được giới thiệu bằng が và thuộc nhóm dùng あります. Địa điểm tồn tại được đánh dấu bằng に. Câu hoàn chỉnh là かばんの中に財布があります。", 1563703640089161752L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có đồ vật, cây cối hoặc địa điểm.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161977L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "財布 takes あります in this existence statement. が introduces it and に marks its location. The completed sentence is かばんの中に財布があります。", 1563703640089161752L, "Choose the polite affirmative non-past form stating that an object, plant or place exists.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161978L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "牛乳 được giới thiệu bằng が và thuộc nhóm dùng あります. Địa điểm tồn tại được đánh dấu bằng に. Câu hoàn chỉnh là 冷蔵庫に牛乳があります。", 1563703640089161753L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có đồ vật, cây cối hoặc địa điểm.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161979L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "牛乳 takes あります in this existence statement. が introduces it and に marks its location. The completed sentence is 冷蔵庫に牛乳があります。", 1563703640089161753L, "Choose the polite affirmative non-past form stating that an object, plant or place exists.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161980L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "公園 được giới thiệu bằng が và thuộc nhóm dùng あります. Địa điểm tồn tại được đánh dấu bằng に. Câu hoàn chỉnh là 学校の近くに公園があります。", 1563703640089161754L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có đồ vật, cây cối hoặc địa điểm.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161981L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "公園 takes あります in this existence statement. が introduces it and に marks its location. The completed sentence is 学校の近くに公園があります。", 1563703640089161754L, "Choose the polite affirmative non-past form stating that an object, plant or place exists.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161982L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "時計 được giới thiệu bằng が và thuộc nhóm dùng あります. Địa điểm tồn tại được đánh dấu bằng に. Câu hoàn chỉnh là 箱の中に時計があります。", 1563703640089161755L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có đồ vật, cây cối hoặc địa điểm.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161983L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "時計 takes あります in this existence statement. が introduces it and に marks its location. The completed sentence is 箱の中に時計があります。", 1563703640089161755L, "Choose the polite affirmative non-past form stating that an object, plant or place exists.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161984L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "花 được giới thiệu bằng が và thuộc nhóm dùng あります. Địa điểm tồn tại được đánh dấu bằng に. Câu hoàn chỉnh là 窓のそばに花があります。", 1563703640089161756L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có đồ vật, cây cối hoặc địa điểm.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161985L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "花 takes あります in this existence statement. が introduces it and に marks its location. The completed sentence is 窓のそばに花があります。", 1563703640089161756L, "Choose the polite affirmative non-past form stating that an object, plant or place exists.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161986L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "写真 được giới thiệu bằng が và thuộc nhóm dùng あります. Địa điểm tồn tại được đánh dấu bằng に. Câu hoàn chỉnh là 棚の上に写真があります。", 1563703640089161757L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có đồ vật, cây cối hoặc địa điểm.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161987L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "写真 takes あります in this existence statement. が introduces it and に marks its location. The completed sentence is 棚の上に写真があります。", 1563703640089161757L, "Choose the polite affirmative non-past form stating that an object, plant or place exists.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161988L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "先生 là người hoặc động vật nên dùng います. に đánh dấu nơi hiện diện và が giới thiệu đối tượng. Câu hoàn chỉnh là 教室に先生がいます。", 1563703640089161758L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có người hoặc động vật.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161989L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "先生 is a person or animal, so use います. に marks the location and が introduces who or what is there. The completed sentence is 教室に先生がいます。", 1563703640089161758L, "Choose the polite affirmative non-past form stating that a person or animal is present.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161990L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "子ども là người hoặc động vật nên dùng います. に đánh dấu nơi hiện diện và が giới thiệu đối tượng. Câu hoàn chỉnh là 公園に子どもがいます。", 1563703640089161759L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có người hoặc động vật.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161991L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "子ども is a person or animal, so use います. に marks the location and が introduces who or what is there. The completed sentence is 公園に子どもがいます。", 1563703640089161759L, "Choose the polite affirmative non-past form stating that a person or animal is present.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161992L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "猫 là người hoặc động vật nên dùng います. に đánh dấu nơi hiện diện và が giới thiệu đối tượng. Câu hoàn chỉnh là 庭に猫がいます。", 1563703640089161760L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có người hoặc động vật.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161993L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "猫 is a person or animal, so use います. に marks the location and が introduces who or what is there. The completed sentence is 庭に猫がいます。", 1563703640089161760L, "Choose the polite affirmative non-past form stating that a person or animal is present.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161994L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "母 là người hoặc động vật nên dùng います. に đánh dấu nơi hiện diện và が giới thiệu đối tượng. Câu hoàn chỉnh là 家に母がいます。", 1563703640089161761L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có người hoặc động vật.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161995L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "母 is a person or animal, so use います. に marks the location and が introduces who or what is there. The completed sentence is 家に母がいます。", 1563703640089161761L, "Choose the polite affirmative non-past form stating that a person or animal is present.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161996L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "友達 là người hoặc động vật nên dùng います. に đánh dấu nơi hiện diện và が giới thiệu đối tượng. Câu hoàn chỉnh là 駅の前に友達がいます。", 1563703640089161762L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có người hoặc động vật.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161997L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "友達 is a person or animal, so use います. に marks the location and が introduces who or what is there. The completed sentence is 駅の前に友達がいます。", 1563703640089161762L, "Choose the polite affirmative non-past form stating that a person or animal is present.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161998L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "魚 là người hoặc động vật nên dùng います. に đánh dấu nơi hiện diện và が giới thiệu đối tượng. Câu hoàn chỉnh là 池に魚がいます。", 1563703640089161763L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có người hoặc động vật.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089161999L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "魚 is a person or animal, so use います. に marks the location and が introduces who or what is there. The completed sentence is 池に魚がいます。", 1563703640089161763L, "Choose the polite affirmative non-past form stating that a person or animal is present.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162000L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "鳥 là người hoặc động vật nên dùng います. に đánh dấu nơi hiện diện và が giới thiệu đối tượng. Câu hoàn chỉnh là 木の上に鳥がいます。", 1563703640089161764L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có người hoặc động vật.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162001L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "鳥 is a person or animal, so use います. に marks the location and が introduces who or what is there. The completed sentence is 木の上に鳥がいます。", 1563703640089161764L, "Choose the polite affirmative non-past form stating that a person or animal is present.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162002L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "象 là người hoặc động vật nên dùng います. に đánh dấu nơi hiện diện và が giới thiệu đối tượng. Câu hoàn chỉnh là 動物園に象がいます。", 1563703640089161765L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có người hoặc động vật.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162003L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "象 is a person or animal, so use います. に marks the location and が introduces who or what is there. The completed sentence is 動物園に象がいます。", 1563703640089161765L, "Choose the polite affirmative non-past form stating that a person or animal is present.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162004L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "学生 là người hoặc động vật nên dùng います. に đánh dấu nơi hiện diện và が giới thiệu đối tượng. Câu hoàn chỉnh là 図書館に学生がいます。", 1563703640089161766L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có người hoặc động vật.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162005L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "学生 is a person or animal, so use います. に marks the location and が introduces who or what is there. The completed sentence is 図書館に学生がいます。", 1563703640089161766L, "Choose the polite affirmative non-past form stating that a person or animal is present.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162006L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "妹 là người hoặc động vật nên dùng います. に đánh dấu nơi hiện diện và が giới thiệu đối tượng. Câu hoàn chỉnh là 部屋に妹がいます。", 1563703640089161767L, "Chọn dạng khẳng định lịch sự phi quá khứ để nói có người hoặc động vật.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162007L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "妹 is a person or animal, so use います. に marks the location and が introduces who or what is there. The completed sentence is 部屋に妹がいます。", 1563703640089161767L, "Choose the polite affirmative non-past form stating that a person or animal is present.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162008L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tính từ い おもしろい giữ nguyên đuôi い trước です trong câu khẳng định phi quá khứ. Câu hoàn chỉnh là この本はおもしろいです。", 1563703640089161768L, "Chọn dạng khẳng định phi quá khứ của おもしろい (thú vị).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162009L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The i-adjective おもしろい keeps its final い before です in an affirmative non-past statement. The completed sentence is この本はおもしろいです。", 1563703640089161768L, "Choose the affirmative non-past form of おもしろい (interesting).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162010L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tính từ い おいしい giữ nguyên đuôi い trước です trong câu khẳng định phi quá khứ. Câu hoàn chỉnh là この料理はおいしいです。", 1563703640089161769L, "Chọn dạng khẳng định phi quá khứ của おいしい (ngon).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162011L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The i-adjective おいしい keeps its final い before です in an affirmative non-past statement. The completed sentence is この料理はおいしいです。", 1563703640089161769L, "Choose the affirmative non-past form of おいしい (delicious).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162012L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tính từ い 寒い giữ nguyên đuôi い trước です trong câu khẳng định phi quá khứ. Câu hoàn chỉnh là 今日は寒いです。", 1563703640089161770L, "Chọn dạng khẳng định phi quá khứ của 寒い (lạnh).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162013L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The i-adjective 寒い keeps its final い before です in an affirmative non-past statement. The completed sentence is 今日は寒いです。", 1563703640089161770L, "Choose the affirmative non-past form of 寒い (cold).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162014L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tính từ い 広い giữ nguyên đuôi い trước です trong câu khẳng định phi quá khứ. Câu hoàn chỉnh là この部屋は広いです。", 1563703640089161771L, "Chọn dạng khẳng định phi quá khứ của 広い (rộng).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162015L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The i-adjective 広い keeps its final い before です in an affirmative non-past statement. The completed sentence is この部屋は広いです。", 1563703640089161771L, "Choose the affirmative non-past form of 広い (spacious).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162016L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tính từ い 重い giữ nguyên đuôi い trước です trong câu khẳng định phi quá khứ. Câu hoàn chỉnh là このかばんは重いです。", 1563703640089161772L, "Chọn dạng khẳng định phi quá khứ của 重い (nặng).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162017L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The i-adjective 重い keeps its final い before です in an affirmative non-past statement. The completed sentence is このかばんは重いです。", 1563703640089161772L, "Choose the affirmative non-past form of 重い (heavy).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162018L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tính từ い 安い giữ nguyên đuôi い trước です trong câu khẳng định phi quá khứ. Câu hoàn chỉnh là このシャツは安いです。", 1563703640089161773L, "Chọn dạng khẳng định phi quá khứ của 安い (rẻ).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162019L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The i-adjective 安い keeps its final い before です in an affirmative non-past statement. The completed sentence is このシャツは安いです。", 1563703640089161773L, "Choose the affirmative non-past form of 安い (inexpensive).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162020L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tính từ い 長い giữ nguyên đuôi い trước です trong câu khẳng định phi quá khứ. Câu hoàn chỉnh là この道は長いです。", 1563703640089161774L, "Chọn dạng khẳng định phi quá khứ của 長い (dài).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162021L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The i-adjective 長い keeps its final い before です in an affirmative non-past statement. The completed sentence is この道は長いです。", 1563703640089161774L, "Choose the affirmative non-past form of 長い (long).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162022L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tính từ い 難しい giữ nguyên đuôi い trước です trong câu khẳng định phi quá khứ. Câu hoàn chỉnh là この問題は難しいです。", 1563703640089161775L, "Chọn dạng khẳng định phi quá khứ của 難しい (khó).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162023L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The i-adjective 難しい keeps its final い before です in an affirmative non-past statement. The completed sentence is この問題は難しいです。", 1563703640089161775L, "Choose the affirmative non-past form of 難しい (difficult).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162024L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tính từ い 新しい giữ nguyên đuôi い trước です trong câu khẳng định phi quá khứ. Câu hoàn chỉnh là この店は新しいです。", 1563703640089161776L, "Chọn dạng khẳng định phi quá khứ của 新しい (mới).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162025L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The i-adjective 新しい keeps its final い before です in an affirmative non-past statement. The completed sentence is この店は新しいです。", 1563703640089161776L, "Choose the affirmative non-past form of 新しい (new).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162026L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Tính từ い いい giữ nguyên đuôi い trước です trong câu khẳng định phi quá khứ. Câu hoàn chỉnh là この公園はいいです。", 1563703640089161777L, "Chọn dạng khẳng định phi quá khứ của いい (tốt).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162027L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "The i-adjective いい keeps its final い before です in an affirmative non-past statement. The completed sentence is この公園はいいです。", 1563703640089161777L, "Choose the affirmative non-past form of いい (good).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162028L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bỏ い cuối của おもしろい rồi thêm くないです để tạo phủ định phi quá khứ. Câu hoàn chỉnh là この本はおもしろくないです。", 1563703640089161778L, "Chọn dạng phủ định phi quá khứ của おもしろい (thú vị).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162029L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Replace the final い of おもしろい with くないです for the negative non-past. The completed sentence is この本はおもしろくないです。", 1563703640089161778L, "Choose the negative non-past form of おもしろい (interesting).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162030L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bỏ い cuối của おいしい rồi thêm くないです để tạo phủ định phi quá khứ. Câu hoàn chỉnh là この料理はおいしくないです。", 1563703640089161779L, "Chọn dạng phủ định phi quá khứ của おいしい (ngon).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162031L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Replace the final い of おいしい with くないです for the negative non-past. The completed sentence is この料理はおいしくないです。", 1563703640089161779L, "Choose the negative non-past form of おいしい (delicious).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162032L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bỏ い cuối của 寒い rồi thêm くないです để tạo phủ định phi quá khứ. Câu hoàn chỉnh là 今日は寒くないです。", 1563703640089161780L, "Chọn dạng phủ định phi quá khứ của 寒い (lạnh).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162033L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Replace the final い of 寒い with くないです for the negative non-past. The completed sentence is 今日は寒くないです。", 1563703640089161780L, "Choose the negative non-past form of 寒い (cold).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162034L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bỏ い cuối của 広い rồi thêm くないです để tạo phủ định phi quá khứ. Câu hoàn chỉnh là この部屋は広くないです。", 1563703640089161781L, "Chọn dạng phủ định phi quá khứ của 広い (rộng).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162035L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Replace the final い of 広い with くないです for the negative non-past. The completed sentence is この部屋は広くないです。", 1563703640089161781L, "Choose the negative non-past form of 広い (spacious).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162036L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bỏ い cuối của 重い rồi thêm くないです để tạo phủ định phi quá khứ. Câu hoàn chỉnh là このかばんは重くないです。", 1563703640089161782L, "Chọn dạng phủ định phi quá khứ của 重い (nặng).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162037L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Replace the final い of 重い with くないです for the negative non-past. The completed sentence is このかばんは重くないです。", 1563703640089161782L, "Choose the negative non-past form of 重い (heavy).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162038L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bỏ い cuối của 安い rồi thêm くないです để tạo phủ định phi quá khứ. Câu hoàn chỉnh là このシャツは安くないです。", 1563703640089161783L, "Chọn dạng phủ định phi quá khứ của 安い (rẻ).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162039L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Replace the final い of 安い with くないです for the negative non-past. The completed sentence is このシャツは安くないです。", 1563703640089161783L, "Choose the negative non-past form of 安い (inexpensive).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162040L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bỏ い cuối của 長い rồi thêm くないです để tạo phủ định phi quá khứ. Câu hoàn chỉnh là この道は長くないです。", 1563703640089161784L, "Chọn dạng phủ định phi quá khứ của 長い (dài).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162041L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Replace the final い of 長い with くないです for the negative non-past. The completed sentence is この道は長くないです。", 1563703640089161784L, "Choose the negative non-past form of 長い (long).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162042L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bỏ い cuối của 難しい rồi thêm くないです để tạo phủ định phi quá khứ. Câu hoàn chỉnh là この問題は難しくないです。", 1563703640089161785L, "Chọn dạng phủ định phi quá khứ của 難しい (khó).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162043L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Replace the final い of 難しい with くないです for the negative non-past. The completed sentence is この問題は難しくないです。", 1563703640089161785L, "Choose the negative non-past form of 難しい (difficult).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162044L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Bỏ い cuối của 新しい rồi thêm くないです để tạo phủ định phi quá khứ. Câu hoàn chỉnh là この店は新しくないです。", 1563703640089161786L, "Chọn dạng phủ định phi quá khứ của 新しい (mới).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162045L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Replace the final い of 新しい with くないです for the negative non-past. The completed sentence is この店は新しくないです。", 1563703640089161786L, "Choose the negative non-past form of 新しい (new).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162046L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "いい dùng gốc よ trong phủ định, tạo thành よくないです. Câu hoàn chỉnh là この公園はよくないです。", 1563703640089161787L, "Chọn dạng phủ định phi quá khứ của いい (tốt).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162047L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "いい uses the stem よ in the negative, giving よくないです. The completed sentence is この公園はよくないです。", 1563703640089161787L, "Choose the negative non-past form of いい (good).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162048L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Gốc tính từ kết hợp với かったです để diễn đạt khẳng định quá khứ. Câu hoàn chỉnh là 昨日、この本はおもしろかったです。", 1563703640089161788L, "Chọn dạng khẳng định quá khứ của おもしろい (thú vị).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162049L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Add かったです to the stem for the affirmative past. The completed sentence is 昨日、この本はおもしろかったです。", 1563703640089161788L, "Choose the affirmative past form of おもしろい (interesting).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162050L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Gốc tính từ kết hợp với くなかったです để diễn đạt phủ định quá khứ. Câu hoàn chỉnh là 昨日、この料理はおいしくなかったです。", 1563703640089161789L, "Chọn dạng phủ định quá khứ của おいしい (ngon).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162051L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Add くなかったです to the stem for the negative past. The completed sentence is 昨日、この料理はおいしくなかったです。", 1563703640089161789L, "Choose the negative past form of おいしい (delicious).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162052L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Gốc tính từ kết hợp với かったです để diễn đạt khẳng định quá khứ. Câu hoàn chỉnh là 昨日は寒かったです。", 1563703640089161790L, "Chọn dạng khẳng định quá khứ của 寒い (lạnh).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162053L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Add かったです to the stem for the affirmative past. The completed sentence is 昨日は寒かったです。", 1563703640089161790L, "Choose the affirmative past form of 寒い (cold).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162054L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Gốc tính từ kết hợp với くなかったです để diễn đạt phủ định quá khứ. Câu hoàn chỉnh là 昨日、この部屋は広くなかったです。", 1563703640089161791L, "Chọn dạng phủ định quá khứ của 広い (rộng).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162055L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Add くなかったです to the stem for the negative past. The completed sentence is 昨日、この部屋は広くなかったです。", 1563703640089161791L, "Choose the negative past form of 広い (spacious).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162056L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Gốc tính từ kết hợp với かったです để diễn đạt khẳng định quá khứ. Câu hoàn chỉnh là 昨日、このかばんは重かったです。", 1563703640089161792L, "Chọn dạng khẳng định quá khứ của 重い (nặng).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162057L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Add かったです to the stem for the affirmative past. The completed sentence is 昨日、このかばんは重かったです。", 1563703640089161792L, "Choose the affirmative past form of 重い (heavy).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162058L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Gốc tính từ kết hợp với くなかったです để diễn đạt phủ định quá khứ. Câu hoàn chỉnh là 昨日、このシャツは安くなかったです。", 1563703640089161793L, "Chọn dạng phủ định quá khứ của 安い (rẻ).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162059L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Add くなかったです to the stem for the negative past. The completed sentence is 昨日、このシャツは安くなかったです。", 1563703640089161793L, "Choose the negative past form of 安い (inexpensive).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162060L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Gốc tính từ kết hợp với かったです để diễn đạt khẳng định quá khứ. Câu hoàn chỉnh là 昨日、この道は長かったです。", 1563703640089161794L, "Chọn dạng khẳng định quá khứ của 長い (dài).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162061L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Add かったです to the stem for the affirmative past. The completed sentence is 昨日、この道は長かったです。", 1563703640089161794L, "Choose the affirmative past form of 長い (long).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162062L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Gốc tính từ kết hợp với くなかったです để diễn đạt phủ định quá khứ. Câu hoàn chỉnh là 昨日、この問題は難しくなかったです。", 1563703640089161795L, "Chọn dạng phủ định quá khứ của 難しい (khó).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162063L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Add くなかったです to the stem for the negative past. The completed sentence is 昨日、この問題は難しくなかったです。", 1563703640089161795L, "Choose the negative past form of 難しい (difficult).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162064L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Gốc tính từ kết hợp với かったです để diễn đạt khẳng định quá khứ. Câu hoàn chỉnh là 昨日、この店は新しかったです。", 1563703640089161796L, "Chọn dạng khẳng định quá khứ của 新しい (mới).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162065L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Add かったです to the stem for the affirmative past. The completed sentence is 昨日、この店は新しかったです。", 1563703640089161796L, "Choose the affirmative past form of 新しい (new).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162066L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "いい dùng gốc よ. Gốc tính từ kết hợp với くなかったです để diễn đạt phủ định quá khứ. Câu hoàn chỉnh là 昨日、この公園はよくなかったです。", 1563703640089161797L, "Chọn dạng phủ định quá khứ của いい (tốt).", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162067L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "いい uses the stem よ. Add くなかったです to the stem for the negative past. The completed sentence is 昨日、この公園はよくなかったです。", 1563703640089161797L, "Choose the negative past form of いい (good).", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162068L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "静か là tính từ な. Ở cuối câu khẳng định lịch sự, thêm trực tiếp です sau gốc tính từ. Câu hoàn chỉnh là この部屋は静かです。", 1563703640089161798L, "Chọn cách kết thúc câu khẳng định lịch sự phi quá khứ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162069L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "静か is a na-adjective. Follow its stem directly with です for a polite affirmative sentence ending. The completed sentence is この部屋は静かです。", 1563703640089161798L, "Choose the polite affirmative non-past sentence ending.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162070L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Khi にぎやか bổ nghĩa trực tiếp cho danh từ 町, gốc tính từ cần な. Câu hoàn chỉnh là これはにぎやかな町です。", 1563703640089161799L, "Chọn dạng nối tính từ な với danh từ trong khẳng định phi quá khứ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162071L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "When にぎやか directly modifies the noun 町, its stem takes な. The completed sentence is これはにぎやかな町です。", 1563703640089161799L, "Choose the linking form before a noun for an affirmative non-past na-adjective.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162072L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "便利 là tính từ な. Ở cuối câu khẳng định lịch sự, thêm trực tiếp です sau gốc tính từ. Câu hoàn chỉnh là この駅は便利です。", 1563703640089161800L, "Chọn cách kết thúc câu khẳng định lịch sự phi quá khứ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162073L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "便利 is a na-adjective. Follow its stem directly with です for a polite affirmative sentence ending. The completed sentence is この駅は便利です。", 1563703640089161800L, "Choose the polite affirmative non-past sentence ending.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162074L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Khi きれい bổ nghĩa trực tiếp cho danh từ 庭, gốc tính từ cần な. Câu hoàn chỉnh là これはきれいな庭です。", 1563703640089161801L, "Chọn dạng nối tính từ な với danh từ trong khẳng định phi quá khứ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162075L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "When きれい directly modifies the noun 庭, its stem takes な. The completed sentence is これはきれいな庭です。", 1563703640089161801L, "Choose the linking form before a noun for an affirmative non-past na-adjective.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162076L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "親切 là tính từ な. Ở cuối câu khẳng định lịch sự, thêm trực tiếp です sau gốc tính từ. Câu hoàn chỉnh là 田中さんは親切です。", 1563703640089161802L, "Chọn cách kết thúc câu khẳng định lịch sự phi quá khứ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162077L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "親切 is a na-adjective. Follow its stem directly with です for a polite affirmative sentence ending. The completed sentence is 田中さんは親切です。", 1563703640089161802L, "Choose the polite affirmative non-past sentence ending.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162078L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Khi 有名 bổ nghĩa trực tiếp cho danh từ 歌, gốc tính từ cần な. Câu hoàn chỉnh là これは有名な歌です。", 1563703640089161803L, "Chọn dạng nối tính từ な với danh từ trong khẳng định phi quá khứ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162079L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "When 有名 directly modifies the noun 歌, its stem takes な. The completed sentence is これは有名な歌です。", 1563703640089161803L, "Choose the linking form before a noun for an affirmative non-past na-adjective.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162080L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "元気 là tính từ な. Ở cuối câu khẳng định lịch sự, thêm trực tiếp です sau gốc tính từ. Câu hoàn chỉnh là 妹は元気です。", 1563703640089161804L, "Chọn cách kết thúc câu khẳng định lịch sự phi quá khứ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162081L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "元気 is a na-adjective. Follow its stem directly with です for a polite affirmative sentence ending. The completed sentence is 妹は元気です。", 1563703640089161804L, "Choose the polite affirmative non-past sentence ending.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162082L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Khi 暇 bổ nghĩa trực tiếp cho danh từ 日, gốc tính từ cần な. Câu hoàn chỉnh là これは暇な日です。", 1563703640089161805L, "Chọn dạng nối tính từ な với danh từ trong khẳng định phi quá khứ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162083L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "When 暇 directly modifies the noun 日, its stem takes な. The completed sentence is これは暇な日です。", 1563703640089161805L, "Choose the linking form before a noun for an affirmative non-past na-adjective.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162084L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "簡単 là tính từ な. Ở cuối câu khẳng định lịch sự, thêm trực tiếp です sau gốc tính từ. Câu hoàn chỉnh là この問題は簡単です。", 1563703640089161806L, "Chọn cách kết thúc câu khẳng định lịch sự phi quá khứ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162085L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "簡単 is a na-adjective. Follow its stem directly with です for a polite affirmative sentence ending. The completed sentence is この問題は簡単です。", 1563703640089161806L, "Choose the polite affirmative non-past sentence ending.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162086L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "Khi 正直 bổ nghĩa trực tiếp cho danh từ 人, gốc tính từ cần な. Câu hoàn chỉnh là こちらは正直な人です。", 1563703640089161807L, "Chọn dạng nối tính từ な với danh từ trong khẳng định phi quá khứ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162087L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "When 正直 directly modifies the noun 人, its stem takes な. The completed sentence is こちらは正直な人です。", 1563703640089161807L, "Choose the linking form before a noun for an affirmative non-past na-adjective.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162088L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "新しい là tính từ い nên giữ nguyên い trước danh từ 車. Câu hoàn chỉnh là これは新しい車です。", 1563703640089161808L, "Chọn dạng khẳng định phi quá khứ của 新しい khi bổ nghĩa trực tiếp cho danh từ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162089L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "新しい is an i-adjective and keeps い before the noun 車. The completed sentence is これは新しい車です。", 1563703640089161808L, "Choose the affirmative non-past form of 新しい directly modifying the noun.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162090L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "静か là tính từ な nên thêm な trước danh từ 部屋. Câu hoàn chỉnh là これは静かな部屋です。", 1563703640089161809L, "Chọn dạng khẳng định phi quá khứ của 静か khi bổ nghĩa trực tiếp cho danh từ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162091L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "静か is a na-adjective and takes な before the noun 部屋. The completed sentence is これは静かな部屋です。", 1563703640089161809L, "Choose the affirmative non-past form of 静か directly modifying the noun.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162092L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "高い là tính từ い nên giữ nguyên い trước danh từ 山. Câu hoàn chỉnh là これは高い山です。", 1563703640089161810L, "Chọn dạng khẳng định phi quá khứ của 高い khi bổ nghĩa trực tiếp cho danh từ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162093L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "高い is an i-adjective and keeps い before the noun 山. The completed sentence is これは高い山です。", 1563703640089161810L, "Choose the affirmative non-past form of 高い directly modifying the noun.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162094L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "便利 là tính từ な nên thêm な trước danh từ 店. Câu hoàn chỉnh là これは便利な店です。", 1563703640089161811L, "Chọn dạng khẳng định phi quá khứ của 便利 khi bổ nghĩa trực tiếp cho danh từ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162095L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "便利 is a na-adjective and takes な before the noun 店. The completed sentence is これは便利な店です。", 1563703640089161811L, "Choose the affirmative non-past form of 便利 directly modifying the noun.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162096L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "おいしい là tính từ い nên giữ nguyên い trước danh từ パン. Câu hoàn chỉnh là これはおいしいパンです。", 1563703640089161812L, "Chọn dạng khẳng định phi quá khứ của おいしい khi bổ nghĩa trực tiếp cho danh từ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162097L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "おいしい is an i-adjective and keeps い before the noun パン. The completed sentence is これはおいしいパンです。", 1563703640089161812L, "Choose the affirmative non-past form of おいしい directly modifying the noun.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162098L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "きれい là tính từ な nên thêm な trước danh từ 花. Câu hoàn chỉnh là これはきれいな花です。", 1563703640089161813L, "Chọn dạng khẳng định phi quá khứ của きれい khi bổ nghĩa trực tiếp cho danh từ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162099L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "きれい is a na-adjective and takes な before the noun 花. The completed sentence is これはきれいな花です。", 1563703640089161813L, "Choose the affirmative non-past form of きれい directly modifying the noun.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162100L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "小さい là tính từ い nên giữ nguyên い trước danh từ かばん. Câu hoàn chỉnh là これは小さいかばんです。", 1563703640089161814L, "Chọn dạng khẳng định phi quá khứ của 小さい khi bổ nghĩa trực tiếp cho danh từ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162101L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "小さい is an i-adjective and keeps い before the noun かばん. The completed sentence is これは小さいかばんです。", 1563703640089161814L, "Choose the affirmative non-past form of 小さい directly modifying the noun.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162102L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "親切 là tính từ な nên thêm な trước danh từ 先生. Câu hoàn chỉnh là こちらは親切な先生です。", 1563703640089161815L, "Chọn dạng khẳng định phi quá khứ của 親切 khi bổ nghĩa trực tiếp cho danh từ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162103L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "親切 is a na-adjective and takes な before the noun 先生. The completed sentence is こちらは親切な先生です。", 1563703640089161815L, "Choose the affirmative non-past form of 親切 directly modifying the noun.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162104L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "忙しい là tính từ い nên giữ nguyên い trước danh từ 人. Câu hoàn chỉnh là こちらは忙しい人です。", 1563703640089161816L, "Chọn dạng khẳng định phi quá khứ của 忙しい khi bổ nghĩa trực tiếp cho danh từ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162105L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "忙しい is an i-adjective and keeps い before the noun 人. The completed sentence is こちらは忙しい人です。", 1563703640089161816L, "Choose the affirmative non-past form of 忙しい directly modifying the noun.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162106L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "にぎやか là tính từ な nên thêm な trước danh từ 町. Câu hoàn chỉnh là これはにぎやかな町です。", 1563703640089161817L, "Chọn dạng khẳng định phi quá khứ của にぎやか khi bổ nghĩa trực tiếp cho danh từ.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162107L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "にぎやか is a na-adjective and takes な before the noun 町. The completed sentence is これはにぎやかな町です。", 1563703640089161817L, "Choose the affirmative non-past form of にぎやか directly modifying the noun.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162108L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "好き diễn đạt ý nghĩa thích. Dùng が cho đối tượng và thêm です trực tiếp sau 好き. Câu hoàn chỉnh là わたしは猫が好きです。", 1563703640089161818L, "Chọn cách diễn đạt ý nghĩa tôi thích đối tượng được nhắc tới.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162109L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "好き expresses liking. Mark the object with が and follow 好き directly with です. The completed sentence is わたしは猫が好きです。", 1563703640089161818L, "Choose the form meaning that I like the thing mentioned.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162110L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "嫌い diễn đạt ý nghĩa không thích. Dùng が cho đối tượng và thêm です trực tiếp sau 嫌い. Câu hoàn chỉnh là わたしは魚が嫌いです。", 1563703640089161819L, "Chọn cách diễn đạt ý nghĩa tôi không thích đối tượng được nhắc tới.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162111L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "嫌い expresses disliking. Mark the object with が and follow 嫌い directly with です. The completed sentence is わたしは魚が嫌いです。", 1563703640089161819L, "Choose the form meaning that I dislike the thing mentioned.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162112L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "好き diễn đạt ý nghĩa thích. Dùng が cho đối tượng và thêm です trực tiếp sau 好き. Câu hoàn chỉnh là わたしは音楽が好きです。", 1563703640089161820L, "Chọn cách diễn đạt ý nghĩa tôi thích đối tượng được nhắc tới.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162113L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "好き expresses liking. Mark the object with が and follow 好き directly with です. The completed sentence is わたしは音楽が好きです。", 1563703640089161820L, "Choose the form meaning that I like the thing mentioned.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162114L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "嫌い diễn đạt ý nghĩa không thích. Dùng が cho đối tượng và thêm です trực tiếp sau 嫌い. Câu hoàn chỉnh là わたしは雨が嫌いです。", 1563703640089161821L, "Chọn cách diễn đạt ý nghĩa tôi không thích đối tượng được nhắc tới.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162115L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "嫌い expresses disliking. Mark the object with が and follow 嫌い directly with です. The completed sentence is わたしは雨が嫌いです。", 1563703640089161821L, "Choose the form meaning that I dislike the thing mentioned.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162116L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "好き diễn đạt ý nghĩa thích. Dùng が cho đối tượng và thêm です trực tiếp sau 好き. Câu hoàn chỉnh là わたしは映画が好きです。", 1563703640089161822L, "Chọn cách diễn đạt ý nghĩa tôi thích đối tượng được nhắc tới.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162117L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "好き expresses liking. Mark the object with が and follow 好き directly with です. The completed sentence is わたしは映画が好きです。", 1563703640089161822L, "Choose the form meaning that I like the thing mentioned.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162118L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "嫌い diễn đạt ý nghĩa không thích. Dùng が cho đối tượng và thêm です trực tiếp sau 嫌い. Câu hoàn chỉnh là わたしは虫が嫌いです。", 1563703640089161823L, "Chọn cách diễn đạt ý nghĩa tôi không thích đối tượng được nhắc tới.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162119L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "嫌い expresses disliking. Mark the object with が and follow 嫌い directly with です. The completed sentence is わたしは虫が嫌いです。", 1563703640089161823L, "Choose the form meaning that I dislike the thing mentioned.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162120L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "好き diễn đạt ý nghĩa thích. Dùng が cho đối tượng và thêm です trực tiếp sau 好き. Câu hoàn chỉnh là わたしは野菜が好きです。", 1563703640089161824L, "Chọn cách diễn đạt ý nghĩa tôi thích đối tượng được nhắc tới.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162121L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "好き expresses liking. Mark the object with が and follow 好き directly with です. The completed sentence is わたしは野菜が好きです。", 1563703640089161824L, "Choose the form meaning that I like the thing mentioned.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162122L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "嫌い diễn đạt ý nghĩa không thích. Dùng が cho đối tượng và thêm です trực tiếp sau 嫌い. Câu hoàn chỉnh là わたしは寒い天気が嫌いです。", 1563703640089161825L, "Chọn cách diễn đạt ý nghĩa tôi không thích đối tượng được nhắc tới.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162123L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "嫌い expresses disliking. Mark the object with が and follow 嫌い directly with です. The completed sentence is わたしは寒い天気が嫌いです。", 1563703640089161825L, "Choose the form meaning that I dislike the thing mentioned.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162124L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "好き diễn đạt ý nghĩa thích. Dùng が cho đối tượng và thêm です trực tiếp sau 好き. Câu hoàn chỉnh là わたしは日本語が好きです。", 1563703640089161826L, "Chọn cách diễn đạt ý nghĩa tôi thích đối tượng được nhắc tới.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162125L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "好き expresses liking. Mark the object with が and follow 好き directly with です. The completed sentence is わたしは日本語が好きです。", 1563703640089161826L, "Choose the form meaning that I like the thing mentioned.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162126L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "嫌い diễn đạt ý nghĩa không thích. Dùng が cho đối tượng và thêm です trực tiếp sau 嫌い. Câu hoàn chỉnh là わたしはうるさい音が嫌いです。", 1563703640089161827L, "Chọn cách diễn đạt ý nghĩa tôi không thích đối tượng được nhắc tới.", "vi", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L },
                    { 1563703640089162127L, new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), "嫌い expresses disliking. Mark the object with が and follow 嫌い directly with です. The completed sentence is わたしはうるさい音が嫌いです。", 1563703640089161827L, "Choose the form meaning that I dislike the thing mentioned.", "en", new DateTimeOffset(new DateTime(2026, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1L }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161928L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161929L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161930L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161931L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161932L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161933L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161934L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161935L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161936L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161937L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161938L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161939L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161940L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161941L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161942L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161943L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161944L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161945L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161946L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161947L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161948L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161949L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161950L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161951L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161952L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161953L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161954L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161955L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161956L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161957L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161958L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161959L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161960L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161961L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161962L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161963L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161964L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161965L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161966L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161967L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161968L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161969L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161970L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161971L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161972L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161973L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161974L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161975L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161976L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161977L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161978L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161979L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161980L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161981L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161982L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161983L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161984L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161985L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161986L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161987L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161988L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161989L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161990L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161991L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161992L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161993L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161994L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161995L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161996L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161997L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161998L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089161999L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162000L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162001L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162002L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162003L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162004L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162005L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162006L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162007L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162008L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162009L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162010L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162011L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162012L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162013L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162014L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162015L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162016L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162017L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162018L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162019L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162020L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162021L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162022L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162023L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162024L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162025L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162026L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162027L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162028L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162029L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162030L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162031L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162032L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162033L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162034L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162035L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162036L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162037L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162038L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162039L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162040L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162041L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162042L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162043L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162044L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162045L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162046L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162047L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162048L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162049L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162050L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162051L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162052L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162053L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162054L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162055L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162056L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162057L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162058L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162059L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162060L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162061L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162062L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162063L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162064L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162065L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162066L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162067L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162068L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162069L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162070L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162071L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162072L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162073L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162074L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162075L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162076L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162077L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162078L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162079L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162080L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162081L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162082L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162083L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162084L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162085L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162086L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162087L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162088L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162089L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162090L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162091L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162092L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162093L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162094L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162095L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162096L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162097L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162098L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162099L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162100L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162101L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162102L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162103L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162104L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162105L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162106L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162107L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162108L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162109L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162110L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162111L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162112L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162113L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162114L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162115L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162116L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162117L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162118L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162119L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162120L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162121L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162122L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162123L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162124L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162125L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162126L);

            migrationBuilder.DeleteData(
                table: "grammar_exercise_translations",
                keyColumn: "id",
                keyValue: 1563703640089162127L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161728L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161729L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161730L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161731L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161732L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161733L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161734L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161735L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161736L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161737L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161738L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161739L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161740L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161741L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161742L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161743L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161744L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161745L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161746L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161747L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161748L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161749L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161750L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161751L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161752L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161753L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161754L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161755L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161756L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161757L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161758L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161759L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161760L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161761L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161762L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161763L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161764L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161765L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161766L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161767L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161768L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161769L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161770L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161771L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161772L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161773L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161774L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161775L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161776L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161777L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161778L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161779L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161780L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161781L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161782L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161783L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161784L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161785L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161786L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161787L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161788L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161789L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161790L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161791L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161792L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161793L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161794L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161795L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161796L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161797L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161798L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161799L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161800L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161801L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161802L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161803L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161804L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161805L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161806L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161807L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161808L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161809L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161810L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161811L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161812L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161813L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161814L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161815L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161816L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161817L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161818L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161819L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161820L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161821L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161822L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161823L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161824L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161825L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161826L);

            migrationBuilder.DeleteData(
                table: "grammar_exercises",
                keyColumn: "id",
                keyValue: 1563703640089161827L);
        }
    }
}
