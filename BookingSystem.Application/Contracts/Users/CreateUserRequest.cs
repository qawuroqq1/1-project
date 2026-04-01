namespace BookingSystem.Application.Contracts.Users;

public sealed record CreateUserRequest(string FullName, string Email);
