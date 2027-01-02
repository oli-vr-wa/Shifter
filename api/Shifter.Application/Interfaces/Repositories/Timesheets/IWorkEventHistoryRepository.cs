using Shifter.Core.Entities.Timesheets;
using Shifter.Core.Entities.Timesheets.Enums;

namespace Shifter.Application.Interfaces.Repositories.Timesheets;

public interface IWorkEventHistoryRepository
{
    /// <summary>
    /// Adds a new work event history record to the repository.
    /// </summary>
    /// <param name="workEventHistory">The work event history record to add.</param>
    void Add(WorkEventHistory workEventHistory);

    /// <summary>
    /// Gets the status of the most recent work event.
    /// </summary>
    /// <param name="workEventId">The identifier of the work event.</param>
    /// <returns>The most recent work event status, or <see langword="null"/> when no status is available.</returns>
    WorkEventStatus? GetLastWorkEventStatus(Guid workEventId);

    /// <summary>
    /// Gets the status of the most recent break event.
    /// </summary>
    /// <param name="breakEventId">The identifier of the break event.</param>
    /// <returns>The most recent break event status, or <see langword="null"/> when no status is available.</returns>
    WorkEventStatus? GetLastBreakEventStatus(Guid breakEventId);
}
