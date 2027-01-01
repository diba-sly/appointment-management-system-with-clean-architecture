namespace AppointmentManagementSystem.Modules.Organization.Infrastructure.Seeding;

public interface IOrganizationSeeder
{
    Task SeedAsync(
        IReadOnlyDictionary<string, int> roleIds,
        CancellationToken cancellationToken = default);
}
