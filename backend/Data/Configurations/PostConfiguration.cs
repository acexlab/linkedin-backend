using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Data.Configurations;

public class PostConfiguration : IEntityTypeConfiguration<Post>
{
    public void Configure(EntityTypeBuilder<Post> builder)
    {
        builder.ToTable("Posts");
        BaseEntityConfiguration.ConfigureBaseEntity(builder);
        builder.Property(p => p.Content).HasMaxLength(5000).IsRequired();
        builder.Property(p => p.PostType).HasConversion<string>().HasMaxLength(50);
        builder.Property(p => p.Privacy).HasConversion<string>().HasMaxLength(50);

        builder.HasOne(p => p.Author)
            .WithMany()
            .HasForeignKey(p => p.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.OriginalPost)
            .WithMany(p => p.SharedPosts)
            .HasForeignKey(p => p.OriginalPostId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(p => p.Company)
            .WithMany(c => c.Posts)
            .HasForeignKey(p => p.CompanyId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
