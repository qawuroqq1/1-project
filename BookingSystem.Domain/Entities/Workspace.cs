using BookingSystem.Domain.Enums;

namespace BookingSystem.Domain.Entities;

public sealed class Workspace : Resource
{
    public Workspace()
    {
        ResourceType = ResourceType.Workspace;
    }

    public bool HasMonitor { get; set; }
}
