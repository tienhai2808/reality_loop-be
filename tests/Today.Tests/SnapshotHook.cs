using System.Data;
using System.Data.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage;

namespace Today.Tests;

internal sealed class SnapshotHook(IHttpContextAccessor http) : DbCommandInterceptor
{
    public Func<Task>? BeforeContinue { get; set; }
    public IsolationLevel? ObservedIsolation { get; private set; }
    public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command,
        CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken ct = default)
    {
        if (http.HttpContext?.Request.Headers["X-Test-Snapshot"].ToString() == "yes" &&
            command.CommandText.Contains("Today/ContinueLearning", StringComparison.Ordinal) && BeforeContinue is { } callback)
        {
            BeforeContinue = null;
            ObservedIsolation = eventData.Context!.Database.CurrentTransaction!.GetDbTransaction().IsolationLevel;
            await callback();
        }
        return result;
    }
}
