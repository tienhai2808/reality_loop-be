using Domain.Curriculum;
using Domain.Languages;
using Domain.LearningProfiles;
using Domain.LearningProgress;
using Domain.Reading;
using Domain.ReadingPractice;
using Domain.Users;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql;

namespace Curriculum.Tests;

internal static class DatabaseChecks
{
    internal static async Task RunAsync(string database)
    {
        await using var db = ModelChecks.Context(database);
        await using var connection = new NpgsqlConnection(database);
        await connection.OpenAsync();
        async Task<long> Scalar(string sql)
        {
            await using var command = new NpgsqlCommand(sql, connection);
            return Convert.ToInt64(await command.ExecuteScalarAsync());
        }
        async Task Execute(string sql)
        {
            await using var command = new NpgsqlCommand(sql, connection);
            await command.ExecuteNonQueryAsync();
        }
        async Task Reject(string sql, string state = PostgresErrorCodes.CheckViolation)
        {
            try { await Execute(sql); }
            catch (PostgresException error) when (error.SqlState == state) { Check.That(true, "Database rejects invalid state or source scope."); return; }
            throw new InvalidOperationException("Expected a database rejection for " + sql);
        }
        if (await Scalar("SELECT count(*) FROM information_schema.tables WHERE table_schema='public'") != 0)
            throw new InvalidOperationException("Use an empty isolated curriculum_tests database.");
        const string previous = "20261220030238_AddReadingPracticeAndProgress";
        const string structure = "20261220102515_AddLearningCurriculum";
        var migrator = db.GetService<IMigrator>();
        await migrator.MigrateAsync(previous);
        var now = DomainChecks.Now.ToUniversalTime();
        var ja = await db.Languages.AsNoTracking().SingleAsync(row => row.Code == "ja");
        var de = await db.Languages.AsNoTracking().SingleAsync(row => row.Code == "de");
        var passage = await db.ReadingPassages.AsNoTracking().FirstAsync(row => row.LanguageId == ja.Id);
        var question = await db.ReadingQuestions.AsNoTracking().FirstAsync(row => row.ReadingPassageId == passage.Id);
        var questionText = await db.ReadingQuestionTranslations.AsNoTracking().SingleAsync(row => row.ReadingQuestionId == question.Id && row.Locale == "vi");
        db.Users.Add(User.Create(7000, "curriculum@test.invalid", "Test", "Learner", null, now));
        var profile = LearningProfile.Create(7001, 7000, "ja", "vi", "vi", ProficiencyLevel.Beginner, LearningGoal.Study, null, now);
        db.LearningProfiles.Add(profile);
        db.ReadingPracticeSessions.Add(ReadingPracticeSession.Create(70000, Guid.NewGuid(), profile, passage, ja, null,
            [ReadingPracticeQuestion.Create(71000, passage, question, questionText)], now));
        db.ReadingPassageProgress.Add(ReadingPassageProgress.Create(75000, profile, passage, ja, now));
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var baselineTables = await ExistingTables(connection);
        var oldFingerprint = await Fingerprint(connection, baselineTables);
        await migrator.MigrateAsync(structure);
        Check.That(oldFingerprint == await Fingerprint(connection, baselineTables), "Up preserves every existing user/profile/content/audio/history table byte-for-byte.");
        Check.That(await db.LearningCourses.CountAsync() == 0 && await db.LearningLessonActivities.CountAsync() == 0, "The catalog schema starts empty.");
        var course = LearningCourse.Create(80000, ja.Id, "intro", "入門", "基本を学ぶ。", false, 0, now);
        var unit = LearningUnit.Create(80001, course, "greetings", "挨拶", "挨拶を学ぶ。", false, 0, now);
        var lesson = LearningLesson.Create(80002, unit, "introductions", "自己紹介", "自己紹介ができる。", false, 0, now);
        var deCourse = LearningCourse.Create(82000, de.Id, "intro", "Einführung", "Grundlagen lernen.", false, 0, now);
        var deUnit = LearningUnit.Create(82001, deCourse, "de-greetings", "Begrüßung", "Menschen kennenlernen.", false, 0, now);
        var deLesson = LearningLesson.Create(82002, deUnit, "de-introductions", "Vorstellung", "Sich vorstellen können.", false, 0, now);
        db.LearningCourses.AddRange(course, deCourse);
        db.LearningUnits.AddRange(unit, deUnit);
        db.LearningLessons.AddRange(lesson, deLesson);
        db.LearningCourseTranslations.AddRange(
            LearningCourseTranslation.Create(80003, course, "vi", "Nhập môn", "Học nền tảng.", now),
            LearningCourseTranslation.Create(80006, course, "en", "Introduction", "Learn the basics.", now));
        db.LearningUnitTranslations.AddRange(
            LearningUnitTranslation.Create(80004, unit, "vi", "Chào hỏi", "Làm quen.", now),
            LearningUnitTranslation.Create(80007, unit, "en", "Greetings", "Meet people.", now));
        db.LearningLessonTranslations.AddRange(
            LearningLessonTranslation.Create(80005, lesson, "vi", "Giới thiệu bản thân", "Có thể giới thiệu bản thân.", now),
            LearningLessonTranslation.Create(80008, lesson, "en", "Introductions", "Introduce yourself.", now));
        var sources = await Sources(db, ja.Id);
        var activities = sources.Select(source => LearningLessonActivity.Create(80100 + (int)source.Kind, lesson,
            "step-" + (int)source.Kind, source, false, (int)source.Kind, now)).ToArray();
        db.LearningLessonActivities.AddRange(activities);
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var saved = await db.LearningLessonActivities.AsNoTracking().Where(row => row.LearningLessonId == lesson.Id).OrderBy(row => row.SortOrder).ToArrayAsync();
        Check.That(saved.Length == Enum.GetValues<LearningActivityKind>().Length && saved.Select(row => row.Kind).SequenceEqual(Enum.GetValues<LearningActivityKind>()) &&
            saved.All(row => row.LanguageId == ja.Id && row.Version == 1 && row.CreatedAt.Offset == TimeSpan.Zero), "Every source kind roundtrips through EF and PostgreSQL with explicit scope and UTC.");
        Check.That(saved.Count(row => row.WritingSystemId.HasValue) == 3 && saved.Single(row => row.Kind == LearningActivityKind.VocabularyStudy).VocabularySenseId.HasValue,
            "Writing/handwriting and vocabulary-sense typed source references roundtrip correctly.");
        await Reject($"INSERT INTO learning_courses(id,language_id,code,native_title,native_description,is_published,sort_order,version,created_at,updated_at) VALUES(89000,{ja.Id},'intro','A','B',false,0,1,'{now:O}','{now:O}')", PostgresErrorCodes.UniqueViolation);
        await Reject($"INSERT INTO learning_units(id,learning_course_id,language_id,code,native_title,native_description,is_published,sort_order,version,created_at,updated_at) VALUES(89001,{course.Id},{ja.Id},'greetings','A','B',false,0,1,'{now:O}','{now:O}')", PostgresErrorCodes.UniqueViolation);
        await Reject($"INSERT INTO learning_lessons(id,learning_unit_id,language_id,code,native_title,native_objective,is_published,sort_order,version,created_at,updated_at) VALUES(89002,{unit.Id},{ja.Id},'introductions','A','B',false,0,1,'{now:O}','{now:O}')", PostgresErrorCodes.UniqueViolation);
        var foreign = await Sources(db, de.Id);
        await Reject($"UPDATE learning_units SET learning_course_id={deCourse.Id} WHERE id={unit.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE learning_lessons SET learning_unit_id={deUnit.Id} WHERE id={lesson.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE learning_lesson_activities SET learning_lesson_id={deLesson.Id} WHERE id={saved[0].Id}", PostgresErrorCodes.ForeignKeyViolation);
        var sourceLinks = new[]
        {
            (LearningActivityKind.WritingSystemStudy, "writing_system_id", "writing_systems", saved[0].WritingSystemId, foreign[0].WritingSystemId),
            (LearningActivityKind.PronunciationStudy, "pronunciation_rule_id", "pronunciation_rules", saved[3].PronunciationRuleId, foreign[3].PronunciationRuleId),
            (LearningActivityKind.GrammarStudy, "grammar_point_id", "grammar_points", saved[5].GrammarPointId, foreign[5].GrammarPointId),
            (LearningActivityKind.LearningTopicStudy, "learning_topic_id", "learning_topics", saved[7].LearningTopicId, foreign[7].LearningTopicId),
            (LearningActivityKind.ReadingStudy, "reading_passage_id", "reading_passages", saved[10].ReadingPassageId, foreign[10].ReadingPassageId)
        };
        foreach (var (kind, column, table, sourceId, foreignId) in sourceLinks)
        {
            var target = saved.Single(row => row.Kind == kind);
            await Reject($"UPDATE learning_lesson_activities SET {column}={foreignId} WHERE id={target.Id}", PostgresErrorCodes.ForeignKeyViolation);
            await Reject($"DELETE FROM {table} WHERE id={sourceId}", PostgresErrorCodes.ForeignKeyViolation);
        }
        var vocabulary = saved.Single(row => row.Kind == LearningActivityKind.VocabularyStudy);
        var deVocabulary = foreign.Single(row => row.Kind == LearningActivityKind.VocabularyStudy);
        await Reject($"UPDATE learning_lesson_activities SET vocabulary_entry_id={deVocabulary.VocabularyEntryId}, vocabulary_sense_id={deVocabulary.VocabularySenseId} WHERE id={vocabulary.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"UPDATE learning_lesson_activities SET vocabulary_sense_id={deVocabulary.VocabularySenseId} WHERE id={vocabulary.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"DELETE FROM vocabulary_senses WHERE id={vocabulary.VocabularySenseId}", PostgresErrorCodes.ForeignKeyViolation);
        var handwriting = saved.Single(row => row.Kind == LearningActivityKind.HandwritingPractice);
        var deHandwriting = foreign.Single(row => row.Kind == LearningActivityKind.HandwritingPractice);
        await Reject($"UPDATE learning_lesson_activities SET writing_system_item_id={deHandwriting.WritingSystemItemId} WHERE id={handwriting.Id}", PostgresErrorCodes.ForeignKeyViolation);
        await Reject($"DELETE FROM writing_system_items WHERE id={handwriting.WritingSystemItemId}", PostgresErrorCodes.ForeignKeyViolation);
        foreach (var row in saved)
        {
            await Reject($"UPDATE learning_lesson_activities SET writing_system_id=NULL, writing_system_item_id=NULL, pronunciation_rule_id=NULL, vocabulary_entry_id=NULL, vocabulary_sense_id=NULL, grammar_point_id=NULL, learning_topic_id=NULL, reading_passage_id=NULL WHERE id={row.Id}");
            var extra = row.ReadingPassageId.HasValue ? $"grammar_point_id={saved.Single(x => x.Kind == LearningActivityKind.GrammarStudy).GrammarPointId}" : $"reading_passage_id={passage.Id}";
            await Reject($"UPDATE learning_lesson_activities SET {extra} WHERE id={row.Id}");
            await Reject($"UPDATE learning_lesson_activities SET kind='{(row.ReadingPassageId.HasValue ? "GrammarStudy" : "ReadingStudy")}' WHERE id={row.Id}");
        }
        foreach (var assignment in new[] { "id=0", "language_id=0", "version=0", "sort_order=-1", "code='bad_code'", "kind='Unknown'", "writing_system_id=0", "updated_at=created_at-interval '1 second'" })
            await Reject($"UPDATE learning_lesson_activities SET {assignment} WHERE id={saved[0].Id}");
        await Reject($"UPDATE learning_lesson_activities SET code='{saved[0].Code}' WHERE id={saved[1].Id}", PostgresErrorCodes.UniqueViolation);
        foreach (var (table, id, textColumn) in new[] { ("learning_courses", course.Id, "native_description"), ("learning_units", unit.Id, "native_description"), ("learning_lessons", lesson.Id, "native_objective") })
        {
            foreach (var assignment in new[] { "language_id=0", "version=0", "code='bad_code'", "native_title=' '", textColumn + "=' '", "sort_order=-1", "updated_at=created_at-interval '1 second'" })
                await Reject($"UPDATE {table} SET {assignment} WHERE id={id}");
            await Reject($"UPDATE {table} SET native_title=repeat('x',201) WHERE id={id}", PostgresErrorCodes.StringDataRightTruncation);
        }
        foreach (var (table, id, versionColumn, textColumn, otherId) in new[] {
            ("learning_course_translations", 80003, "course_version", "description", 80006),
            ("learning_unit_translations", 80004, "unit_version", "description", 80007),
            ("learning_lesson_translations", 80005, "lesson_version", "objective", 80008) })
        {
            foreach (var assignment in new[] { "version=0", versionColumn + "=0", "locale='VI'", "title=' '", textColumn + "=' '", "updated_at=created_at-interval '1 second'" })
                await Reject($"UPDATE {table} SET {assignment} WHERE id={id}");
            await Reject($"UPDATE {table} SET locale='en' WHERE id={id}", PostgresErrorCodes.UniqueViolation);
            Check.That(await Scalar($"SELECT count(*) FROM {table} WHERE id IN ({id},{otherId})") == 2, "Preferred and English translations remain distinct.");
        }
        var edit = await db.LearningCourses.SingleAsync(row => row.Id == course.Id);
        edit.Update("改訂", "内容を更新。", true, 1, now.AddMinutes(1));
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        var oldTranslation = await db.LearningCourseTranslations.SingleAsync(row => row.Id == 80003);
        Check.That(oldTranslation.CourseVersion == 1 && edit.Version == 2, "Source edits retain stale translation revision markers.");
        oldTranslation.Update(edit, "Khóa mới", "Nội dung mới.", now.AddMinutes(1));
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        Check.That((await db.LearningCourseTranslations.AsNoTracking().SingleAsync(row => row.Id == 80003)).CourseVersion == 2, "Translation refresh persists its current source version.");
        await Concurrency(database, now.AddMinutes(10), saved[0].Id);
        await BatchRollback(database, ja.Id, sources[0], now.AddMinutes(20));
        // A newly introduced language composes the same graph and typed reading activity.
        var es = Language.Create(7600, "es", "Español", true, 99, now);
        var esCourse = LearningCourse.Create(84000, es.Id, "intro", "Introducción", "Aprender lo básico.", false, 0, now);
        var esUnit = LearningUnit.Create(84001, esCourse, "greetings", "Saludos", "Conocer gente.", false, 0, now);
        var esLesson = LearningLesson.Create(84002, esUnit, "introductions", "Presentación", "Presentarse.", false, 0, now);
        var esPassage = ReadingPassage.Create(84003, es.Id, "intro", "Ana", "Ana estudia español.", false, 0, now);
        db.Languages.Add(es); db.LearningCourses.Add(esCourse); db.LearningUnits.Add(esUnit); db.LearningLessons.Add(esLesson); db.ReadingPassages.Add(esPassage);
        db.LearningLessonActivities.Add(LearningLessonActivity.Create(84004, esLesson, "read", LearningActivitySource.ForReading(esPassage, LearningActivityKind.ReadingStudy), false, 0, now));
        await db.SaveChangesAsync(); db.ChangeTracker.Clear();
        Check.That(await db.LearningLessonActivities.AnyAsync(row => row.Id == 84004 && row.LanguageId == es.Id), "The catalog supports another language with no language-specific schema branches.");
        await Reject("DELETE FROM languages WHERE id=7600", PostgresErrorCodes.ForeignKeyViolation);
        try { await migrator.MigrateAsync(previous); throw new InvalidOperationException("Expected authored catalog guard."); }
        catch (PostgresException error) when (error.SqlState == PostgresErrorCodes.RaiseException)
        { Check.That(await db.LearningCourses.CountAsync() == 3 && await db.LearningLessonActivities.CountAsync() == 13, "Down refuses authored data atomically."); }
        await db.LearningCourses.Where(row => row.Id == course.Id).ExecuteDeleteAsync();
        Check.That(!await db.LearningUnits.AnyAsync(row => row.Id == unit.Id) && !await db.LearningLessons.AnyAsync(row => row.Id == lesson.Id) &&
            !await db.LearningLessonActivities.AnyAsync(row => row.LearningLessonId == lesson.Id) && !await db.LearningCourseTranslations.AnyAsync(row => row.LearningCourseId == course.Id) &&
            !await db.LearningUnitTranslations.AnyAsync(row => row.LearningUnitId == unit.Id) && !await db.LearningLessonTranslations.AnyAsync(row => row.LearningLessonId == lesson.Id) &&
            await db.LearningCourses.AnyAsync(row => row.Id == deCourse.Id), "Deleting one course cascades exactly its hierarchy and translations.");
        await db.LearningCourses.ExecuteDeleteAsync();
        await db.Languages.Where(row => row.Id == 7600).ExecuteDeleteAsync();
        Check.That(oldFingerprint == await Fingerprint(connection, baselineTables), "Authoring and cascade tests preserve all original catalog, personal data and stored audio URLs.");
        await migrator.MigrateAsync(previous);
        Check.That(oldFingerprint == await Fingerprint(connection, baselineTables) && await Scalar("SELECT count(*) FROM information_schema.tables WHERE table_schema='public' AND table_name IN ('learning_courses','learning_course_translations','learning_units','learning_unit_translations','learning_lessons','learning_lesson_translations','learning_lesson_activities')") == 0,
            "Empty Down removes only the seven tables and preserves every prior data table.");
        Check.That(await Scalar("SELECT count(*) FROM pg_constraint WHERE conname IN ('ak_writing_systems_id_language','ak_writing_system_items_id_system','ak_pronunciation_rules_id_language','ak_vocabulary_senses_id_entry','ak_grammar_points_id_language')") == 0,
            "Down removes only its five added source keys.");
        await migrator.MigrateAsync(structure); await migrator.MigrateAsync(structure);
        Check.That(!db.Database.HasPendingModelChanges() && await db.LearningCourses.CountAsync() == 0 && oldFingerprint == await Fingerprint(connection, baselineTables), "Reapply is deterministic and source/history data remains intact.");
    }

    private static async Task<LearningActivitySource[]> Sources(ApplicationDbContext db, long languageId)
    {
        var system = await db.WritingSystems.AsNoTracking().FirstAsync(row => row.LanguageId == languageId);
        var item = await db.WritingSystemItems.AsNoTracking().FirstAsync(row => row.WritingSystemId == system.Id);
        var rule = await db.PronunciationRules.AsNoTracking().FirstAsync(row => row.LanguageId == languageId);
        var entry = await db.VocabularyEntries.AsNoTracking().FirstAsync(row => row.LanguageId == languageId);
        var sense = await db.VocabularySenses.AsNoTracking().FirstAsync(row => row.VocabularyEntryId == entry.Id);
        var grammar = await db.GrammarPoints.AsNoTracking().FirstAsync(row => row.LanguageId == languageId);
        var topic = await db.LearningTopics.AsNoTracking().FirstAsync(row => row.LanguageId == languageId);
        var passage = await db.ReadingPassages.AsNoTracking().FirstAsync(row => row.LanguageId == languageId);
        return [LearningActivitySource.ForWritingSystem(system, LearningActivityKind.WritingSystemStudy), LearningActivitySource.ForWritingSystem(system, LearningActivityKind.WritingSystemPractice),
            LearningActivitySource.ForHandwriting(system, item), LearningActivitySource.ForPronunciation(rule), LearningActivitySource.ForVocabulary(entry, sense),
            LearningActivitySource.ForGrammar(grammar, LearningActivityKind.GrammarStudy), LearningActivitySource.ForGrammar(grammar, LearningActivityKind.GrammarPractice),
            LearningActivitySource.ForTopic(topic, LearningActivityKind.LearningTopicStudy), LearningActivitySource.ForTopic(topic, LearningActivityKind.LearningTopicPractice), LearningActivitySource.ForTopic(topic, LearningActivityKind.ListeningPractice),
            LearningActivitySource.ForReading(passage, LearningActivityKind.ReadingStudy), LearningActivitySource.ForReading(passage, LearningActivityKind.ReadingPractice)];
    }

    private static async Task Concurrency(string database, DateTimeOffset now, long activityId)
    {
        foreach (var (type, id) in new (Type, long)[] { (typeof(LearningCourse), 80000), (typeof(LearningUnit), 80001), (typeof(LearningLesson), 80002),
            (typeof(LearningLessonActivity), activityId), (typeof(LearningCourseTranslation), 80003), (typeof(LearningUnitTranslation), 80004), (typeof(LearningLessonTranslation), 80005) })
        {
            await using var left = ModelChecks.Context(database);
            await using var right = ModelChecks.Context(database);
            var a = (await left.FindAsync(type, id))!; var b = (await right.FindAsync(type, id))!;
            async Task Edit(ApplicationDbContext context, object value)
            {
                switch (value)
                {
                    case LearningCourse row: row.Update("A", "B", false, 3, now); break;
                    case LearningUnit row: row.Update("A", "B", false, 3, now); break;
                    case LearningLesson row: row.Update("A", "B", false, 3, now); break;
                    case LearningLessonActivity row: row.Update(true, 3, now); break;
                    case LearningCourseTranslation row: row.Update(await context.LearningCourses.SingleAsync(source => source.Id == row.LearningCourseId), "A", "B", now); break;
                    case LearningUnitTranslation row: row.Update(await context.LearningUnits.SingleAsync(source => source.Id == row.LearningUnitId), "A", "B", now); break;
                    case LearningLessonTranslation row: row.Update(await context.LearningLessons.SingleAsync(source => source.Id == row.LearningLessonId), "A", "B", now); break;
                }
            }
            await Edit(left, a); await Edit(right, b);
            async Task<bool> Save(ApplicationDbContext context)
            {
                try { await context.SaveChangesAsync(); return true; }
                catch (DbUpdateConcurrencyException) { return false; }
            }
            var winners = await Task.WhenAll(Save(left), Save(right));
            Check.That(winners.Count(value => value) == 1, "Each catalog entity rejects a concurrent stale editor without lost updates.");
        }
    }

    private static async Task BatchRollback(string database, long languageId, LearningActivitySource source, DateTimeOffset now)
    {
        await using (var failed = ModelChecks.Context(database))
        {
            var course = LearningCourse.Create(88000, languageId, "batch", "Batch", "Description", false, 0, now);
            var unit = LearningUnit.Create(88001, course, "batch", "Batch", "Description", false, 0, now);
            var lesson = LearningLesson.Create(88002, unit, "batch", "Batch", "Objective", false, 0, now);
            failed.LearningCourses.Add(course); failed.LearningUnits.Add(unit); failed.LearningLessons.Add(lesson);
            failed.LearningLessonActivities.AddRange(LearningLessonActivity.Create(88003, lesson, "duplicate", source, false, 0, now),
                LearningLessonActivity.Create(88004, lesson, "duplicate", source, false, 1, now));
            try { await failed.SaveChangesAsync(); throw new InvalidOperationException("Expected duplicate step rejection."); }
            catch (DbUpdateException error) when (error.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
            { Check.That(true, "A failing activity insert aborts the authored hierarchy batch."); }
        }
        await using var verify = ModelChecks.Context(database);
        Check.That(!await verify.LearningCourses.AnyAsync(row => row.Id == 88000) && !await verify.LearningUnits.AnyAsync(row => row.Id == 88001) &&
            !await verify.LearningLessons.AnyAsync(row => row.Id == 88002) && !await verify.LearningLessonActivities.AnyAsync(row => row.Id == 88003 || row.Id == 88004), "The failed batch leaves no partial curriculum.");
    }

    private static async Task<IReadOnlyList<string>> ExistingTables(NpgsqlConnection connection)
    {
        var tables = new List<string>();
        await using (var command = new NpgsqlCommand("SELECT tablename FROM pg_tables WHERE schemaname='public' AND tablename NOT IN ('__ef_migrations_history','learning_courses','learning_course_translations','learning_units','learning_unit_translations','learning_lessons','learning_lesson_translations','learning_lesson_activities') ORDER BY tablename", connection))
        await using (var reader = await command.ExecuteReaderAsync())
            while (await reader.ReadAsync()) tables.Add(reader.GetString(0));
        return tables;
    }

    private static async Task<string> Fingerprint(NpgsqlConnection connection, IReadOnlyList<string> tables)
    {
        using var identifiers = new NpgsqlCommandBuilder();
        var hashes = new List<string>();
        foreach (var table in tables)
        {
            await using var command = new NpgsqlCommand($"SELECT md5(COALESCE(jsonb_agg(to_jsonb(t) ORDER BY to_jsonb(t)::text)::text,'')) FROM {identifiers.QuoteIdentifier(table)} AS t", connection);
            hashes.Add(table + "=" + (string)(await command.ExecuteScalarAsync())!);
        }
        return string.Join('|', hashes);
    }
}
