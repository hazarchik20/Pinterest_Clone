using Domain.Entities.User;

namespace Domain.Entities.Follow
{
    public class Follow
    {
        public Guid FollowerId { get; set; }
        public User.User Follower { get; set; } = null!;

        public Guid FollowingId { get; set; }
        public User.User Following { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
    }
}