using System.Data.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Curriculum.Tests;

internal sealed class SourceChangeHook(IHttpContextAccessor http) : DbCommandInterceptor
{
    public Func<Task>? AfterPage { get; set; }
    public override async ValueTask<DbDataReader> ReaderExecutedAsync(DbCommand command, CommandExecutedEventData data,
        DbDataReader result, CancellationToken ct = default)
    {
        if (http.HttpContext?.Request.Headers["X-Test-Source-Change"].ToString() == "yes" && command.CommandText.Contains("-- Curriculum/Activities") && AfterPage is { } action)
        {
            AfterPage = null;
            await action();
        }
        return result;
    }
}
