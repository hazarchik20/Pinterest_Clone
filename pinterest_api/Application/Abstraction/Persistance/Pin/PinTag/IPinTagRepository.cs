using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Abstraction.Persistance.Pin.PinTag
{
    using Domain.Entities.Pin.PinTag;

    public interface IPinTagRepository
    {
        Task AddAsync(
            PinTag pinTag,
            CancellationToken cancellationToken = default);

        Task RemoveAsync(
            Guid pinId,
            Guid tagId,
            CancellationToken cancellationToken = default);

        Task RemoveAllByPinIdAsync(
            Guid pinId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Domain.Entities.Pin.PinTag.Tag.Tag>> GetTagsByPinIdAsync(
            Guid pinId,
            CancellationToken cancellationToken = default);
    }
}
