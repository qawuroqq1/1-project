using System.ComponentModel.DataAnnotations;

namespace BookingSystem.Application.Contracts.Resources;

public sealed record CreateMeetingRoomRequest(
    [param: Required, MaxLength(200)] string Name,
    [param: Required, MaxLength(200)] string Location,
    [param: Range(1, 1000)] int Capacity);
