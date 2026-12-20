using Aplication.Abstraction.Persistance.Follow.FollowRequest;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Follow;
using Domain.Entities.Follow.FollowRequest;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;

public sealed class FollowRequestRepository : RepositoryBase<FollowRequest>, IFollowRequestRepository
{
    public FollowRequestRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<FollowRequest>> GetPendingForReceiverAsync(
        Guid receiverId, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Where(x => x.ReceiverId == receiverId && x.Status == "Pending")
            .OrderByDescending(x => x.CreatedAt)
            .Include(x => x.Sender)
            .ToListAsync(cancellationToken);

    public Task<FollowRequest?> GetBetweenUsersAsync(
        Guid senderId, Guid receiverId, CancellationToken cancellationToken = default)
        => DbSet.FirstOrDefaultAsync(
            x => x.SenderId == senderId && x.ReceiverId == receiverId,
            cancellationToken);

    public Task<bool> HasPendingRequestAsync(
        Guid senderId, Guid receiverId, CancellationToken cancellationToken = default)
        => DbSet.AnyAsync(
            x => x.SenderId == senderId && x.ReceiverId == receiverId && x.Status == "Pending",
            cancellationToken);
}
