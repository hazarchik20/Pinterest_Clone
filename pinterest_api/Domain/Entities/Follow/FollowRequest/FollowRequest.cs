using Domain.Entities.User;

namespace Domain.Entities.Follow.FollowRequest
{
    public class FollowRequest
    {
        public Guid Id { get; set; }

        public Guid SenderId { get; set; }
        public User.User Sender { get; set; } = null!;

        public Guid ReceiverId { get; set; }
        public User.User Receiver { get; set; } = null!;

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; }
        public DateTime? RespondedAt { get; set; }
    }
}