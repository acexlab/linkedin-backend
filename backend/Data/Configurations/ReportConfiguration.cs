using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Data.Configurations;

public class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.ToTable("Reports");
        BaseEntityConfiguration.ConfigureBaseEntity(builder);
        builder.Property(r => r.EntityType).HasConversion<string>().HasMaxLength(50);
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(50);
        builder.Property(r => r.Reason).HasMaxLength(1000).IsRequired();

        builder.HasOne(r => r.ReportedByUser)
            .WithMany()
            .HasForeignKey(r => r.ReportedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(r => r.AssignedToAdmin)
            .WithMany()
            .HasForeignKey(r => r.AssignedToAdminId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
