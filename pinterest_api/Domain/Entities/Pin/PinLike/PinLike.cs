using Domain.Entities.User;

namespace Domain.Entities.Pin.PinLike
{
    public class PinLike
    {
        public Guid UserId { get; set; }
        public User.User User { get; set; } = null!;

        public Guid PinId { get; set; }
        public Pin Pin { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
    }
}