using Shifter.Application.Interfaces.Repositories.Timesheets;
using Shifter.Application.Interfaces.Services.Timesheets;
using Shifter.Application.Interfaces.Tenant;
using Shifter.Core.Entities.Location;
using Shifter.Core.Entities.Timesheets;
using Shifter.Core.Entities.Timesheets.Enums;

namespace Shifter.Application.Services.Timesheets.Handlers;

public class WorkEventHistoryLogHandler(
    IWorkEventHistoryRepository workEventHistoryRepository,
    ITenantService tenantService) : IWorkEventHistoryLogHandler
{
    private readonly IWorkEventHistoryRepository _workEventHistoryRepository = workEventHistoryRepository;
    private readonly ITenantService _tenantService = tenantService;

    /// <inheritdoc />
    public void AddWorkEventHistoryLog(Guid workEventId, WorkEventAction action, WorkEventStatus status, Address? addressLocation)
    {
        if (workEventId == Guid.Empty)        
            throw new ArgumentException("Work event ID cannot be empty.", nameof(workEventId));

        var lastStatus = _workEventHistoryRepository.GetLastWorkEventStatus(workEventId);
        var logEntry = InitializeWorkEventHistoryLog(action, status, lastStatus, addressLocation);
        logEntry.WorkEventId = workEventId;

        _workEventHistoryRepository.Add(logEntry);
    }

    /// <inheritdoc />
    public void AddBreakEventHistoryLog(Guid breakEventId, WorkEventAction action, WorkEventStatus status, Address? addressLocation)
    {
        if (breakEventId == Guid.Empty)
            throw new ArgumentException("Break event ID cannot be empty.", nameof(breakEventId));

        var lastStatus = _workEventHistoryRepository.GetLastBreakEventStatus(breakEventId);
        var logEntry = InitializeWorkEventHistoryLog(action, status, lastStatus, addressLocation);
        logEntry.BreakEventId = breakEventId;

        _workEventHistoryRepository.Add(logEntry);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="WorkEventHistory"/> class with the provided status and description.
    /// </summary>
    /// <param name="status">The work event status.</param>
    /// <param name="description">The description of the work event history.</param>
    /// <param name="addressLocation">The address location associated with the work event history.</param>
    /// <returns>A new instance of the <see cref="WorkEventHistory"/> class.</returns>
    private WorkEventHistory InitializeWorkEventHistoryLog(WorkEventAction action, WorkEventStatus newStatus, WorkEventStatus? previousStatus, Address? addressLocation)
    {
        return new WorkEventHistory
        {
            Action = action,
            NewStatus = newStatus,
            PreviousStatus = previousStatus,
            CreatedAt = DateTime.UtcNow,
            ActionPerformedAt = DateTime.UtcNow,
            ActionPerformedByUserId = _tenantService.GetCurrentUserId(),
            ActionPerformedAtAddress = addressLocation
        };
    }
}
