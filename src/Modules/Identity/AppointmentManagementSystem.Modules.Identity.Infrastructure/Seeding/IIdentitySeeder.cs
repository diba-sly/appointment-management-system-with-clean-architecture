namespace AppointmentManagementSystem.Modules.Identity.Infrastructure.Seeding;

public interface IIdentitySeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}
