using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.User
{
    public class UserSecurity
    {
        public Guid UserId { get; set; }

        public bool TwoFactorEnabled { get; set; }

        public bool EmailConfirmed { get; set; }
        public bool PhoneNumberConfirmed { get; set; }

        public string? PhoneNumber { get; set; }

        public DateTime? LastLoginAt { get; set; }
        public DateTime? PasswordChangedAt { get; set; }

        public User User { get; set; } = null!;
    }
}
