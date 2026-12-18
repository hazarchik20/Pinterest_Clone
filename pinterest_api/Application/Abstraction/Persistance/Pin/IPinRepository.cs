using Application.Abstractions.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Abstraction.Persistance.Pin
{
    using Domain.Entities.Pin;

    public interface IPinRepository: IRepositoryBase<Pin>
    {
        Task<Pin?> GetByIdWithDetailsAsync(
            Guid pinId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Pin>> GetByUserIdAsync(
            Guid userId,
            int skip,
            int take,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Pin>> SearchAsync(
            string? searchText,
            string? tagName,
            Guid? userId,
            int skip,
            int take,
            CancellationToken cancellationToken = default);

        Task<int> CountByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        Task SoftDeleteAsync(
            Guid pinId,
            Guid userId,
            CancellationToken cancellationToken = default);
    }
}
