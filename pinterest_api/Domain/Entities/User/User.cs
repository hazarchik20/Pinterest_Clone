using Domain.Entities.Pin;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.User
{
    public class User
    {
        public Guid Id { get; set; }

        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;

        public string? PasswordHash { get; set; }
        public string? GoogleSubject { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? AvatarUrl { get; set; }
        public string? Bio { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public bool IsPrivate { get; set; }
        public bool IsBlocked { get; set; }

        public DateTime CreatedAt { get; set; }

        public UserSecurity? Security { get; set; }

        public ICollection<Pin.Pin> MyPins { get; set; } = new List<Pin.Pin>();
        public ICollection<Board.Board> Boards { get; set; } = new List<Board.Board>();

        //public ICollection<Follow> Followers { get; set; } = new List<Follow>();
        //public ICollection<Follow> Following { get; set; } = new List<Follow>();

        //public ICollection<Board.PinLike.PinLike> Likes { get; set; } = new List<PinLike.PinLike>();
        public ICollection<Pin.Comment.Comment> Comments { get; set; } = new List<Pin.Comment.Comment>();

        public ICollection<Message.Message> Messages { get; set; } = new List<Message.Message>();
        //public ICollection<Notification.Notification> Notifications { get; set; } = new List<Notification.Notification>();
    }
}
