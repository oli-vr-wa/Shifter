using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shifter.Core.Entities.Timesheets;
using static Shifter.Infrastructure.Data.Configurations.Common.Sql;

namespace Shifter.Infrastructure.Data.Configurations.Timesheets;

public class BreakEventConfiguration : IEntityTypeConfiguration<BreakEvent>
{
    public void Configure(EntityTypeBuilder<BreakEvent> builder)
    {
        builder.ToTable("BreakEvents", t =>
        {
            t.HasCheckConstraint("CK_BreakEvents_Range",
                EndAfterStart(nameof(BreakEvent.StartTime), nameof(BreakEvent.EndTime)));
        });

        builder.Property(be => be.Name).IsRequired().HasMaxLength(50);
        builder.Property(be => be.Notes).HasMaxLength(600);

        builder.HasOne(be => be.UserProfile)
            .WithMany()
            .HasForeignKey(be => be.UserProfileId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(e => new { e.CompanyId, e.UserProfileId, e.StartTime, e.EndTime });
    }
}
