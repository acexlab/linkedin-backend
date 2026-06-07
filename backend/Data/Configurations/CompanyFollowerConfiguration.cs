using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Data.Configurations;

public class CompanyFollowerConfiguration : IEntityTypeConfiguration<CompanyFollower>
{
    public void Configure(EntityTypeBuilder<CompanyFollower> builder)
    {
        builder.ToTable("CompanyFollowers");
        BaseEntityConfiguration.ConfigureBaseEntity(builder);
        builder.HasIndex(f => new { f.CompanyId, f.UserId }).IsUnique();

        builder.HasOne(f => f.Company)
            .WithMany(c => c.Followers)
            .HasForeignKey(f => f.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(f => f.User)
            .WithMany()
            .HasForeignKey(f => f.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
