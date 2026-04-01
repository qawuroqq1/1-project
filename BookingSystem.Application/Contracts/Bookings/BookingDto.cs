using BookingSystem.Domain.Enums;

namespace BookingSystem.Application.Contracts.Bookings;

public sealed record BookingDto(
    Guid Id,
    Guid UserId,
    string UserFullName,
    string UserEmail,
    Guid ResourceId,
    string ResourceName,
    string ResourceLocation,
    ResourceType ResourceType,
    DateTime StartUtc,
    DateTime EndUtc,
    BookingStatus Status,
    DateTime CreatedAtUtc,
    DateTime? CancelledAtUtc);
