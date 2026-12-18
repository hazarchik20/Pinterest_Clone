using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Abstraction.Persistance.Chat
{
    using Application.Abstractions.Persistence;
    using Domain.Entities.Chat;
    using Domain.Entities.Chat.ChatMember;

    public interface IChatRepository : IRepositoryBase<Chat>
    {
        Task<IReadOnlyList<Chat>> GetByUserIdAsync(
            Guid userId,
            int skip,
            int take,
            CancellationToken cancellationToken = default);

        Task<Chat?> GetByIdForUserAsync(
            Guid chatId,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task<Chat?> GetDirectChatAsync(
            Guid firstUserId,
            Guid secondUserId,
            CancellationToken cancellationToken = default);

        Task<bool> IsMemberAsync(
            Guid chatId,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task AddMemberAsync(
            ChatMember member,
            CancellationToken cancellationToken = default);

        Task RemoveMemberAsync(
            Guid chatId,
            Guid userId,
            CancellationToken cancellationToken = default);

        Task UpdateLastReadAtAsync(
            Guid chatId,
            Guid userId,
            DateTime readAt,
            CancellationToken cancellationToken = default);
    }
}
