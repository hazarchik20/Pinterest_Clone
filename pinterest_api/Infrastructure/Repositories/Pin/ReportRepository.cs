using Aplication.Abstraction.Persistance.Pin.Report;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Pin;
using Domain.Entities.Pin.Report;

public sealed class ReportRepository : RepositoryBase<Report>, IReportRepository
{
    public ReportRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Report>> GetPendingAsync(
        int skip, int take, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Where(x => x.Status == "Pending")
            .OrderBy(x => x.CreatedAt)
            .Skip(Math.Max(0, skip))
            .Take(Math.Max(0, take))
            .Include(x => x.Reporter)
            .Include(x => x.ReportedUser)
            .Include(x => x.Pin)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Report>> GetByReporterIdAsync(
        Guid reporterId, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Where(x => x.ReporterId == reporterId)
            .OrderByDescending(x => x.CreatedAt)
            .Include(x => x.ReportedUser)
            .Include(x => x.Pin)
            .ToListAsync(cancellationToken);
}
