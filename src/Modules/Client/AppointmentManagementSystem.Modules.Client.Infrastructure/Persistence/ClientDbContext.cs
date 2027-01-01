using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Modules.Client.Infrastructure.Persistence;

public sealed class ClientDbContext(DbContextOptions<ClientDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("client");
    }
}
