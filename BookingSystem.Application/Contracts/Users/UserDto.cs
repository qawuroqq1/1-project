namespace BookingSystem.Application.Contracts.Users;

public sealed record UserDto(Guid Id, string FullName, string Email, DateTime CreatedAtUtc);
