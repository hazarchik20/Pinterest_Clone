using Domain.Entities.Chat;
using Domain.Entities.User;

namespace Domain.Entities.Message
{
    public class Message
    {
        public Guid Id { get; set; }

        public string Content { get; set; } = null!;

        public DateTime SentAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool IsDeleted { get; set; }

        public Guid ChatId { get; set; }
        public Chat.Chat Chat { get; set; } = null!;

        public Guid SenderId { get; set; }
        public User.User Sender { get; set; } = null!;
    }
}