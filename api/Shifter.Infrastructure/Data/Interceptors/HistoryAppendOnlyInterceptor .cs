using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Shifter.Core.Entities.Timesheets;

namespace Shifter.Infrastructure.Data.Interceptors;

public class HistoryAppendOnlyInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        EnsureAppendedOnly(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        EnsureAppendedOnly(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private static void EnsureAppendedOnly(DbContext? context)
    {
        if (context is null) return;

        var violation = context.ChangeTracker.Entries<WorkEventHistory>()
            .FirstOrDefault(e => e.State is EntityState.Modified or EntityState.Deleted);

        if (violation is not null)
        {
            throw new InvalidOperationException($"WorkEventHistory is append-only. Attempted to {violation.State.ToString().ToLower()} entry {violation.Entity.Id}.");
        }
    }
}
