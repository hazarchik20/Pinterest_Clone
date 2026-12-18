using Domain.Entities.Chat.ChatMember;
using Domain.Entities.Message;

namespace Domain.Entities.Chat
{
    public class Chat
    {
        public Guid Id { get; set; }

        public string? Name { get; set; }
        public string? ImageUrl { get; set; }

        public bool IsGroup { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? LastMessageAt { get; set; }

        public ICollection<ChatMember.ChatMember> Members { get; set; } = new List<ChatMember.ChatMember>();
        public ICollection<Message.Message> Messages { get; set; } = new List<Message.Message>();
    }
}