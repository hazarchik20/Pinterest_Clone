using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Chat.ChatMember
{
    public class ChatMember
    {
        public Guid Id { get; set; }

        public Guid ConversationId { get; set; }
        public Chat Chat { get; set; } = null!;

        public Guid UserId { get; set; }
        public User.User User { get; set; } = null!;

        public DateTime JoinedAt { get; set; }
        public DateTime? LeftAt { get; set; }

        public DateTime? LastReadAt { get; set; }

        public bool IsAdmin { get; set; }
    }
}
