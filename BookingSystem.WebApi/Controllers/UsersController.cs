using BookingSystem.Application.Contracts.Users;
using BookingSystem.Application.Services.Users;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.WebApi.Controllers;

/// <summary>
/// Controller for managing users.
/// </summary>
[ApiController]
[Route("api/users")]
public sealed class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    /// <summary>
    /// Creates a new user.
    /// </summary>
    /// <param name="request">User creation data.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>Created user.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await _userService.CreateAsync(request, cancellationToken);
        return Created($"/api/users/{user.Id}", user);
    }
}
