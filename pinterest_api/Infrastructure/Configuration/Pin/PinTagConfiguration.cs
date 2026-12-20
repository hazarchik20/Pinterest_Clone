using Domain.Entities.Pin.PinTag;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Pin;

public sealed class PinTagConfiguration : IEntityTypeConfiguration<PinTag>
{
    public void Configure(EntityTypeBuilder<PinTag> builder)
    {
        builder.ToTable("PinTags");
        builder.HasKey(x => new { x.PinId, x.TagId });

        builder.HasOne(x => x.Pin)
            .WithMany(x => x.PinTags)
            .HasForeignKey(x => x.PinId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Tag)
            .WithMany(x => x.PinTags)
            .HasForeignKey(x => x.TagId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
