using Shifter.Application.Interfaces.Repositories.Timesheets;
using Shifter.Core.Entities.Timesheets;
using Shifter.Core.Entities.Timesheets.Enums;
using Shifter.Infrastructure.Data;

namespace Shifter.Infrastructure.Repositories.Timesheets;

public class WorkEventHistoryRepository(ShifterDbContext dbContext) : IWorkEventHistoryRepository
{
    private readonly ShifterDbContext _dbContext = dbContext;

    /// <inheritdoc />
    public void Add(WorkEventHistory workEventHistory) => _dbContext.WorkEventHistories.Add(workEventHistory);

    /// <inheritdoc />
    public WorkEventStatus? GetLastBreakEventStatus(Guid breakEventId)
    {
        var breakEventHistory = _dbContext.WorkEventHistories
            .Where(weh => weh.BreakEventId == breakEventId)
            .OrderByDescending(weh => weh.CreatedAt)
            .FirstOrDefault();

        return breakEventHistory?.NewStatus;
    }

    /// <inheritdoc />
    public WorkEventStatus? GetLastWorkEventStatus(Guid workEventId)
    {
        var workEventHistory = _dbContext.WorkEventHistories
            .Where(weh => weh.WorkEventId == workEventId)
            .OrderByDescending(weh => weh.CreatedAt)
            .FirstOrDefault();

        return workEventHistory?.NewStatus;

    }
}
