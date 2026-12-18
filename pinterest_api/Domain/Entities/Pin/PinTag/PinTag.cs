namespace Domain.Entities.Pin.PinTag
{
    public class PinTag
    {
        public Guid PinId { get; set; }
        public Pin Pin { get; set; } = null!;

        public Guid TagId { get; set; }
        public Tag.Tag Tag { get; set; } = null!;
    }
}