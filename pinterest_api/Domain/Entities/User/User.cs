using Domain.Entities.Board;
using Domain.Entities.Chat.ChatMember;
using Domain.Entities.Message;
using Domain.Entities.Pin;
using Domain.Entities.Pin.Comment;
using Domain.Entities.Pin.PinLike;
using Domain.Entities.UserBlock;
using Domain.Entities.Follow;
using Domain.Entities.FollowRequest;
using Domain.Entities.Notification;
using Domain.Entities.Report;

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

        // Follower = користувач, який підписався на цього User.
        public ICollection<Follow.Follow> Followers { get; set; } = new List<Follow.Follow>();

        // Following = користувачі, на яких підписаний цей User.
        public ICollection<Follow.Follow> Following { get; set; } = new List<Follow.Follow>();

        public ICollection<PinLike> Likes { get; set; } = new List<PinLike>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public ICollection<ChatMember> ChatMemberships { get; set; } = new List<ChatMember>();
        public ICollection<Message.Message> Messages { get; set; } = new List<Message.Message>();

        public ICollection<Notification.Notification> Notifications { get; set; } = new List<Notification.Notification>();

        public ICollection<UserBlock.UserBlock> BlockedUsers { get; set; } = new List<UserBlock.UserBlock>();
        public ICollection<UserBlock.UserBlock> BlockedByUsers { get; set; } = new List<UserBlock.UserBlock>();

        public ICollection<FollowRequest.FollowRequest> SentFollowRequests { get; set; } = new List<FollowRequest.FollowRequest>();
        public ICollection<FollowRequest.FollowRequest> ReceivedFollowRequests { get; set; } = new List<FollowRequest.FollowRequest>();

        public ICollection<Report.Report> SubmittedReports { get; set; } = new List<Report.Report>();
        public ICollection<Report.Report> ReportsAgainstUser { get; set; } = new List<Report.Report>();
    }
}