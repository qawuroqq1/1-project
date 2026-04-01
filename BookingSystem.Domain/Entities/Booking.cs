using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Entities;

public sealed class Booking
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ResourceId { get; set; }
    public DateTime StartUtc { get; set; }
    public DateTime EndUtc { get; set; }
    public BookingStatus Status { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? CancelledAtUtc { get; set; }
    public User User { get; set; } = null!;
    public Resource Resource { get; set; } = null!;
}
