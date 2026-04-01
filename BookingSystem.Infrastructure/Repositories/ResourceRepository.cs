using BookingSystem.Application.Abstractions.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace BookingSystem.Infrastructure.Repositories;

public sealed class ResourceRepository : IResourceRepository
{
    private readonly BookingDbContext _dbContext;

    public ResourceRepository(BookingDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task AddAsync(Resource resource, CancellationToken cancellationToken)
    {
        return _dbContext.Resources.AddAsync(resource, cancellationToken).AsTask();
    }

    public Task<Resource?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return _dbContext.Resources.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
}
