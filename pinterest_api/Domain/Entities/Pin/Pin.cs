using Domain.Entities.Board.BoardPin;
using Domain.Entities.Pin.Comment;
using Domain.Entities.Pin.PinLike;
using Domain.Entities.Pin.PinTag;
using Domain.Entities.User;

namespace Domain.Entities.Pin
{
    public class Pin
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = null!;
        public string? Description { get; set; }

        public string ImageUrl { get; set; } = null!;
        public string? DestinationUrl { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public Guid UserId { get; set; }
        public User.User User { get; set; } = null!;

        public ICollection<Comment.Comment> Comments { get; set; } = new List<Comment.Comment>();
        public ICollection<PinLike.PinLike> Likes { get; set; } = new List<PinLike.PinLike>();
        public ICollection<BoardPin> BoardPins { get; set; } = new List<BoardPin>();
        public ICollection<PinTag.PinTag> PinTags { get; set; } = new List<PinTag.PinTag>();
    }
}