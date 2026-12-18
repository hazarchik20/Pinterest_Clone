using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Abstraction.Persistance.Pin.Comment
{
    using Application.Abstractions.Persistence;
    using Domain.Entities.Pin.Comment;

    public interface ICommentRepository : IRepositoryBase<Comment>
    {
        Task<IReadOnlyList<Comment>> GetTopLevelByPinIdAsync(
            Guid pinId,
            int skip,
            int take,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Comment>> GetRepliesAsync(
            Guid parentCommentId,
            int skip,
            int take,
            CancellationToken cancellationToken = default);

        Task<int> CountByPinIdAsync(
            Guid pinId,
            CancellationToken cancellationToken = default);

        Task SoftDeleteAsync(
            Guid commentId,
            Guid userId,
            CancellationToken cancellationToken = default);
    }
}
