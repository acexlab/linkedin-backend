using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Data.Configurations;

public class CompanyAdminConfiguration : IEntityTypeConfiguration<CompanyAdmin>
{
    public void Configure(EntityTypeBuilder<CompanyAdmin> builder)
    {
        builder.ToTable("CompanyAdmins");
        BaseEntityConfiguration.ConfigureBaseEntity(builder);
        builder.Property(a => a.Role).HasConversion<string>().HasMaxLength(50);
        builder.HasIndex(a => new { a.CompanyId, a.UserId }).IsUnique();

        builder.HasOne(a => a.Company)
            .WithMany(c => c.Admins)
            .HasForeignKey(a => a.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
