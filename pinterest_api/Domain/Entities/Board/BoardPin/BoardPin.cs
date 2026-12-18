

namespace Domain.Entities.Board.BoardPin
{
    public class BoardPin
    {
        public Guid BoardId { get; set; }
        public Board Board { get; set; } = null!;

        public Guid PinId { get; set; }
        public Pin.Pin Pin { get; set; } = null!;

        public DateTime SavedAt { get; set; }

        public Guid? BoardSectionId { get; set; }
        public BoardSection.BoardSection? BoardSection { get; set; }
    }
}