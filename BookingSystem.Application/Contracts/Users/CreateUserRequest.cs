using System.ComponentModel.DataAnnotations;

namespace BookingSystem.Application.Contracts.Users;

public sealed record CreateUserRequest(
    [param: Required, MaxLength(200)] string FullName,
    [param: Required, EmailAddress, MaxLength(200)] string Email);
