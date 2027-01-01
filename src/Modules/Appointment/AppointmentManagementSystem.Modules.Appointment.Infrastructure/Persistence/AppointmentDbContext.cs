using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Modules.Appointment.Infrastructure.Persistence;

public sealed class AppointmentDbContext(DbContextOptions<AppointmentDbContext> options)
    : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("appointment");
    }
}
