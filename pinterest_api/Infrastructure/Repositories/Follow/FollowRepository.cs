using Aplication.Abstraction.Persistance.Follow;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Follow;
using Domain.Entities.Follow;
using Domain.Entities.User;

public sealed class FollowRepository : IFollowRepository
{
    private readonly AppDbContext _context;

    public FollowRepository(AppDbContext context) => _context = context;

    public Task AddAsync(Follow follow, CancellationToken cancellationToken = default)
        => _context.Follows.AddAsync(follow, cancellationToken).AsTask();

    public Task<bool> IsFollowingAsync(Guid followerId, Guid followingId, CancellationToken cancellationToken = default)
        => _context.Follows.AnyAsync(
            x => x.FollowerId == followerId && x.FollowingId == followingId,
            cancellationToken);

    public async Task<IReadOnlyList<User>> GetFollowersAsync(
        Guid userId, int skip, int take, CancellationToken cancellationToken = default)
        => await _context.Follows.AsNoTracking()
            .Where(x => x.FollowingId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Skip(Math.Max(0, skip))
            .Take(Math.Max(0, take))
            .Select(x => x.Follower)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<User>> GetFollowingAsync(
        Guid userId, int skip, int take, CancellationToken cancellationToken = default)
        => await _context.Follows.AsNoTracking()
            .Where(x => x.FollowerId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Skip(Math.Max(0, skip))
            .Take(Math.Max(0, take))
            .Select(x => x.Following)
            .ToListAsync(cancellationToken);

    public Task<int> CountFollowersAsync(Guid userId, CancellationToken cancellationToken = default)
        => _context.Follows.CountAsync(x => x.FollowingId == userId, cancellationToken);

    public Task<int> CountFollowingAsync(Guid userId, CancellationToken cancellationToken = default)
        => _context.Follows.CountAsync(x => x.FollowerId == userId, cancellationToken);

    public async Task RemoveAsync(Guid followerId, Guid followingId, CancellationToken cancellationToken = default)
    {
        var follow = await _context.Follows.FirstOrDefaultAsync(
            x => x.FollowerId == followerId && x.FollowingId == followingId,
            cancellationToken);

        if (follow is not null)
            _context.Follows.Remove(follow);
    }
}
