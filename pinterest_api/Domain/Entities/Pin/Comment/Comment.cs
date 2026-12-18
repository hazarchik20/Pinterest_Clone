using Domain.Entities.User;

namespace Domain.Entities.Pin.Comment
{
    public class Comment
    {
        public Guid Id { get; set; }

        public string Content { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }

        public Guid UserId { get; set; }
        public User.User User { get; set; } = null!;

        public Guid PinId { get; set; }
        public Pin Pin { get; set; } = null!;

        public Guid? ParentCommentId { get; set; }
        public Comment? ParentComment { get; set; }

        public ICollection<Comment> Replies { get; set; } = new List<Comment>();
    }
}