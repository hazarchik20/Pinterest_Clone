using Aplication.Abstraction.Persistance.Chat;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories.Chat;
using Domain.Entities.Chat;
using Domain.Entities.Chat.ChatMember;
public sealed class ChatRepository : RepositoryBase<Chat>, IChatRepository
{
    public ChatRepository(AppDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Chat>> GetByUserIdAsync(
        Guid userId, int skip, int take, CancellationToken cancellationToken = default)
        => await DbSet.AsNoTracking()
            .Where(x => x.Members.Any(m => m.UserId == userId && m.LeftAt == null))
            .OrderByDescending(x => x.LastMessageAt ?? x.CreatedAt)
            .Skip(Math.Max(0, skip))
            .Take(Math.Max(0, take))
            .Include(x => x.Members.Where(m => m.LeftAt == null))
                .ThenInclude(x => x.User)
            .ToListAsync(cancellationToken);

    public Task<Chat?> GetByIdForUserAsync(Guid chatId, Guid userId, CancellationToken cancellationToken = default)
        => DbSet.AsNoTracking()
            .Where(x => x.Id == chatId && x.Members.Any(m => m.UserId == userId && m.LeftAt == null))
            .Include(x => x.Members.Where(m => m.LeftAt == null))
                .ThenInclude(x => x.User)
            .Include(x => x.Messages.Where(m => !m.IsDeleted).OrderByDescending(m => m.SentAt).Take(50))
                .ThenInclude(x => x.Sender)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<Chat?> GetDirectChatAsync(
        Guid firstUserId, Guid secondUserId, CancellationToken cancellationToken = default)
        => DbSet.Where(x => !x.IsGroup &&
                x.Members.Count(m => m.LeftAt == null) == 2 &&
                x.Members.Any(m => m.UserId == firstUserId && m.LeftAt == null) &&
                x.Members.Any(m => m.UserId == secondUserId && m.LeftAt == null))
            .Include(x => x.Members.Where(m => m.LeftAt == null))
                .ThenInclude(x => x.User)
            .FirstOrDefaultAsync(cancellationToken);

    public Task<bool> IsMemberAsync(Guid chatId, Guid userId, CancellationToken cancellationToken = default)
        => Context.ChatMembers.AnyAsync(
            x => x.ChatId == chatId && x.UserId == userId && x.LeftAt == null,
            cancellationToken);

    public Task AddMemberAsync(ChatMember member, CancellationToken cancellationToken = default)
        => Context.ChatMembers.AddAsync(member, cancellationToken).AsTask();

    public async Task RemoveMemberAsync(Guid chatId, Guid userId, CancellationToken cancellationToken = default)
    {
        var member = await Context.ChatMembers.FirstOrDefaultAsync(
            x => x.ChatId == chatId && x.UserId == userId && x.LeftAt == null,
            cancellationToken);

        if (member is not null)
            member.LeftAt = DateTime.UtcNow;
    }

    public async Task UpdateLastReadAtAsync(
        Guid chatId, Guid userId, DateTime readAt, CancellationToken cancellationToken = default)
    {
        var member = await Context.ChatMembers.FirstOrDefaultAsync(
            x => x.ChatId == chatId && x.UserId == userId && x.LeftAt == null,
            cancellationToken);

        if (member is not null && (!member.LastReadAt.HasValue || member.LastReadAt.Value < readAt))
            member.LastReadAt = readAt;
    }
}
