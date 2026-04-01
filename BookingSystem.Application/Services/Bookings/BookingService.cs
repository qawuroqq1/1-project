using BookingSystem.Application.Abstractions.Repositories;
using BookingSystem.Application.Common.Exceptions;
using BookingSystem.Application.Contracts.Bookings;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;

namespace BookingSystem.Application.Services.Bookings;

public sealed class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IUserRepository _userRepository;
    private readonly IResourceRepository _resourceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public BookingService(
        IBookingRepository bookingRepository,
        IUserRepository userRepository,
        IResourceRepository resourceRepository,
        IUnitOfWork unitOfWork)
    {
        _bookingRepository = bookingRepository;
        _userRepository = userRepository;
        _resourceRepository = resourceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BookingDto> CreateAsync(CreateBookingRequest request, CancellationToken cancellationToken)
    {
        if (request.UserId == Guid.Empty)
        {
            throw new AppValidationException("UserId is required.");
        }

        if (request.ResourceId == Guid.Empty)
        {
            throw new AppValidationException("ResourceId is required.");
        }

        if (request.StartUtc == default || request.EndUtc == default)
        {
            throw new AppValidationException("Booking start and end date must be provided.");
        }

        var normalizedStartUtc = NormalizeUtc(request.StartUtc);
        var normalizedEndUtc = NormalizeUtc(request.EndUtc);

        if (normalizedEndUtc <= normalizedStartUtc)
        {
            throw new AppValidationException("Booking end date must be later than start date.");
        }

        var user = await _userRepository.GetByIdAsync(request.UserId, cancellationToken)
            ?? throw new NotFoundException("User was not found.");

        var resource = await _resourceRepository.GetByIdAsync(request.ResourceId, cancellationToken)
            ?? throw new NotFoundException("Resource was not found.");

        var hasOverlap = await _bookingRepository.HasOverlappingActiveBookingAsync(
            request.ResourceId,
            normalizedStartUtc,
            normalizedEndUtc,
            cancellationToken);

        if (hasOverlap)
        {
            throw new ConflictException("The resource is already booked for the selected time range.");
        }

        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            ResourceId = resource.Id,
            StartUtc = normalizedStartUtc,
            EndUtc = normalizedEndUtc,
            Status = BookingStatus.Active,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _bookingRepository.AddAsync(booking, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        booking.User = user;
        booking.Resource = resource;

        return Map(booking);
    }

    public async Task CancelAsync(Guid bookingId, CancellationToken cancellationToken)
    {
        var booking = await _bookingRepository.GetByIdAsync(bookingId, cancellationToken)
            ?? throw new NotFoundException("Booking was not found.");

        if (booking.Status == BookingStatus.Cancelled)
        {
            throw new ConflictException("Booking has already been cancelled.");
        }

        booking.Status = BookingStatus.Cancelled;
        booking.CancelledAtUtc = DateTime.UtcNow;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<BookingDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        var bookings = await _bookingRepository.GetAllWithDetailsAsync(cancellationToken);
        return bookings.Select(Map).ToArray();
    }

    public async Task<BookingDto> GetByIdAsync(Guid bookingId, CancellationToken cancellationToken)
    {
        var booking = await _bookingRepository.GetByIdWithDetailsAsync(bookingId, cancellationToken)
            ?? throw new NotFoundException("Booking was not found.");

        return Map(booking);
    }

    private static DateTime NormalizeUtc(DateTime dateTime)
    {
        return dateTime.Kind switch
        {
            DateTimeKind.Utc => dateTime,
            DateTimeKind.Local => dateTime.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc)
        };
    }

    private static BookingDto Map(Booking booking) =>
        new(
            booking.Id,
            booking.UserId,
            booking.User.FullName,
            booking.User.Email,
            booking.ResourceId,
            booking.Resource.Name,
            booking.Resource.Location,
            booking.Resource.ResourceType,
            booking.StartUtc,
            booking.EndUtc,
            booking.Status,
            booking.CreatedAtUtc,
            booking.CancelledAtUtc);
}
