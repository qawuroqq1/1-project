namespace BookingSystem.Application.Contracts.Resources;

public sealed record CreateWorkspaceRequest(string Name, string Location, bool HasMonitor);
