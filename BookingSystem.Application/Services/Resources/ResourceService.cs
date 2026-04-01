using BookingSystem.Application.Abstractions.Repositories;
using BookingSystem.Application.Common.Exceptions;
using BookingSystem.Application.Contracts.Resources;
using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Services.Resources;

public sealed class ResourceService : IResourceService
{
    private readonly IResourceRepository _resourceRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ResourceService(IResourceRepository resourceRepository, IUnitOfWork unitOfWork)
    {
        _resourceRepository = resourceRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResourceDto> CreateMeetingRoomAsync(CreateMeetingRoomRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new AppValidationException("Meeting room name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Location))
        {
            throw new AppValidationException("Meeting room location is required.");
        }

        if (request.Capacity <= 0)
        {
            throw new AppValidationException("Meeting room capacity must be greater than zero.");
        }

        var room = new MeetingRoom
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Location = request.Location.Trim(),
            Capacity = request.Capacity,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _resourceRepository.AddAsync(room, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ResourceDto(room.Id, room.Name, room.Location, room.ResourceType, room.Capacity, null, room.CreatedAtUtc);
    }

    public async Task<ResourceDto> CreateWorkspaceAsync(CreateWorkspaceRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new AppValidationException("Workspace name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Location))
        {
            throw new AppValidationException("Workspace location is required.");
        }

        var workspace = new Workspace
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Location = request.Location.Trim(),
            HasMonitor = request.HasMonitor,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _resourceRepository.AddAsync(workspace, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ResourceDto(
            workspace.Id,
            workspace.Name, 
            workspace.Location,
            workspace.ResourceType,
            null,
            workspace.HasMonitor,
            workspace.CreatedAtUtc);
    }
}
