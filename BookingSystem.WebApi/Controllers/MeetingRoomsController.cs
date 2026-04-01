using BookingSystem.Application.Contracts.Resources;
using BookingSystem.Application.Services.Resources;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.WebApi.Controllers;

[ApiController]
[Route("api/meeting-rooms")]
public sealed class MeetingRoomsController : ControllerBase
{
    private readonly IResourceService _resourceService;

    public MeetingRoomsController(IResourceService resourceService)
    {
        _resourceService = resourceService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResourceDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateMeetingRoomRequest request, CancellationToken cancellationToken)
    {
        var room = await _resourceService.CreateMeetingRoomAsync(request, cancellationToken);
        return Created($"/api/meeting-rooms/{room.Id}", room);
    }
}
