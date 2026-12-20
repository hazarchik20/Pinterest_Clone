using Aplication.Abstraction.Persistance.Chat.Message;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Chat;
using Domain.Entities.Chat.Message;
public sealed class MessageRepository : RepositoryBase<Message>, IMessageRepository
{
    public MessageRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Message>> GetByChatIdAsync(
        Guid chatId, int skip, int take, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Where(x => x.ChatId == chatId && !x.IsDeleted)
            .OrderBy(x => x.SentAt)
            .Skip(Math.Max(0, skip))
            .Take(Math.Max(0, take))
            .Include(x => x.Sender)
            .ToListAsync(cancellationToken);

    public Task<Message?> GetLatestByChatIdAsync(Guid chatId, CancellationToken cancellationToken = default)
        => DbSet.AsNoTracking()
            .Where(x => x.ChatId == chatId && !x.IsDeleted)
            .OrderByDescending(x => x.SentAt)
            .Include(x => x.Sender)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task SoftDeleteAsync(Guid messageId, Guid senderId, CancellationToken cancellationToken = default)
    {
        var message = await DbSet.FirstOrDefaultAsync(
            x => x.Id == messageId && x.SenderId == senderId,
            cancellationToken);

        if (message is not null)
            message.IsDeleted = true;
    }
}
