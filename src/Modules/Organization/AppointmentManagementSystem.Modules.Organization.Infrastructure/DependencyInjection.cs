using AppointmentManagementSystem.Modules.Organization.Infrastructure.Persistence;
using AppointmentManagementSystem.Modules.Organization.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AppointmentManagementSystem.Modules.Organization.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrganizationInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("AppointmentManagementSystem")
            ?? throw new InvalidOperationException(
                "Connection string 'AppointmentManagementSystem' was not found.");

        services.AddDbContext<OrganizationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IOrganizationSeeder, OrganizationSeeder>();

        return services;
    }
}
