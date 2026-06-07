using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Data.Configurations;

public class ConnectionConfiguration : IEntityTypeConfiguration<Connection>
{
    public void Configure(EntityTypeBuilder<Connection> builder)
    {
        builder.ToTable("Connections");
        BaseEntityConfiguration.ConfigureBaseEntity(builder);
        builder.HasIndex(c => new { c.UserId, c.ConnectedUserId }).IsUnique();

        builder.HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.ConnectedUser)
            .WithMany()
            .HasForeignKey(c => c.ConnectedUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
