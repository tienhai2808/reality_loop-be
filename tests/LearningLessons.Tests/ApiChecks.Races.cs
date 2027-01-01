using Application.LearningLessons.Models;
using Domain.Curriculum;
using Domain.LearningLessons;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LearningLessons.Tests;

internal sealed partial class ApiChecks
{
    private async Task Races(string database,TestClock clock,IServiceProvider services)
    {
        clock.Advance(TimeSpan.FromSeconds(3));
        var key=Guid.NewGuid();
        async Task<(int Status,LearningLessonSessionDto? Dto)> StartConcurrent()
        {
            using var request=new HttpRequestMessage(HttpMethod.Post,Root+"/sessions");request.Headers.Authorization=new("Bearer","lesson-test-a");
            request.Content=System.Net.Http.Json.JsonContent.Create(new { lessonId=760010,lessonVersion=2,requestId=key });
            using var response=await client.SendAsync(request);var body=await response.Content.ReadAsStringAsync();
            var status=(int)response.StatusCode;Check.That(status is 200 or 201,"Concurrent identical starts return created or replay, without an error.");
            return(status,System.Text.Json.JsonSerializer.Deserialize<LearningLessonSessionDto>(body,Json));
        }
        var starts=await Task.WhenAll(StartConcurrent(),StartConcurrent());
        Check.That(starts.Count(row=>row.Status==201)==1&&starts[0].Dto!.Session.Id==starts[1].Dto!.Session.Id,"Concurrent identical start requests create exactly one session.");
        var session=starts[0].Dto!;var path=Root+$"/sessions/{session.Session.Id}/items/{session.NextItemId}/complete";
        async Task<int> CompleteConcurrent()
        {
            using var request=new HttpRequestMessage(HttpMethod.Post,path);request.Headers.Authorization=new("Bearer","lesson-test-a");
            request.Content=System.Net.Http.Json.JsonContent.Create(new { version=session.Session.Version });
            using var response=await client.SendAsync(request);return(int)response.StatusCode;
        }
        var results=await Task.WhenAll(CompleteConcurrent(),CompleteConcurrent());
        Check.That(results.Count(row=>row==200)==1&&results.Count(row=>row==409)==1,"Concurrent completions have one CAS winner and one conflict.");
        var progress=await Read<LearningLessonProgressDto>(await Send(HttpMethod.Get,Root+"/progress/760010",queries:1));
        Check.That(progress.CompletedSessionCount==1&&progress.IsCurrentCompleted,"Concurrent final completion adds one receipt and one progress count.");
        // An explicit failure after the final activity write must roll back root, item, receipt and aggregate.
        var pending=await Start(760010,2);
        await using(var db=ModelChecks.Context(database))
            await db.Database.ExecuteSqlRawAsync("""
                CREATE FUNCTION lesson_test_fail_progress() RETURNS trigger LANGUAGE plpgsql AS $$ BEGIN RAISE EXCEPTION 'test-only rollback'; END $$;
                CREATE TRIGGER lesson_test_progress_failure BEFORE UPDATE ON learning_lesson_progress FOR EACH ROW EXECUTE FUNCTION lesson_test_fail_progress();
                """);
        using(await Send(HttpMethod.Post,Root+$"/sessions/{pending.Session.Id}/items/{pending.NextItemId}/complete",new { version=pending.Session.Version },500)) { }
        await using(var db=ModelChecks.Context(database))
        {
            await db.Database.ExecuteSqlRawAsync("DROP TRIGGER lesson_test_progress_failure ON learning_lesson_progress;DROP FUNCTION lesson_test_fail_progress();");
            var root=await db.LearningLessonSessions.Include(row=>row.Items).SingleAsync(row=>row.Id==long.Parse(pending.Session.Id));
            var summary=await db.LearningLessonProgress.SingleAsync(row=>row.LearningProfileId==70001&&row.LearningLessonId==760010);
            Check.That(root.Status==LearningLessonSessionStatus.InProgress&&root.Version==1&&root.Items.All(row=>row.CompletedAt is null)&&root.ProgressRecordedAt is null&&summary.CompletedSessionCount==1,
                "A failure after writes leaves no partial final activity, receipt or counter.");
        }
        using(await Send(HttpMethod.Post,Root+$"/sessions/{pending.Session.Id}/items/{pending.NextItemId}/complete",new { version=pending.Session.Version },queries:7)) { }
        // Reference deletion between result validation and commit is rejected by the deferred FK.
        var f=new Fixture();long lessonId=761000;clock.Advance(TimeSpan.FromSeconds(3));
        await using(var db=ModelChecks.Context(database))
        {
            var lesson=Domain.Curriculum.LearningLesson.Create(lessonId,f.Unit,"write-only","Escribir","Reconocer una letra.",true,2,Fixture.Now);
            db.LearningLessons.Add(lesson);db.LearningLessonActivities.Add(LearningLessonActivity.Create(761001,lesson,"practice",f.Sources[1],true,0,Fixture.Now));
            await db.SaveChangesAsync();
        }
        var writing=await Start(lessonId,1);
        var proof=f.Practice(LearningActivityKind.WritingSystemPractice,762000,started:clock.GetUtcNow());
        await using(var db=ModelChecks.Context(database)) { db.Add(proof.Result);await db.SaveChangesAsync(); }
        clock.Advance(TimeSpan.FromSeconds(2));
        var hook=services.GetRequiredService<LessonWriteHook>();
        hook.AfterRootUpdate=async()=> { await using var writer=ModelChecks.Context(database);await writer.WritingSystemPracticeSessions.Where(row=>row.Id==762000).ExecuteDeleteAsync(); };
        using(await Send(HttpMethod.Post,Root+$"/sessions/{writing.Session.Id}/items/{writing.NextItemId}/complete",new { version=writing.Session.Version,resultId=762000 },409,hook:true)) { }
        await using(var db=ModelChecks.Context(database))
        {
            var root=await db.LearningLessonSessions.Include(row=>row.Items).SingleAsync(row=>row.Id==long.Parse(writing.Session.Id));
            Check.That(root.Status==LearningLessonSessionStatus.InProgress&&root.Version==1&&root.Items.Single().CompletedAt is null&&root.ProgressRecordedAt is null,
                "Deferred proof FK failure at commit rolls back every curriculum write.");
        }
        using(await Send(HttpMethod.Post,Root+"/sessions/"+writing.Session.Id+"/abandon",new { version=writing.Session.Version },queries:2)) { }
    }
}
