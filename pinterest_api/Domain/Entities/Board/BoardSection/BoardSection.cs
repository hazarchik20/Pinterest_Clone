using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Board.BoardSection
{
    public class BoardSection
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        public Guid BoardId { get; set; }
        public Board Board { get; set; } = null!;

        public ICollection<BoardPin.BoardPin> BoardPins { get; set; }
            = new List<BoardPin.BoardPin>();
    }
}
