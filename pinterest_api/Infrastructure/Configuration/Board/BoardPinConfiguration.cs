using Domain.Entities.Board.BoardPin;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Board;

public sealed class BoardPinConfiguration : IEntityTypeConfiguration<BoardPin>
{
    public void Configure(EntityTypeBuilder<BoardPin> builder)
    {
        builder.ToTable("BoardPins");
        builder.HasKey(x => new { x.BoardId, x.PinId });

        builder.HasIndex(x => new { x.PinId, x.SavedAt });

        builder.HasOne(x => x.Board)
            .WithMany(x => x.BoardPins)
            .HasForeignKey(x => x.BoardId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Pin)
            .WithMany(x => x.BoardPins)
            .HasForeignKey(x => x.PinId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.BoardSection)
            .WithMany(x => x.BoardPins)
            .HasForeignKey(x => x.BoardSectionId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
