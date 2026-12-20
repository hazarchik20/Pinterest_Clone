using Domain.Entities.User.UserBlock;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.User;

public sealed class UserBlockConfiguration : IEntityTypeConfiguration<UserBlock>
{
    public void Configure(EntityTypeBuilder<UserBlock> builder)
    {
        builder.ToTable("UserBlocks");
        builder.HasKey(x => x.Id);
        builder.HasIndex(x => new { x.BlockerId, x.BlockedUserId }).IsUnique();

        builder.HasOne(x => x.Blocker)
            .WithMany(x => x.BlockedUsers)
            .HasForeignKey(x => x.BlockerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.BlockedUser)
            .WithMany(x => x.BlockedByUsers)
            .HasForeignKey(x => x.BlockedUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.ToTable(t => t.HasCheckConstraint(
            "CK_UserBlocks_DifferentUsers", "[BlockerId] <> [BlockedUserId]"));
    }
}
