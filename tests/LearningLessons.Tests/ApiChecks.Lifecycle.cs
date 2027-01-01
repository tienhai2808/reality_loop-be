using System.Net.Http.Json;
using System.Text.Json;
using Application.LearningLessons.Models;
using Application.Today.Models;
using Domain.Curriculum;
using Domain.WritingSystemPractice;
using Microsoft.EntityFrameworkCore;

namespace LearningLessons.Tests;

internal sealed partial class ApiChecks
{
    private async Task<LearningLessonSessionDto> Lifecycle(string database, TestClock clock, LearningLessonSessionDto session)
    {
        var path=Root+"/sessions/"+session.Session.Id;
        using (await Send(HttpMethod.Get,path,status:404,queries:1,user:"b")) { }
        using (await Send(HttpMethod.Get,Root.Replace("70001","77001")+"/sessions/"+session.Session.Id,status:404,queries:1)) { }
        using (await Send(HttpMethod.Post,Root+"/sessions",new { lessonId=70022,lessonVersion=1,requestId=session.Session.RequestId,score=100 },400,0)) { }
        using (await Send(HttpMethod.Post,Root+"/sessions",new { lessonId=760010,lessonVersion=1,requestId=session.Session.RequestId },409,1)) { }
        using (await Send(HttpMethod.Post,Root+"/sessions",new { lessonId=70022,lessonVersion=999,requestId=Guid.NewGuid() },409,3)) { }
        using (await Send(HttpMethod.Post,Root+"/sessions",new { lessonId=70022,lessonVersion=1,requestId=Guid.NewGuid() },409)) { }
        using (await Send(HttpMethod.Post,path+"/items/999999/complete",new { version=session.Session.Version },404,1)) { }
        var later=session.Items.Single(row=>row.Kind==LearningActivityKind.PronunciationStudy);
        using (await Send(HttpMethod.Post,path+"/items/"+later.Id+"/complete",new { version=session.Session.Version },409,1)) { }
        var first=session.Items.First();
        using (await Send(HttpMethod.Post,path+"/items/"+first.Id+"/complete",new { version=1 },409,1)) { }
        var same=await Read<LearningLessonSessionDto>(await Send(HttpMethod.Post,path+"/items/"+first.Id+"/complete",new { version=session.Session.Version },queries:4));
        Check.That(same.Session.Version==session.Session.Version,"Acknowledging the same study at the current version is a no-op.");
        var next=await Read<LearningLessonNextDto>(await Send(HttpMethod.Get,Root+"/next",queries:1));
        var today=await Read<TodayOverviewDto>(await Send(HttpMethod.Get,"/api/v1/learning-profiles/70001/today",queries:3));
        Check.That(next.Lesson!.ActiveSessionId==session.Session.Id&&today.NextLesson!.Lesson!.ActiveSessionId==session.Session.Id,
            "Next and Today link to the active lesson without mixing it into unrelated practice sessions.");
        foreach(var item in session.Items.Where(row=>row.Position>0).OrderBy(row=>row.Position))
        {
            clock.Advance(TimeSpan.FromSeconds(3));
            if(IsPractice(item.Kind))
            {
                using(await Send(HttpMethod.Post,path+"/items/"+item.Id+"/complete",new { version=session.Session.Version },400,1)) { }
                using(await Send(HttpMethod.Post,path+"/items/"+item.Id+"/complete",new { version=session.Session.Version,resultId=999999 },
                    item.Kind==LearningActivityKind.HandwritingPractice?400:404,item.Kind==LearningActivityKind.HandwritingPractice?1:2)) { }
                if(item.Kind==LearningActivityKind.WritingSystemPractice)
                {
                    using(await Send(HttpMethod.Post,path+"/items/"+item.Id+"/complete",new { version=session.Session.Version,resultId=150000 },404,2)) { }
                    var incomplete=WritingSystemPracticeSession.Create(510000,new Fixture().Profile,new Fixture().System,new Fixture().Language,
                        [WritingSystemPracticeQuestion.Create(510001,new Fixture().Character,new Fixture().Reading,[new Fixture().Reading],["a","b"])],clock.GetUtcNow());
                    await using(var db=ModelChecks.Context(database)) { db.Add(incomplete);await db.SaveChangesAsync(); }
                    using(await Send(HttpMethod.Post,path+"/items/"+item.Id+"/complete",new { version=session.Session.Version,resultId=510000 },409,2)) { }
                    var result=await ExistingWritingFlow();
                    session=await Read<LearningLessonSessionDto>(await Send(HttpMethod.Post,path+"/items/"+item.Id+"/complete",
                        new { version=session.Session.Version,resultId=result },queries:6));
                }
                else
                {
                    var f=new Fixture();var offset=f.Content.Count;
                    var proof=f.Practice(item.Kind,520000+(int)item.Kind*1000,started:clock.GetUtcNow());
                    await using(var db=ModelChecks.Context(database)) { db.AddRange(f.Content.Skip(offset));db.Add(proof.Result);await db.SaveChangesAsync(); }
                    clock.Advance(TimeSpan.FromSeconds(2));
                    session=await Read<LearningLessonSessionDto>(await Send(HttpMethod.Post,path+"/items/"+item.Id+"/complete",
                        new { version=session.Session.Version,resultId=proof.Evidence.Id,characterId=proof.Evidence.CharacterId },queries:item.Kind==LearningActivityKind.ReadingPractice?8:6));
                }
            }
            else
            {
                using(await Send(HttpMethod.Post,path+"/items/"+item.Id+"/complete",new { version=session.Session.Version,resultId=1 },400,1)) { }
                session=await Read<LearningLessonSessionDto>(await Send(HttpMethod.Post,path+"/items/"+item.Id+"/complete",new { version=session.Session.Version },queries:5));
            }
        }
        Check.That(session.Session.Status==Domain.LearningLessons.LearningLessonSessionStatus.Completed&&session.Session.CompletedActivityCount==12&&
            session.Session.ProgressRecordedAt is not null&&session.NextItemId is null,"All twelve activity kinds complete one lesson and record one progress receipt.");
        var progress=await Read<LearningLessonProgressDto>(await Send(HttpMethod.Get,Root+"/progress/70022",queries:1));
        var summary=await Read<LearningLessonProgressSummaryDto>(await Send(HttpMethod.Get,Root+"/progress/summary",queries:1));
        Check.That(progress.IsCurrentCompleted&&progress.CompletedSessionCount==1&&summary.CompletedLessons==1&&summary.PreviouslyCompletedLessons==1&&summary.TotalLessons==2,
            "Relational edition checks recognize the complete plan and aggregate it into current progress.");
        next=await Read<LearningLessonNextDto>(await Send(HttpMethod.Get,Root+"/next",queries:1));
        Check.That(next.Lesson!.LearningLessonId=="760010"&&!next.AllCompleted,"Recommendation advances by curriculum order to the next unfinished lesson.");
        using(await Send(HttpMethod.Post,path+"/abandon",new { version=session.Session.Version },409,1)) { }
        return session;
    }

