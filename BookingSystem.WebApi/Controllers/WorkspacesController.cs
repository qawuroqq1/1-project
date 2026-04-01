using BookingSystem.Application.Contracts.Resources;
using BookingSystem.Application.Services.Resources;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.WebApi.Controllers;

[ApiController]
[Route("api/workspaces")]
public sealed class WorkspacesController : ControllerBase
{
    private readonly IResourceService _resourceService;

    public WorkspacesController(IResourceService resourceService)
    {
        _resourceService = resourceService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResourceDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateWorkspaceRequest request, CancellationToken cancellationToken)
    {
        var workspace = await _resourceService.CreateWorkspaceAsync(request, cancellationToken);
        return Created($"/api/workspaces/{workspace.Id}", workspace);
    }
}
