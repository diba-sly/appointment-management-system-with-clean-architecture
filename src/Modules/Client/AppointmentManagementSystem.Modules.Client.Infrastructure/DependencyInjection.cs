using AppointmentManagementSystem.Modules.Client.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AppointmentManagementSystem.Modules.Client.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddClientInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AppointmentManagementSystem")
            ?? throw new InvalidOperationException(
                "Connection string 'AppointmentManagementSystem' was not found.");

        services.AddDbContext<ClientDbContext>(options =>
            options.UseSqlServer(connectionString));

        return services;
    }
}
