using AppointmentManagementSystem.Modules.Appointment.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AppointmentManagementSystem.Modules.Appointment.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddAppointmentInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AppointmentManagementSystem")
            ?? throw new InvalidOperationException(
                "Connection string 'AppointmentManagementSystem' was not found.");

        services.AddDbContext<AppointmentDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}
