using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Data.Configurations;

public class ProfileViewConfiguration : IEntityTypeConfiguration<ProfileView>
{
    public void Configure(EntityTypeBuilder<ProfileView> builder)
    {
        builder.ToTable("ProfileViews");
        BaseEntityConfiguration.ConfigureBaseEntity(builder);
        builder.HasIndex(v => new { v.ProfileUserId, v.ViewerUserId, v.ViewedAt });

        builder.HasOne(v => v.ProfileUser)
            .WithMany()
            .HasForeignKey(v => v.ProfileUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(v => v.ViewerUser)
            .WithMany()
            .HasForeignKey(v => v.ViewerUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
