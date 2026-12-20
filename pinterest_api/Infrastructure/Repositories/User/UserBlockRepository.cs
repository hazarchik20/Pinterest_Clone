using Aplication.Abstraction.Persistance.User.UserBlock;
using Domain.Entities.User.UserBlock;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.User;

public sealed class UserBlockRepository : RepositoryBase<UserBlock>, IUserBlockRepository
{
    public UserBlockRepository(AppDbContext context) : base(context) { }

    public Task<bool> IsBlockedAsync(Guid blockerId, Guid blockedUserId, CancellationToken cancellationToken = default)
        => DbSet.AnyAsync(x => x.BlockerId == blockerId && x.BlockedUserId == blockedUserId, cancellationToken);

    public Task<bool> IsBlockedEitherWayAsync(Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken = default)
        => DbSet.AnyAsync(x =>
            (x.BlockerId == firstUserId && x.BlockedUserId == secondUserId) ||
            (x.BlockerId == secondUserId && x.BlockedUserId == firstUserId),
            cancellationToken);

    public async Task<IReadOnlyList<Guid>> GetBlockedUserIdsAsync(Guid blockerId, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Where(x => x.BlockerId == blockerId)
            .Select(x => x.BlockedUserId)
            .ToListAsync(cancellationToken);

    public async Task RemoveBlockAsync(Guid blockerId, Guid blockedUserId, CancellationToken cancellationToken = default)
    {
        var block = await DbSet.FirstOrDefaultAsync(
            x => x.BlockerId == blockerId && x.BlockedUserId == blockedUserId,
            cancellationToken);

        if (block is not null)
            DbSet.Remove(block);
    }
}
