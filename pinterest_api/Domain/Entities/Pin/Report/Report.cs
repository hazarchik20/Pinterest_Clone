using Domain.Entities.Pin;
using Domain.Entities.User;

namespace Domain.Entities.Pin.Report
{
    public class Report
    {
        public Guid Id { get; set; }

        public string Reason { get; set; } = null!;
        public string? Description { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }

        public Guid ReporterId { get; set; }
        public User.User Reporter { get; set; } = null!;

        public Guid? ReportedUserId { get; set; }
        public User.User? ReportedUser { get; set; }

        public Guid? PinId { get; set; }
        public Pin? Pin { get; set; }
    }
}