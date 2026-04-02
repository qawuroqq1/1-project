using System.ComponentModel.DataAnnotations;

namespace BookingSystem.Application.Contracts.Bookings;

public sealed record CreateBookingRequest(
    [param: Required] Guid UserId,
    [param: Required] Guid ResourceId,
    DateTime StartUtc,
    DateTime EndUtc);
