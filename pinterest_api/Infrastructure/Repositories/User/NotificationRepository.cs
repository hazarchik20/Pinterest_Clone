using Aplication.Abstraction.Persistance.User.Notification;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.User;
using Domain.Entities.User.Notification;

public sealed class NotificationRepository : RepositoryBase<Notification>, INotificationRepository
{
    public NotificationRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Notification>> GetByUserIdAsync(
        Guid userId, int skip, int take, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Skip(Math.Max(0, skip))
            .Take(Math.Max(0, take))
            .ToListAsync(cancellationToken);

    public Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default)
        => DbSet.CountAsync(x => x.UserId == userId && !x.IsRead, cancellationToken);

    public async Task MarkAsReadAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default)
    {
        var notification = await DbSet.FirstOrDefaultAsync(
            x => x.Id == notificationId && x.UserId == userId,
            cancellationToken);

        if (notification is not null)
            notification.IsRead = true;
    }

    public async Task MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var notifications = await DbSet
            .Where(x => x.UserId == userId && !x.IsRead)
            .ToListAsync(cancellationToken);

        foreach (var notification in notifications)
            notification.IsRead = true;
    }
}
