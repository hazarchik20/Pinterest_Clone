using Aplication.Abstraction.Persistance.Pin.PinLike;
using Domain.Entities.Pin.PinLike;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Pin;
using Domain.Entities.Pin;

public sealed class PinLikeRepository : IPinLikeRepository
{
    private readonly AppDbContext _context;

    public PinLikeRepository(AppDbContext context) => _context = context;

    public Task AddAsync(PinLike like, CancellationToken cancellationToken = default)
        => _context.PinLikes.AddAsync(like, cancellationToken).AsTask();

    public async Task RemoveAsync(Guid userId, Guid pinId, CancellationToken cancellationToken = default)
    {
        var like = await _context.PinLikes.FirstOrDefaultAsync(
            x => x.UserId == userId && x.PinId == pinId,
            cancellationToken);

        if (like is not null)
            _context.PinLikes.Remove(like);
    }

    public Task<bool> IsLikedAsync(Guid userId, Guid pinId, CancellationToken cancellationToken = default)
        => _context.PinLikes.AnyAsync(
            x => x.UserId == userId && x.PinId == pinId,
            cancellationToken);

    public Task<int> CountByPinIdAsync(Guid pinId, CancellationToken cancellationToken = default)
        => _context.PinLikes.CountAsync(x => x.PinId == pinId, cancellationToken);

    public async Task<IReadOnlyList<Pin>> GetLikedPinsByUserIdAsync(
        Guid userId, int skip, int take, CancellationToken cancellationToken = default)
        => await _context.PinLikes.AsNoTracking()
            .Where(x => x.UserId == userId && !x.Pin.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .Skip(Math.Max(0, skip))
            .Take(Math.Max(0, take))
            .Select(x => x.Pin)
            .Include(x => x.User)
            .Include(x => x.PinTags).ThenInclude(x => x.Tag)
            .ToListAsync(cancellationToken);
}
