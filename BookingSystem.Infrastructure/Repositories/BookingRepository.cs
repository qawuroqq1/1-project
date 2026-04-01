using BookingSystem.Application.Abstractions.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Enums;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public sealed class BookingRepository : IBookingRepository
{
    private readonly BookingDbContext _dbContext;

    public BookingRepository(BookingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(Booking booking, CancellationToken cancellationToken)
    {
        return _dbContext.Bookings.AddAsync(booking, cancellationToken).AsTask();
    }

    public Task<Booking?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.Bookings.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<Booking?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.Bookings
            .Include(x => x.User)
            .Include(x => x.Resource)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Booking>> GetAllWithDetailsAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Bookings
            .Include(x => x.User)
            .Include(x => x.Resource)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToArrayAsync(cancellationToken);
    }

    public Task<bool> HasOverlappingActiveBookingAsync(Guid resourceId, DateTime startUtc, DateTime endUtc, CancellationToken cancellationToken)
    {
        return _dbContext.Bookings.AnyAsync(
            x => x.ResourceId == resourceId
                 && x.Status == BookingStatus.Active
                 && startUtc < x.EndUtc
                 && endUtc > x.StartUtc,
            cancellationToken);
    }
}
