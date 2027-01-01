using Application.LearningLessons.Models;
using Domain.Curriculum;
using Domain.Languages;
using Domain.LearningProfiles;
using Domain.WritingSystems;
using Microsoft.EntityFrameworkCore;

namespace LearningLessons.Tests;

internal sealed partial class ApiChecks
{
    private static async Task SeedApi(string database)
    {
        await using var db = ModelChecks.Context(database); var f = new Fixture();
        db.LearningProfiles.AddRange(f.Profile,
            LearningProfile.Create(70002,70000,"ja","vi","vi",ProficiencyLevel.Beginner,LearningGoal.Study,null,Fixture.Now),
            LearningProfile.Create(70003,70000,"de","vi","vi",ProficiencyLevel.Beginner,LearningGoal.Study,null,Fixture.Now),
            LearningProfile.Create(70004,70000,"fr","vi","vi",ProficiencyLevel.Beginner,LearningGoal.Study,null,Fixture.Now),
            LearningProfile.Create(70005,70000,"ko","vi","vi",ProficiencyLevel.Beginner,LearningGoal.Study,null,Fixture.Now));
        db.Languages.Add(Language.Create(760100,"fr","Français",true,9,Fixture.Now));
        var letter = WritingSystemItem.Create(760000,f.System.Id,"b","B",1,null,null,Fixture.Now);
        db.WritingSystemItems.Add(letter);
        db.WritingSystemItemReadings.Add(WritingSystemItemReading.Create(760001,letter.Id,"b","b","test",null,0,Fixture.Now));
        var quick = LearningLesson.Create(760010,f.Unit,"quick","Rápido","Leer una letra.",true,1,Fixture.Now);
        db.LearningLessons.Add(quick);
        db.LearningLessonActivities.Add(LearningLessonActivity.Create(760011,quick,"study",f.Sources[0],true,0,Fixture.Now));
        db.LearningLessonTranslations.Add(LearningLessonTranslation.Create(760012,quick,"vi","Bài ngắn","Học một chữ.",Fixture.Now));
        db.LearningUnits.Add(LearningUnit.Create(760020,f.Course,"empty","Vacío","Sin lecciones.",true,2,Fixture.Now));
        await db.SaveChangesAsync();
    }

    private async Task GuardsAndCatalog(string database)
    {
        foreach (var path in new[] { "/sessions", "/sessions/123", "/progress", "/progress/summary", "/progress/70022", "/next" })
            using (await Send(HttpMethod.Get,Root+path,status:401,queries:0,user:"none")) { }
        foreach (var path in new[] { "/sessions", "/sessions/123/abandon", "/sessions/123/items/456/complete" })
            using (await Send(HttpMethod.Post,Root+path,new { },401,0,"none")) { }
        foreach (var path in new[] { "/sessions?pageSize=0", "/sessions?pageSize=101", "/sessions?before=-1", "/sessions?before=abc", "/sessions?status=99",
            "/progress?pageSize=101", "/progress?after=+1", "/progress?after=9223372036854775808", "/progress?courseId=0", "/next?courseId=0" })
            using (await Send(HttpMethod.Get,Root+path,status:400,queries:0)) { }
        foreach (var body in new object[] { new { lessonId=70022,lessonVersion=1,requestId=Guid.Empty }, new { lessonId=0,lessonVersion=1,requestId=Guid.NewGuid() },
            new { lessonId=70022,lessonVersion=1,requestId=Guid.NewGuid(),completed=true } })
            using (await Send(HttpMethod.Post,Root+"/sessions",body,400,0)) { }
        foreach (var path in new[] { "/sessions", "/progress" })
            using (await Send(HttpMethod.Get,Root.Replace("70001","77001")+path,status:404,queries:2)) { }
        foreach (var path in new[] { "/next", "/progress/summary", "/progress/70022" })
            using (await Send(HttpMethod.Get,Root+path,status:404,queries:1,user:"b")) { }
        using (await Send(HttpMethod.Post,Root+"/sessions",new { lessonId=70022,lessonVersion=1,requestId=Guid.NewGuid() },404,2,"b")) { }
        using (await Send(HttpMethod.Get,Root+"/progress/999999",status:404,queries:1)) { }
        using (await Send(HttpMethod.Get,Root+"/progress?courseId=999999",status:404,queries:2)) { }
        var empty = await Read<LearningLessonProgressPage>(await Send(HttpMethod.Get,Root+"/progress?unitId=760020",queries:2));
        Check.That(empty.Items.Count==0 && empty.NextCursor is null,"A published empty unit returns a genuine empty progress page.");
        var unitSummary=await Read<LearningLessonProgressSummaryDto>(await Send(HttpMethod.Get,Root+"/progress/summary?unitId=70021",queries:1));
        var emptySummary=await Read<LearningLessonProgressSummaryDto>(await Send(HttpMethod.Get,Root+"/progress/summary?unitId=760020",queries:1));
        Check.That(unitSummary.TotalLessons==2&&emptySummary.TotalLessons==0,"Unit summaries use scoped lesson totals and handle an empty published unit.");
        foreach (var (profile,code,count) in new[] { (70002,"ja",25),(70003,"de",24) })
        {
            var root=Root.Replace("70001",profile.ToString());
            var next=await Read<LearningLessonNextDto>(await Send(HttpMethod.Get,root+"/next",queries:1));
            var summary=await Read<LearningLessonProgressSummaryDto>(await Send(HttpMethod.Get,root+"/progress/summary",queries:1));
            Check.That(next.TargetLanguage==code && next.Lesson is not null && next.Lesson.CourseCode=="intro" && next.Lesson.TranslationLocale=="vi" && summary.TotalLessons==count,
                "Seeded Japanese and German curricula use the same personal API with profile locale and correct totals.");
        }
        foreach (var (profile,enabled) in new[] { (70004,true),(70005,false) })
        {
            var next=await Read<LearningLessonNextDto>(await Send(HttpMethod.Get,Root.Replace("70001",profile.ToString())+"/next",queries:1));
            Check.That(next.IsLanguageEnabled==enabled && !next.HasPublishedLessons && !next.AllCompleted && next.Lesson is null,
                "Empty and unsupported languages are distinct from a completed curriculum.");
        }
        await using var db=ModelChecks.Context(database);
        var de=await db.LearningCourses.Where(row=>db.Languages.Any(language=>language.Id==row.LanguageId&&language.Code=="de")).Select(row=>row.Id).SingleAsync();
        using (await Send(HttpMethod.Get,Root+"/next?courseId="+de,status:404,queries:1)) { }
        using (await Send(HttpMethod.Get,Root+"/progress?courseId="+de,status:404,queries:2)) { }
    }
}
