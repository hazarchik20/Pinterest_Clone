using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Abstraction.Persistance.Pin.PinTag.Tag
{
    using Application.Abstractions.Persistence;
    using Domain.Entities.Pin.PinTag.Tag;

    public interface ITagRepository : IRepositoryBase<Tag>
    {
        Task<Tag?> GetByNameAsync(
            string name,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Tag>> SearchByNameAsync(
            string searchText,
            int take,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Tag>> GetPopularAsync(
            int take,
            CancellationToken cancellationToken = default);
    }
}
