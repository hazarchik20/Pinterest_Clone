using Domain.Entities.Board.BoardSection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Board;

public sealed class BoardSectionConfiguration : IEntityTypeConfiguration<BoardSection>
{
    public void Configure(EntityTypeBuilder<BoardSection> builder)
    {
        builder.ToTable("BoardSections");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.HasIndex(x => new { x.BoardId, x.Name }).IsUnique();

        builder.HasOne(x => x.Board)
            .WithMany(x => x.Sections)
            .HasForeignKey(x => x.BoardId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
