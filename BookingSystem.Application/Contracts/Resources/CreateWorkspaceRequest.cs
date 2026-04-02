using System.ComponentModel.DataAnnotations;

namespace BookingSystem.Application.Contracts.Resources;

public sealed record CreateWorkspaceRequest(
    [param: Required, MaxLength(200)] string Name,
    [param: Required, MaxLength(200)] string Location,
    bool HasMonitor);
