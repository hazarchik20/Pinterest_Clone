using Domain.Entities.Pin;
using Domain.Entities.User;

namespace Domain.Entities.Notification
{
    public class Notification
    {
        public Guid Id { get; set; }

        // Наприклад: Follow, PinLike, Comment, Message.
        public string Type { get; set; } = null!;
        public string Content { get; set; } = null!;

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; }

        // Користувач, який отримує сповіщення.
        public Guid UserId { get; set; }
        public User.User User { get; set; } = null!;

        // Користувач, який спричинив подію.
        public Guid? ActorId { get; set; }

        // Необов'язкове посилання на пов'язаний Pin.
        public Guid? PinId { get; set; }
        public Pin.Pin? Pin { get; set; }
    }
}