using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Data.Configurations;

public class PollConfiguration : IEntityTypeConfiguration<Poll>
{
    public void Configure(EntityTypeBuilder<Poll> builder)
    {
        builder.ToTable("Polls");
        BaseEntityConfiguration.ConfigureBaseEntity(builder);
        builder.Property(p => p.Question).HasMaxLength(500).IsRequired();
        builder.HasIndex(p => p.PostId).IsUnique();

        builder.HasOne(p => p.Post)
            .WithOne(p => p.Poll)
            .HasForeignKey<Poll>(p => p.PostId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
