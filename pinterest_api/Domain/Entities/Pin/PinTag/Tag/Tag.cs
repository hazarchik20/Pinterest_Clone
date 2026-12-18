using Domain.Entities.Pin.PinTag;

namespace Domain.Entities.Pin.PinTag.Tag
{
    public class Tag
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public ICollection<PinTag> PinTags { get; set; } = new List<PinTag>();
    }
}