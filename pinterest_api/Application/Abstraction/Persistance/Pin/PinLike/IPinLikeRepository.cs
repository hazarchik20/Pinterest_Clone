using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Abstraction.Persistance.Pin.PinLike
{
    using Domain.Entities.Pin;
    using Domain.Entities.Pin.PinLike;

    public interface IPinLikeRepository
    {
        Task AddAsync(
            PinLike like,
            CancellationToken cancellationToken = default);

        Task RemoveAsync(
            Guid userId,
            Guid pinId,
            CancellationToken cancellationToken = default);

        Task<bool> IsLikedAsync(
            Guid userId,
            Guid pinId,
            CancellationToken cancellationToken = default);

        Task<int> CountByPinIdAsync(
            Guid pinId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Pin>> GetLikedPinsByUserIdAsync(
            Guid userId,
            int skip,
            int take,
            CancellationToken cancellationToken = default);
    }
}
