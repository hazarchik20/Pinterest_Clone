using Aplication.Abstraction.Persistance.Pin.PinTag;
using Domain.Entities.Pin.PinTag;
using Domain.Entities.Pin.PinTag.Tag;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Pin;

public sealed class PinTagRepository : IPinTagRepository
{
    private readonly AppDbContext _context;

    public PinTagRepository(AppDbContext context) => _context = context;

    public Task AddAsync(PinTag pinTag, CancellationToken cancellationToken = default)
        => _context.PinTags.AddAsync(pinTag, cancellationToken).AsTask();

    public async Task RemoveAsync(Guid pinId, Guid tagId, CancellationToken cancellationToken = default)
    {
        var pinTag = await _context.PinTags.FirstOrDefaultAsync(
            x => x.PinId == pinId && x.TagId == tagId,
            cancellationToken);

        if (pinTag is not null)
            _context.PinTags.Remove(pinTag);
    }

    public async Task RemoveAllByPinIdAsync(Guid pinId, CancellationToken cancellationToken = default)
    {
        var pinTags = await _context.PinTags
            .Where(x => x.PinId == pinId)
            .ToListAsync(cancellationToken);

        _context.PinTags.RemoveRange(pinTags);
    }

    public async Task<IReadOnlyList<Tag>> GetTagsByPinIdAsync(Guid pinId, CancellationToken cancellationToken = default)
        => await _context.PinTags.AsNoTracking()
            .Where(x => x.PinId == pinId)
            .Select(x => x.Tag)
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
}
