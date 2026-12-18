using Domain.Entities.User;

namespace Domain.Entities.UserBlock
{
    public class UserBlock
    {
        public Guid Id { get; set; }

        public Guid BlockerId { get; set; }
        public User.User Blocker { get; set; } = null!;

        public Guid BlockedUserId { get; set; }
        public User.User BlockedUser { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
    }
}