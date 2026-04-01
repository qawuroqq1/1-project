using System.Net.Mail;
using BookingSystem.Application.Abstractions.Repositories;
using BookingSystem.Application.Common.Exceptions;
using BookingSystem.Application.Contracts.Users;
using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Services.Users;

public sealed class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UserService(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
        {
            throw new AppValidationException("User full name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new AppValidationException("User email is required.");
        }

        if (!IsValidEmail(request.Email))
        {
            throw new AppValidationException("User email format is invalid.");
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        if (await _userRepository.EmailExistsAsync(normalizedEmail, cancellationToken))
        {
            throw new ConflictException("A user with the same email already exists.");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            Email = normalizedEmail,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UserDto(user.Id, user.FullName, user.Email, user.CreatedAtUtc);
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            _ = new MailAddress(email);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
