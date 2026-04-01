using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Entities;

public abstract class Resource
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public ResourceType ResourceType { get; protected set; }
    public DateTime CreatedAtUtc { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
