namespace BookingSystem.Application.Contracts.Resources;

public sealed record CreateMeetingRoomRequest(string Name, string Location, int Capacity);
