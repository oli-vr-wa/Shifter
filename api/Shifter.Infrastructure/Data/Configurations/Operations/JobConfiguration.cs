using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Shifter.Core.Entities.Operations;
using static Shifter.Infrastructure.Data.Configurations.Common.Sql;

namespace Shifter.Infrastructure.Data.Configurations.Operations;

public class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable("Jobs", table =>
        {
            table.HasCheckConstraint("CK_Jobs_ReceivedBeforeTargetStart", 
                EndAfterStart(nameof(Job.ReceivedDate), nameof(Job.TargetStartDate)));
        });

        builder.Property(j => j.Title).IsRequired().HasMaxLength(200);
        builder.Property(j => j.Description).HasMaxLength(4000);
        builder.Property(j => j.PurchaseOrderNumber).HasMaxLength(100);

        builder.Property(j => j.Priority).HasConversion<string>().HasMaxLength(30);
        builder.Property(j => j.Status).HasConversion<string>().HasMaxLength(30);

        builder.HasIndex(j => new { j.CompanyId, j.Status });
        builder.HasIndex(j => new { j.CompanyId, j.ClientId });
    }
}