using BookingSystem.Application.Contracts.Resources;

namespace BookingSystem.Application.Services.Resources;

public interface IResourceService
{
    Task<ResourceDto> CreateMeetingRoomAsync(CreateMeetingRoomRequest request, CancellationToken cancellationToken);
    Task<ResourceDto> CreateWorkspaceAsync(CreateWorkspaceRequest request, CancellationToken cancellationToken);
}
