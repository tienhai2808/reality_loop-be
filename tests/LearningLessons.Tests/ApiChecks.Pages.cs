using Application.LearningLessons.Models;
using Domain.Curriculum;
using Domain.LearningLessons;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace LearningLessons.Tests;

internal sealed partial class ApiChecks
{
    private async Task PagesAndReadOnly(string database,TestClock clock)
    {
        await using(var db=ModelChecks.Context(database))
        {
            var profile=await db.LearningProfiles.SingleAsync(row=>row.Id==70001);
            var language=await db.Languages.SingleAsync(row=>row.Id==70010);
            var course=await db.LearningCourses.SingleAsync(row=>row.Id==70020);
            var unit=await db.LearningUnits.SingleAsync(row=>row.Id==70021);
            var lesson=await db.LearningLessons.SingleAsync(row=>row.Id==760010);
            var activity=await db.LearningLessonActivities.SingleAsync(row=>row.Id==760011);
            var system=await db.WritingSystems.SingleAsync(row=>row.Id==70030);
            var source=LearningActivitySource.ForWritingSystem(system,LearningActivityKind.WritingSystemStudy);
            for(var index=0;index<105;index++)
            {
                long id=9_100_000+index*10;
                var input=LearningLessonActivitySnapshot.Create(id+1,activity,source);
                var session=LearningLessonSession.Create(id,Guid.NewGuid(),profile,language,course,unit,lesson,null,[input],clock.GetUtcNow());
                session.Abandon(clock.GetUtcNow());db.LearningLessonSessions.Add(session);
            }
            db.LearningCourses.Add(LearningCourse.Create(760200,70010,"empty-course","Vacío","Sin unidades.",true,10,clock.GetUtcNow()));
            await db.SaveChangesAsync();
        }
        var first=await Read<LearningLessonSessionPage>(await Send(HttpMethod.Get,Root+"/sessions?pageSize=100",queries:1));
        var second=await Read<LearningLessonSessionPage>(await Send(HttpMethod.Get,Root+"/sessions?pageSize=100&before="+first.NextCursor,queries:1));
        await using(var db=ModelChecks.Context(database))
        {
            var total=await db.LearningLessonSessions.CountAsync(row=>row.LearningProfileId==70001);
            Check.That(first.Items.Count==100&&first.NextCursor is not null&&second.NextCursor is null&&first.Items.Count+second.Items.Count==total&&
                !first.Items.Select(row=>row.Id).Intersect(second.Items.Select(row=>row.Id)).Any(),"Maximum history pages use one SQL and keyset pagination without duplicates or omissions.");
        }
        var lessonIds=new HashSet<string>();string? cursor=null;
        do
        {
            var page=await Read<LearningLessonProgressPage>(await Send(HttpMethod.Get,Root+"/progress?pageSize=1"+(cursor is null?"":"&after="+cursor),queries:1));
            foreach(var item in page.Items)Check.That(lessonIds.Add(item.LearningLessonId),"Progress keyset pages do not duplicate lessons.");
            cursor=page.NextCursor;
        }while(cursor is not null);
        Check.That(lessonIds.Count==3,"Progress includes current catalog lessons once each and preserves unstarted rows.");
        var empty=await Read<LearningLessonNextDto>(await Send(HttpMethod.Get,Root+"/next?courseId=760200",queries:1));
        Check.That(empty.IsLanguageEnabled&&!empty.HasPublishedLessons&&!empty.AllCompleted&&empty.Lesson is null,"An empty published course is not reported as completed.");
        var before=await Fingerprint(database);
        using(await Send(HttpMethod.Get,Root+"/progress",queries:1)) { }
        using(await Send(HttpMethod.Get,Root+"/progress/summary",queries:1)) { }
        using(await Send(HttpMethod.Get,Root+"/next",queries:1)) { }
        using(await Send(HttpMethod.Get,Root+"/sessions",queries:1)) { }
        using(await Send(HttpMethod.Get,"/api/v1/learning-profiles/70001/today",queries:3)) { }
        Check.That(before==await Fingerprint(database),"Read-only lesson/progress/Today endpoints preserve every database table.");
        using var raw=await Send(HttpMethod.Get,Root+"/sessions/"+first.Items[0].Id,queries:3);
        var text=await raw.Content.ReadAsStringAsync();
        Check.That(!text.Contains("correctOptionIndex",StringComparison.OrdinalIgnoreCase)&&!text.Contains("drawing",StringComparison.OrdinalIgnoreCase)&&!text.Contains("strokes",StringComparison.OrdinalIgnoreCase),
            "Lesson presentation never copies quiz answers or handwriting drawings into the response.");
        using(await Send(HttpMethod.Post,Root+"/sessions",new { lessonId=70022,lessonVersion=1,requestId=Guid.NewGuid(),oversized=new string('x',5000) },413,0)) { }
    }

    private static async Task RateLimit(string database)
    {
        await using var app=TestApiHost.Build(database,1);await app.StartAsync();using var client=TestApiHost.Client(app);
        var check=new ApiChecks(client,app.Services.GetRequiredService<SqlCommandCounter>());
        using(await check.Send(HttpMethod.Get,Root+"/sessions",queries:1)) { }
        using(var response=await check.Send(HttpMethod.Get,Root+"/sessions",status:429,queries:0))
            Check.That(response.Headers.RetryAfter is not null,"Lesson rate limiting runs before SQL and includes Retry-After.");
        await app.StopAsync();
    }

    private static async Task<string> Fingerprint(string database)
    {
        await using var connection=new NpgsqlConnection(database);await connection.OpenAsync();var tables=new List<string>();
        await using(var command=new NpgsqlCommand("SELECT tablename FROM pg_tables WHERE schemaname='public' ORDER BY tablename",connection))
        await using(var reader=await command.ExecuteReaderAsync())while(await reader.ReadAsync())tables.Add(reader.GetString(0));
        var hashes=new List<string>();using var identifiers=new NpgsqlCommandBuilder();
        foreach(var table in tables)
        {
            await using var command=new NpgsqlCommand($"SELECT md5(COALESCE(jsonb_agg(to_jsonb(t) ORDER BY to_jsonb(t)::text)::text,'')) FROM {identifiers.QuoteIdentifier(table)} AS t",connection);
            hashes.Add((string)(await command.ExecuteScalarAsync())!);
        }
        return string.Join('|',hashes);
    }
}
