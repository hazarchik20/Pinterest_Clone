using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Abstraction.Persistance.User.UserBlock
{
    using Application.Abstractions.Persistence;
    using Domain.Entities.User.UserBlock;

    public interface IUserBlockRepository : IRepositoryBase<UserBlock>
    {
        Task<bool> IsBlockedAsync(
            Guid blockerId,
            Guid blockedUserId,
            CancellationToken cancellationToken = default);

        Task<bool> IsBlockedEitherWayAsync(
            Guid firstUserId,
            Guid secondUserId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Guid>> GetBlockedUserIdsAsync(
            Guid blockerId,
            CancellationToken cancellationToken = default);

        Task RemoveBlockAsync(
            Guid blockerId,
            Guid blockedUserId,
            CancellationToken cancellationToken = default);
    }
}
