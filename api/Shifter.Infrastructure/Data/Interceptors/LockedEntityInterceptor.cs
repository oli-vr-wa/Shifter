using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Shifter.Core.Entities.Timesheets;

namespace Shifter.Infrastructure.Data.Interceptors;

public class LockedEntityInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Check(eventData.Context!);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Check(eventData.Context!);
        return ValueTask.FromResult(result);
    }

    private static void Check(DbContext db)
    {
        foreach (var entry in db.ChangeTracker.Entries<WorkEvent>().Where(x => x.State is EntityState.Modified or EntityState.Deleted))
        {
            var wasLocked = entry.OriginalValues.GetValue<DateTime?>(nameof(WorkEvent.LockedAt)) != null;
            if (wasLocked)
            {
                throw new InvalidOperationException("This work event is locked. Unlock it first.");
            }
        }
    }
}
