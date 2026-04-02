using BookingSystem.Application.Contracts.Bookings;
using BookingSystem.Application.Services.Bookings;
using Microsoft.AspNetCore.Mvc;

namespace BookingSystem.WebApi.Controllers;

/// <summary>
/// Controller for managing bookings.
/// </summary>
[ApiController]
[Route("api/bookings")]
public sealed class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;

    public BookingsController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    /// <summary>
    /// Creates a new booking for a selected resource.
    /// </summary>
    /// <param name="request">Booking creation data.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>Created booking.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request, CancellationToken cancellationToken)
    {
        var booking = await _bookingService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { bookingId = booking.Id }, booking);
    }

    /// <summary>
    /// Cancels an existing booking.
    /// </summary>
    /// <param name="bookingId">Booking identifier.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{bookingId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cancel(Guid bookingId, CancellationToken cancellationToken)
    {
        await _bookingService.CancelAsync(bookingId, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Returns all bookings.
    /// </summary>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>Collection of bookings.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<BookingDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<BookingDto>>> GetAll(CancellationToken cancellationToken)
    {
        var bookings = await _bookingService.GetAllAsync(cancellationToken);
        return Ok(bookings);
    }

    /// <summary>
    /// Returns a booking by identifier.
    /// </summary>
    /// <param name="bookingId">Booking identifier.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>Booking data.</returns>
    [HttpGet("{bookingId:guid}")]
    [ProducesResponseType(typeof(BookingDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<BookingDto>> GetById(Guid bookingId, CancellationToken cancellationToken)
    {
        var booking = await _bookingService.GetByIdAsync(bookingId, cancellationToken);
        return Ok(booking);
    }
}
