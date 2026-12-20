using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Abstraction.Persistance.User.Notification
{
    using Application.Abstractions.Persistence;
    using Domain.Entities.User.Notification;

    public interface INotificationRepository : IRepositoryBase<Notification>
    {
        Task<IReadOnlyList<Notification>> GetByUserIdAsync(
            Guid userId,
            int skip,
            int take,
            CancellationToken cancellationToken = default);

        Task<int> GetUnreadCountAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        Task MarkAsReadAsync(
            Guid notificationId,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task MarkAllAsReadAsync(
            Guid userId,
            CancellationToken cancellationToken = default);
    }
}
