using Domain.Entities.Board.BoardPin;
using Domain.Entities.Board.BoardSection;
using Domain.Entities.User;

namespace Domain.Entities.Board
{
    public class Board
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? CoverImageUrl { get; set; }

        public bool IsPrivate { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public Guid UserId { get; set; }
        public User.User User { get; set; } = null!;

        public ICollection<BoardPin.BoardPin> BoardPins { get; set; } = new List<BoardPin.BoardPin>();
        public ICollection<BoardSection.BoardSection> Sections { get; set; } = new List<BoardSection.BoardSection>();
    }
}