namespace Shifter.Core.Entities.Timesheets.Enums;

public enum WorkEventStatus
{
    // Work event has been created but not yet scheduled or started
    Unscheduled,
    // Admin creates or schedules a work event for a user
    Scheduled,
    // User starts working on the work event
    Started,
    // User completes the work event and is ready for approval
    Completed,
    // Admin approves the work event
    Approved,
    // Admin rejects the work event
    Rejected,
    // Admin cancels the work event
    Cancelled
}

