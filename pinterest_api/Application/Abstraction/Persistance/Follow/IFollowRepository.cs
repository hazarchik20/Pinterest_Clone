using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Abstraction.Persistance.Follow
{
    using Domain.Entities.User;
    using Domain.Entities.Follow;

    public interface IFollowRepository
    {
        Task AddAsync(
            Follow follow,
            CancellationToken cancellationToken = default);

        Task<bool> IsFollowingAsync(
            Guid followerId,
            Guid followingId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<User>> GetFollowersAsync(
            Guid userId,
            int skip,
            int take,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<User>> GetFollowingAsync(
            Guid userId,
            int skip,
            int take,
            CancellationToken cancellationToken = default);

        Task<int> CountFollowersAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<int> CountFollowingAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        Task RemoveAsync(
            Guid followerId,
            Guid followingId,
            CancellationToken cancellationToken = default);
    }
}
