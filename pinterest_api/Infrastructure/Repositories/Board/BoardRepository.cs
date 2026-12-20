using Aplication.Abstraction.Persistance.Board;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Board;

using Domain.Entities.Board;
using Domain.Entities.Board.BoardPin;
using Domain.Entities.Board.BoardSection;
using Infrastructure.Repositories;

public sealed class BoardRepository : RepositoryBase<Board>, IBoardRepository
{
    public BoardRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Domain.Entities.Board.Board>> GetByUserIdAsync(
        Guid userId, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.UpdatedAt ?? x.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<Domain.Entities.Board.Board?> GetByIdWithPinsAsync(
        Guid boardId, CancellationToken cancellationToken = default)
        => DbSet.AsNoTracking()
            .Where(x => x.Id == boardId)
            .Include(x => x.BoardPins)
                .ThenInclude(x => x.Pin)
                    .ThenInclude(x => x.User)
            .Include(x => x.BoardPins)
                .ThenInclude(x => x.Pin)
                    .ThenInclude(x => x.PinTags)
                        .ThenInclude(x => x.Tag)
            .Include(x => x.Sections)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<BoardPin>> GetBoardPinsAsync(
        Guid boardId, int skip, int take, CancellationToken cancellationToken = default)
        => await Context.BoardPins.AsNoTracking()
            .Where(x => x.BoardId == boardId && !x.Pin.IsDeleted)
            .Include(x => x.Pin)
                .ThenInclude(x => x.User)
            .OrderByDescending(x => x.SavedAt)
            .Skip(Math.Max(0, skip))
            .Take(Math.Max(0, take))
            .ToListAsync(cancellationToken);

    public Task<bool> ContainsPinAsync(Guid boardId, Guid pinId, CancellationToken cancellationToken = default)
        => Context.BoardPins.AnyAsync(x => x.BoardId == boardId && x.PinId == pinId, cancellationToken);

    public async Task AddPinAsync(
        Guid boardId, Guid pinId, Guid? boardSectionId = null,
        CancellationToken cancellationToken = default)
    {
        var alreadySaved = await Context.BoardPins.AnyAsync(
            x => x.BoardId == boardId && x.PinId == pinId, cancellationToken);

        if (alreadySaved)
            return;

        if (boardSectionId.HasValue)
        {
            var sectionBelongsToBoard = await Context.BoardSections.AnyAsync(
                x => x.Id == boardSectionId.Value && x.BoardId == boardId,
                cancellationToken);

            if (!sectionBelongsToBoard)
                throw new InvalidOperationException("Board section does not belong to the specified board.");
        }

        Context.BoardPins.Add(new BoardPin
        {
            BoardId = boardId,
            PinId = pinId,
            BoardSectionId = boardSectionId,
            SavedAt = DateTime.UtcNow
        });
    }

    public async Task RemovePinAsync(Guid boardId, Guid pinId, CancellationToken cancellationToken = default)
    {
        var boardPin = await Context.BoardPins.FirstOrDefaultAsync(
            x => x.BoardId == boardId && x.PinId == pinId, cancellationToken);

        if (boardPin is not null)
            Context.BoardPins.Remove(boardPin);
    }

    public async Task<IReadOnlyList<BoardSection>> GetSectionsAsync(Guid boardId, CancellationToken cancellationToken = default)
        => await Context.BoardSections.AsNoTracking()
            .Where(x => x.BoardId == boardId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task AddSectionAsync(BoardSection section, CancellationToken cancellationToken = default)
        => Context.BoardSections.AddAsync(section, cancellationToken).AsTask();

    public async Task DeleteSectionAsync(Guid boardId, Guid sectionId, CancellationToken cancellationToken = default)
    {
        var section = await Context.BoardSections.FirstOrDefaultAsync(
            x => x.Id == sectionId && x.BoardId == boardId, cancellationToken);

        if (section is null)
            return;

        var boardPins = await Context.BoardPins
            .Where(x => x.BoardId == boardId && x.BoardSectionId == sectionId)
            .ToListAsync(cancellationToken);

        foreach (var boardPin in boardPins)
            boardPin.BoardSectionId = null;

        Context.BoardSections.Remove(section);
    }
}
