using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Abstractions.Repositories;

public interface IBookingRepository
{
    Task AddAsync(Booking booking, CancellationToken cancellationToken);
    Task<Booking?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Booking?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyCollection<Booking>> GetAllWithDetailsAsync(CancellationToken cancellationToken);
    Task<bool> HasOverlappingActiveBookingAsync(Guid resourceId, DateTime startUtc, DateTime endUtc, CancellationToken cancellationToken);
}
