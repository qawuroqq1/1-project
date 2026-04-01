using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Entities;

public sealed class MeetingRoom : Resource
{
    public MeetingRoom()
    {
        ResourceType = ResourceType.MeetingRoom;
    }

    public int Capacity { get; set; }
}
