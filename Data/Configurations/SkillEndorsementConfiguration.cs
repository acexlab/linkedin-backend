using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProLink.Domain.Entities;

namespace ProLink.Infrastructure.Data.Configurations;

public class SkillEndorsementConfiguration : IEntityTypeConfiguration<SkillEndorsement>
{
    public void Configure(EntityTypeBuilder<SkillEndorsement> builder)
    {
        builder.ToTable("SkillEndorsements");
        BaseEntityConfiguration.ConfigureBaseEntity(builder);
        builder.HasIndex(e => new { e.UserSkillId, e.EndorsedByUserId }).IsUnique();

        builder.HasOne(e => e.UserSkill)
            .WithMany(s => s.Endorsements)
            .HasForeignKey(e => e.UserSkillId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(e => e.EndorsedByUser)
            .WithMany()
            .HasForeignKey(e => e.EndorsedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