    private async Task<long> ExistingWritingFlow()
    {
        var root="/api/v1/learning-profiles/70001/writing-systems/latin/practice-sessions";
        using var created=await Send(HttpMethod.Post,root,new { questionCount=1 },201);
        using var json=JsonDocument.Parse(await created.Content.ReadAsStringAsync());
        var session=json.RootElement.GetProperty("session");var id=session.GetProperty("id").GetString()!;
        var item=json.RootElement.GetProperty("items")[0];var answer=item.GetProperty("symbol").GetString()!.ToLowerInvariant();
        var options=item.GetProperty("options").EnumerateArray().Select(row=>row.GetString()).ToArray();
        var selected=Array.IndexOf(options,answer);Check.That(selected>=0,"The existing writing API issues a real catalog-backed question.");
        using(await Send(HttpMethod.Post,"/api/v1/learning-profiles/70001/practice-sessions/"+id+"/items/"+item.GetProperty("id").GetString()+"/answer",new { version=session.GetProperty("version").GetInt64(),selectedOptionIndex=selected })) { }
        return long.Parse(id,System.Globalization.CultureInfo.InvariantCulture);
    }

    private static bool IsPractice(LearningActivityKind kind)=>kind is LearningActivityKind.WritingSystemPractice or LearningActivityKind.HandwritingPractice
        or LearningActivityKind.GrammarPractice or LearningActivityKind.LearningTopicPractice or LearningActivityKind.ListeningPractice or LearningActivityKind.ReadingPractice;
}
