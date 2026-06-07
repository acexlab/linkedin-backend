using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Data.Configurations;

public class UserCertificationConfiguration : IEntityTypeConfiguration<UserCertification>
{
    public void Configure(EntityTypeBuilder<UserCertification> builder)
    {
        builder.ToTable("UserCertifications");
        BaseEntityConfiguration.ConfigureBaseEntity(builder);
        builder.Property(c => c.Name).HasMaxLength(200).IsRequired();

        builder.HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
