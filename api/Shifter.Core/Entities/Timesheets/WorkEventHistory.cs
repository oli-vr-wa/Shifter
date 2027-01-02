using Shifter.Core.Entities.Audit;
using Shifter.Core.Entities.Common;
using Shifter.Core.Entities.Location;
using Shifter.Core.Entities.Tenant;
using Shifter.Core.Entities.Timesheets.Enums;

namespace Shifter.Core.Entities.Timesheets;

public class WorkEventHistory : BaseEntity, IMultiTenant
{
    public Guid CompanyId { get; set; }

    // The work event or break event that this history entry is associated with. Only one of these should be set for a given history entry.
    public Guid? WorkEventId { get; set; }
    public WorkEvent? WorkEvent { get; set; }
    public Guid? BreakEventId { get; set; }
    public BreakEvent? BreakEvent { get; set; }

    // The action that was performed, who and when
    public WorkEventAction Action { get; set; } 
    public Guid ActionPerformedByUserId { get; set; }
    public UserProfile ActionPerformedByUser { get; set; } = null!;
    public DateTime ActionPerformedAt { get; set; } = DateTime.UtcNow;
    public HistorySource Source { get; set; } // The source of the action (e.g., Web, Mobile, API).

    public WorkEventStatus? PreviousStatus { get; set; } 
    public WorkEventStatus? NewStatus { get; set; }

    // A JSON string representing the changes made to the work event or break event.
    public string? Changes { get; set; }

    // Optional reason for the action (e.g., reason for rejection or cancellation).
    public string? Reason { get; set; }

    // Optional address where the action was performed (e.g., for location tracking purposes).
    public int? ActionPerformedAtAddressId { get; set; }
    public Address? ActionPerformedAtAddress { get; set; }
}
