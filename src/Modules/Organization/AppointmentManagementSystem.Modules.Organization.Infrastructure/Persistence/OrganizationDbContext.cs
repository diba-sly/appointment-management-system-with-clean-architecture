using AppointmentManagementSystem.Modules.Organization.Domain;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Modules.Organization.Infrastructure.Persistence;

public sealed class OrganizationDbContext(DbContextOptions<OrganizationDbContext> options)
    : DbContext(options)
{
    public DbSet<Department> Departments => Set<Department>();

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<EmployeeDepartment> EmployeeDepartments => Set<EmployeeDepartment>();

    public DbSet<EmployeeDepartmentRole> EmployeeDepartmentRoles =>
        Set<EmployeeDepartmentRole>();

    public DbSet<Service> Services => Set<Service>();

    public DbSet<EmployeeDepartmentService> EmployeeDepartmentServices =>
        Set<EmployeeDepartmentService>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("organization");

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Departments");
            entity.HasKey(department => department.UniqueId);
            entity.Property(department => department.Title)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(department => department.Description)
                .HasMaxLength(1000);
            entity.HasIndex(department => department.Title).IsUnique();
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.ToTable("Employees");
            entity.HasKey(employee => employee.UniqueId);
            entity.Property(employee => employee.FullName)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(employee => employee.Email)
                .IsRequired()
                .HasMaxLength(320);
            entity.Property(employee => employee.Phone)
                .HasMaxLength(30);
            entity.HasIndex(employee => employee.UserId).IsUnique();
            entity.HasIndex(employee => employee.Email).IsUnique();
        });

        modelBuilder.Entity<EmployeeDepartment>(entity =>
        {
            entity.ToTable("EmployeeDepartments");
            entity.HasKey(assignment => new
            {
                assignment.EmployeeId,
                assignment.DepartmentId
            });
            entity.HasOne<Employee>()
                .WithMany(employee => employee.DepartmentAssignments)
                .HasForeignKey(assignment => assignment.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Department>()
                .WithMany()
                .HasForeignKey(assignment => assignment.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EmployeeDepartmentRole>(entity =>
        {
            entity.ToTable("EmployeeDepartmentRoles");
            entity.HasKey(role => new
            {
                role.EmployeeId,
                role.DepartmentId,
                role.RoleId
            });
            entity.HasOne<EmployeeDepartment>()
                .WithMany(assignment => assignment.Roles)
                .HasForeignKey(role => new
                {
                    role.EmployeeId,
                    role.DepartmentId
                })
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Service>(entity =>
        {
            entity.ToTable("Services");
            entity.HasKey(service => service.UniqueId);
            entity.Property(service => service.Title)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(service => service.Description)
                .HasMaxLength(1000);
            entity.HasIndex(service => new
            {
                service.DepartmentId,
                service.Title
            }).IsUnique();
            entity.HasOne<Department>()
                .WithMany()
                .HasForeignKey(service => service.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EmployeeDepartmentService>(entity =>
        {
            entity.ToTable("EmployeeDepartmentServices");
            entity.HasKey(qualification => new
            {
                qualification.EmployeeId,
                qualification.DepartmentId,
                qualification.ServiceId
            });
            entity.HasOne<EmployeeDepartment>()
                .WithMany(assignment => assignment.Services)
                .HasForeignKey(qualification => new
                {
                    qualification.EmployeeId,
                    qualification.DepartmentId
                })
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne<Service>()
                .WithMany()
                .HasForeignKey(qualification => qualification.ServiceId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
