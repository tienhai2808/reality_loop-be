using Application.LearningLessons.Models;
using Domain.Curriculum;
using Microsoft.EntityFrameworkCore;

namespace LearningLessons.Tests;

internal sealed partial class ApiChecks
{
    private async Task Revisions(string database, TestClock clock, LearningLessonSessionDto historical)
    {
        clock.Advance(TimeSpan.FromSeconds(3));
        await using(var db=ModelChecks.Context(database))
        {
            var activity=await db.LearningLessonActivities.SingleAsync(row=>row.Id==71000);
            activity.Update(true,30,clock.GetUtcNow());await db.SaveChangesAsync();
        }
        var history=await Read<LearningLessonSessionDto>(await Send(HttpMethod.Get,Root+"/sessions/"+historical.Session.Id,queries:3));
        var summary=await Read<LearningLessonProgressSummaryDto>(await Send(HttpMethod.Get,Root+"/progress/summary",queries:1));
        Check.That(!history.IsContentCurrent&&history.Session.ContentRevision==historical.Session.ContentRevision&&history.Session.Title==historical.Session.Title&&
            summary.CompletedLessons==0&&summary.PreviouslyCompletedLessons==1,"Child edits invalidate current completion without rewriting past sessions or erasing historical progress.");
        var current=await Start(760010,1);
        clock.Advance(TimeSpan.FromSeconds(3));
        await using(var db=ModelChecks.Context(database))
        {
            var lesson=await db.LearningLessons.SingleAsync(row=>row.Id==760010);
            lesson.Update("Nuevo título","Nuevo objetivo.",true,1,clock.GetUtcNow());await db.SaveChangesAsync();
        }
        var stale=await Read<LearningLessonSessionDto>(await Send(HttpMethod.Get,Root+"/sessions/"+current.Session.Id,queries:3));
        Check.That(!stale.IsContentCurrent&&stale.Session.LessonVersion==1&&stale.Session.Title=="Bài ngắn","Resume preserves old lesson text and reports an outdated plan.");
        using(await Send(HttpMethod.Post,Root+$"/sessions/{current.Session.Id}/items/{current.NextItemId}/complete",new { version=current.Session.Version },409,3)) { }
        using(await Send(HttpMethod.Post,Root+"/sessions/"+current.Session.Id+"/abandon",new { version=current.Session.Version },queries:2)) { }
        using(await Send(HttpMethod.Post,Root+"/sessions",new { lessonId=760010,lessonVersion=1,requestId=Guid.NewGuid() },409,3)) { }
        var fresh=await Start(760010,2);
        Check.That(fresh.TranslationLocale is null&&fresh.Session.Title=="Nuevo título"&&fresh.Session.ExplanationLanguage=="vi","Stale translations fall back to frozen native text for the new edition.");
        using(await Send(HttpMethod.Post,Root+"/sessions/"+fresh.Session.Id+"/abandon",new { version=fresh.Session.Version },queries:2)) { }
        using(await Send(HttpMethod.Post,Root+"/sessions/"+fresh.Session.Id+"/abandon",new { version=fresh.Session.Version+1 },queries:2)) { }
        await using(var db=ModelChecks.Context(database))
            await db.Languages.Where(row=>row.Id==70010).ExecuteUpdateAsync(set=>set.SetProperty(row=>row.IsEnabled,false));
        var disabled=await Read<LearningLessonNextDto>(await Send(HttpMethod.Get,Root+"/next",queries:1));
        var disabledHistory=await Read<LearningLessonSessionDto>(await Send(HttpMethod.Get,Root+"/sessions/"+historical.Session.Id,queries:2));
        Check.That(!disabled.IsLanguageEnabled&&disabled.Lesson is null&&!disabled.AllCompleted&&disabledHistory.Items.All(row=>row.CurrentActivity is null),
            "Disabled languages stop recommendations while owned historical snapshots remain readable.");
        await using(var db=ModelChecks.Context(database))
            await db.Languages.Where(row=>row.Id==70010).ExecuteUpdateAsync(set=>set.SetProperty(row=>row.IsEnabled,true));
        await using(var db=ModelChecks.Context(database))
            await db.LearningLessons.Where(row=>row.Id==70022).ExecuteUpdateAsync(set=>set.SetProperty(row=>row.IsPublished,false));
        using(await Send(HttpMethod.Get,Root+"/progress/70022",status:404,queries:1)) { }
        using(await Send(HttpMethod.Get,Root+"/sessions/"+historical.Session.Id,queries:2)) { }
        await using(var db=ModelChecks.Context(database))
            await db.LearningLessons.Where(row=>row.Id==70022).ExecuteUpdateAsync(set=>set.SetProperty(row=>row.IsPublished,true));
        clock.Advance(TimeSpan.FromSeconds(3));
        await using(var db=ModelChecks.Context(database))
        {
            var template=await db.HandwritingTemplates.SingleAsync(row=>row.Id==70033);template.SetPublished(false,clock.GetUtcNow());await db.SaveChangesAsync();
        }
        using(await Send(HttpMethod.Post,Root+"/sessions",new { lessonId=70022,lessonVersion=1,requestId=Guid.NewGuid() },409,3)) { }
        await using(var db=ModelChecks.Context(database))
        {
            var template=await db.HandwritingTemplates.SingleAsync(row=>row.Id==70033);template.SetPublished(true,clock.GetUtcNow());await db.SaveChangesAsync();
        }
    }

    private async Task<LearningLessonSessionDto> Start(long lessonId,long lessonVersion,Guid? request=null) =>
        await Read<LearningLessonSessionDto>(await Send(HttpMethod.Post,Root+"/sessions",new { lessonId,lessonVersion,requestId=request??Guid.NewGuid() },201,7));
}
