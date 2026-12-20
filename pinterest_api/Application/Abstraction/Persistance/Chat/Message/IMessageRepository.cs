using System;
using System.Collections.Generic;
using System.Text;

namespace Aplication.Abstraction.Persistance.Chat.Message
{
    using Application.Abstractions.Persistence;
    using Domain.Entities.Chat.Message;

    public interface IMessageRepository : IRepositoryBase<Message>
    {
        Task<IReadOnlyList<Message>> GetByChatIdAsync(
            Guid chatId,
            int skip,
            int take,
            CancellationToken cancellationToken = default);

        Task<Message?> GetLatestByChatIdAsync(
            Guid chatId,
            CancellationToken cancellationToken = default);

        Task SoftDeleteAsync(
            Guid messageId,
            Guid senderId,
            CancellationToken cancellationToken = default);
    }
}
