using BookingSystem.Application.Services.Bookings;
using BookingSystem.Application.Services.Resources;
using BookingSystem.Application.Services.Users;
using Microsoft.Extensions.DependencyInjection;

namespace BookingSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IResourceService, ResourceService>();
        services.AddScoped<IBookingService, BookingService>();

        return services;
    }
}
