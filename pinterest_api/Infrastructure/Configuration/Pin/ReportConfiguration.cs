using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations.Pin;
using Domain.Entities.Pin.Report;

public sealed class ReportConfiguration : IEntityTypeConfiguration<Report>
{
    public void Configure(EntityTypeBuilder<Report> builder)
    {
        builder.ToTable("Reports");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Reason).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.Status).HasMaxLength(30).IsRequired();

        builder.HasIndex(x => new { x.Status, x.CreatedAt });
        builder.HasIndex(x => x.ReporterId);

        builder.HasOne(x => x.Reporter)
            .WithMany(x => x.SubmittedReports)
            .HasForeignKey(x => x.ReporterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ReportedUser)
            .WithMany(x => x.ReportsAgainstUser)
            .HasForeignKey(x => x.ReportedUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Pin)
            .WithMany()
            .HasForeignKey(x => x.PinId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
