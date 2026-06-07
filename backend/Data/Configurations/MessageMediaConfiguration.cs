using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Data.Configurations;

public class MessageMediaConfiguration : IEntityTypeConfiguration<MessageMedia>
{
    public void Configure(EntityTypeBuilder<MessageMedia> builder)
    {
        builder.ToTable("MessageMedia");
        BaseEntityConfiguration.ConfigureBaseEntity(builder);
        builder.Property(m => m.MediaType).HasConversion<string>().HasMaxLength(50);
        builder.Property(m => m.Url).HasMaxLength(1000).IsRequired();

        builder.HasOne(m => m.Message)
            .WithMany(msg => msg.Media)
            .HasForeignKey(m => m.MessageId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
