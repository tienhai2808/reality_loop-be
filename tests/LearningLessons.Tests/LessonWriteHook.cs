using System.Data.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace LearningLessons.Tests;

internal sealed class LessonWriteHook(IHttpContextAccessor http):DbCommandInterceptor
{
    public Func<Task>? AfterRootUpdate { get; set; }
    public override async ValueTask<int> NonQueryExecutedAsync(DbCommand command,CommandExecutedEventData data,int result,CancellationToken ct=default)
    {
        if(http.HttpContext?.Request.Headers.ContainsKey("X-Test-Delete-Proof")==true&&command.CommandText.StartsWith("UPDATE learning_lesson_sessions",StringComparison.Ordinal)&&AfterRootUpdate is { } callback)
        { AfterRootUpdate=null;await callback(); }
        return result;
    }
}
