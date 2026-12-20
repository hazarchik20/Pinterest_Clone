using Aplication.Abstraction.Persistance.Pin;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Pin;
using Domain.Entities.Pin;

public sealed class PinRepository : RepositoryBase<Pin>, IPinRepository
{
    public PinRepository(AppDbContext context) : base(context) { }

    public Task<Pin?> GetByIdWithDetailsAsync(Guid pinId, CancellationToken cancellationToken = default)
        => DbSet.AsNoTracking()
            .Where(x => x.Id == pinId && !x.IsDeleted)
            .Include(x => x.User)
            .Include(x => x.PinTags)
                .ThenInclude(x => x.Tag)
            .Include(x => x.Likes)
            .Include(x => x.Comments.Where(c => !c.IsDeleted && c.ParentCommentId == null))
                .ThenInclude(x => x.User)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<Pin>> GetByUserIdAsync(
        Guid userId, int skip, int take, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Where(x => x.UserId == userId && !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Skip(Math.Max(0, skip))
            .Take(Math.Max(0, take))
            .Include(x => x.User)
            .Include(x => x.PinTags).ThenInclude(x => x.Tag)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Pin>> SearchAsync(
        string? searchText, string? tagName, Guid? userId,
        int skip, int take, CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsNoTracking()
            .Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var term = searchText.Trim();
            query = query.Where(x =>
                x.Title.Contains(term) ||
                (x.Description != null && x.Description.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(tagName))
        {
            var normalizedTag = tagName.Trim();
            query = query.Where(x => x.PinTags.Any(pt => pt.Tag.Name == normalizedTag));
        }

        if (userId.HasValue)
            query = query.Where(x => x.UserId == userId.Value);

        return await query
            .OrderByDescending(x => x.CreatedAt)
            .Skip(Math.Max(0, skip))
            .Take(Math.Max(0, take))
            .Include(x => x.User)
            .Include(x => x.PinTags).ThenInclude(x => x.Tag)
            .ToListAsync(cancellationToken);
    }

    public Task<int> CountByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        => DbSet.CountAsync(x => x.UserId == userId && !x.IsDeleted, cancellationToken);

    public async Task SoftDeleteAsync(Guid pinId, Guid userId, CancellationToken cancellationToken = default)
    {
        var pin = await DbSet.FirstOrDefaultAsync(
            x => x.Id == pinId && x.UserId == userId && !x.IsDeleted,
            cancellationToken);

        if (pin is not null)
        {
            pin.IsDeleted = true;
            pin.UpdatedAt = DateTime.UtcNow;
        }
    }
}
