using BookingSystem.Application.Contracts.Users;

namespace BookingSystem.Application.Services.Users;

public interface IUserService
{
    Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken);
}
