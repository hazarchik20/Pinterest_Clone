using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Abstraction.Persistance.Follow.FollowRequest
{
    using Application.Abstractions.Persistence;
    using Domain.Entities.Follow.FollowRequest;

    public interface IFollowRequestRepository : IRepositoryBase<FollowRequest>
    {
        Task<IReadOnlyList<FollowRequest>> GetPendingForReceiverAsync(
            Guid receiverId,
            CancellationToken cancellationToken = default);

        Task<FollowRequest?> GetBetweenUsersAsync(
            Guid senderId,
            Guid receiverId,
            CancellationToken cancellationToken = default);

        Task<bool> HasPendingRequestAsync(
            Guid senderId,
            Guid receiverId,
            CancellationToken cancellationToken = default);
    }
}
