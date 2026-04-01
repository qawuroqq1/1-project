using BookingSystem.Domain.Enums;

namespace BookingSystem.Application.Contracts.Resources;

public sealed record ResourceDto(
    Guid Id,
    string Name,
    string Location,
    ResourceType ResourceType,
    int? Capacity,
    bool? HasMonitor,
    DateTime CreatedAtUtc);
