using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Abstractions.Repositories;

public interface IResourceRepository
{
    Task AddAsync(Resource resource, CancellationToken cancellationToken);
    Task<Resource?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
}
