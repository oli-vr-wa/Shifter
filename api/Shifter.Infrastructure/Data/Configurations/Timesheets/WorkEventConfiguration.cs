using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shifter.Core.Entities.Timesheets;
using Shifter.Core.Entities.Timesheets.Enums;
using static Shifter.Infrastructure.Data.Configurations.Common.Sql;

namespace Shifter.Infrastructure.Data.Configurations.Timesheets;

public class WorkEventConfiguration : IEntityTypeConfiguration<WorkEvent>
{
    public void Configure(EntityTypeBuilder<WorkEvent> builder)
    {
        builder.ToTable("WorkEvents", t =>
        {
            t.HasCheckConstraint("CK_WorkEvents_ScheduledRange",
                EndAfterStart(nameof(WorkEvent.ScheduledStartTime), nameof(WorkEvent.ScheduledEndTime)));

            t.HasCheckConstraint("CK_WorkEvents_ActualRange",
                EndAfterStart(nameof(WorkEvent.ActualStartTime), nameof(WorkEvent.ActualEndTime)));
            
            t.HasCheckConstraint("CK_WorkEvents_JobRule",
                Or(
                    And(
                        Eq(nameof(WorkEvent.Type), nameof(WorkEventType.JobTask)), 
                        IsNotNull(nameof(WorkEvent.JobId))),
                    And(
                        Eq(nameof(WorkEvent.Type), nameof(WorkEventType.StandardShift)), 
                        IsNull(nameof(WorkEvent.JobId)))
                ));

            t.HasCheckConstraint("CK_WorkEvents_LockedMustBeApproved",
               NullOrStatus(nameof(WorkEvent.LockedAt), nameof(WorkEvent.Status), nameof(WorkEventStatus.Approved)));
        });

        // Store enums as strings in the database for better readability and maintainability.
        builder.Property(e => e.Type).HasConversion<string>().HasMaxLength(30);
        builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(30);

        builder.Property(we => we.Title).IsRequired().HasMaxLength(50);
        builder.Property(we => we.Description).HasMaxLength(600);
        builder.Property(we => we.Notes).HasMaxLength(600);

        // Relationships: restric deletes so nothing silently cascades.
        builder.HasOne(e => e.UserProfile)
            .WithMany()
            .HasForeignKey(e => e.UserProfileId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Job)
            .WithMany()
            .HasForeignKey(e => e.JobId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.Job)
            .WithMany(j => j.WorkEvents)
            .HasForeignKey(e => e.JobId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.AssignedByUser)
            .WithMany()
            .HasForeignKey(e => e.AssignedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(e => e.CreatedByUser)
            .WithMany()
            .HasForeignKey(e => e.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        // Indexes for calendar and conflict queries.
        builder.HasIndex(e => new { e.CompanyId, e.UserProfileId, e.ScheduledStartTime, e.ScheduledEndTime });
        builder.HasIndex(e => new { e.CompanyId, e.JobId });
        builder.HasIndex(e => new { e.CompanyId, e.Status });
    }
}
