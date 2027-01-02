using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shifter.Core.Entities.Timesheets;
using static Shifter.Infrastructure.Data.Configurations.Common.Sql;

namespace Shifter.Infrastructure.Data.Configurations.Timesheets;

public class WorkEventHistoryConfiguration : IEntityTypeConfiguration<WorkEventHistory>
{
    public void Configure(EntityTypeBuilder<WorkEventHistory> builder)
    {
        builder.ToTable("WorkEventHistories", t =>
            t.HasCheckConstraint("CK_WorkEventHistories_OneParentEvent",
                Or(
                    And(
                        IsNotNull(nameof(WorkEventHistory.WorkEventId)),
                        IsNull(nameof(WorkEventHistory.BreakEventId))),
                    And(
                        IsNull(nameof(WorkEventHistory.WorkEventId)),
                        IsNotNull(nameof(WorkEventHistory.BreakEventId)))
                )));

        builder.Property(h => h.Action).HasConversion<string>().HasMaxLength(30);
        builder.Property(h => h.Source).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.PreviousStatus).HasConversion<string>().HasMaxLength(30);
        builder.Property(h => h.NewStatus).HasConversion<string>().HasMaxLength(30);
        builder.Property(h => h.Changes).HasColumnType("jsonb");
        builder.Property(h => h.Reason).HasMaxLength(1000);

        builder.HasOne(h => h.WorkEvent)
            .WithMany()
            .HasForeignKey(h => h.WorkEventId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(h => h.BreakEvent)
            .WithMany()
            .HasForeignKey(h => h.BreakEventId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(h => new { h.WorkEventId, h.ActionPerformedAt });
        builder.HasIndex(h => new { h.BreakEventId, h.ActionPerformedAt });
        builder.HasIndex(h => new { h.CompanyId, h.ActionPerformedAt });
    }
}
