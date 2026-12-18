using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Abstraction.Persistance.Board
{
    using Application.Abstractions.Persistence;
    using Domain.Entities.Board;
    using Domain.Entities.Board.BoardPin;
    using Domain.Entities.Board.BoardSection;

    public interface IBoardRepository : IRepositoryBase<Board>
    {
        Task<IReadOnlyList<Board>> GetByUserIdAsync(
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<Board?> GetByIdWithPinsAsync(
            Guid boardId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<BoardPin>> GetBoardPinsAsync(
            Guid boardId,
            int skip,
            int take,
            CancellationToken cancellationToken = default);

        Task<bool> ContainsPinAsync(
            Guid boardId,
            Guid pinId,
            CancellationToken cancellationToken = default);

        Task AddPinAsync(
            Guid boardId,
            Guid pinId,
            Guid? boardSectionId = null,
            CancellationToken cancellationToken = default);

        Task RemovePinAsync(
            Guid boardId,
            Guid pinId,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<BoardSection>> GetSectionsAsync(
            Guid boardId,
            CancellationToken cancellationToken = default);

        Task AddSectionAsync(
            BoardSection section,
            CancellationToken cancellationToken = default);

        Task DeleteSectionAsync(
            Guid boardId,
            Guid sectionId,
            CancellationToken cancellationToken = default);
    }
}
