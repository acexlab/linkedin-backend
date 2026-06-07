using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Data.Configurations;

public class JobListingConfiguration : IEntityTypeConfiguration<JobListing>
{
    public void Configure(EntityTypeBuilder<JobListing> builder)
    {
        builder.ToTable("JobListings");
        BaseEntityConfiguration.ConfigureBaseEntity(builder);
        builder.Property(j => j.Title).HasMaxLength(200).IsRequired();
        builder.Property(j => j.JobType).HasConversion<string>().HasMaxLength(50);
        builder.Property(j => j.ExperienceLevel).HasConversion<string>().HasMaxLength(50);
        builder.Property(j => j.SalaryMin).HasPrecision(18, 2);
        builder.Property(j => j.SalaryMax).HasPrecision(18, 2);

        builder.HasOne(j => j.Company)
            .WithMany(c => c.JobListings)
            .HasForeignKey(j => j.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(j => j.PostedBy)
            .WithMany()
            .HasForeignKey(j => j.PostedById)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
