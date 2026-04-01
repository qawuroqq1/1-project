using BookingSystem.Application.Contracts.Bookings;

namespace BookingSystem.Application.Services.Bookings;

public interface IBookingService
{
    Task<BookingDto> CreateAsync(CreateBookingRequest request, CancellationToken cancellationToken);
    Task CancelAsync(Guid bookingId, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<BookingDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<BookingDto> GetByIdAsync(Guid bookingId, CancellationToken cancellationToken);
}
