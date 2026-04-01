namespace BookingSystem.Application.Contracts.Bookings;

public sealed record CreateBookingRequest(Guid UserId, Guid ResourceId, DateTime StartUtc, DateTime EndUtc);
