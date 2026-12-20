using Domain.Entities.Pin.PinLike;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Pin;

public sealed class PinLikeConfiguration : IEntityTypeConfiguration<PinLike>
{
    public void Configure(EntityTypeBuilder<PinLike> builder)
    {
        builder.ToTable("PinLikes");
        builder.HasKey(x => new { x.UserId, x.PinId });

        builder.HasIndex(x => new { x.PinId, x.CreatedAt });

        builder.HasOne(x => x.User)
            .WithMany(x => x.Likes)
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Pin)
            .WithMany(x => x.Likes)
            .HasForeignKey(x => x.PinId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
