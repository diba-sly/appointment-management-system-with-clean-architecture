using AppointmentManagementSystem.Modules.Organization.Domain;
using AppointmentManagementSystem.Modules.Organization.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Modules.Organization.Infrastructure.Seeding;

public sealed class OrganizationSeeder(
    OrganizationDbContext dbContext) : IOrganizationSeeder
{
    private static readonly IReadOnlyDictionary<string, string?> Departments =
        new Dictionary<string, string?>
        {
            ["Dental Department"] = "Dental care and treatment services",
            ["Skin Department"] = "Skin care and dermatological services",
            ["Hair Department"] = "Hair care and styling services"
        };

    public async Task SeedAsync(
        IReadOnlyDictionary<string, int> roleIds,
        CancellationToken cancellationToken = default)
    {
        foreach (var department in Departments)
        {
            var exists = await dbContext.Departments
                .AnyAsync(
                    item => item.Title == department.Key,
                    cancellationToken);

            if (!exists)
            {
                dbContext.Departments.Add(
                    new Department(
                        department.Key,
                        department.Value));
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        await SeedEmployeeAsync(
            userId: 1,
            fullName: "Jerry Dentist",
            email: "jerry_dentist@example.com",
            phone: null,
            departmentRoles:
            [
                ("Dental Department", "Dentist")
            ],
            roleIds,
            cancellationToken);

        await SeedEmployeeAsync(
            userId: 2,
            fullName: "Dr. Mary Manager",
            email: "dr.marymanager@example.com",
            phone: null,
            departmentRoles:
            [
                ("Dental Department", "Manager"),
                ("Skin Department", "Manager"),
                ("Hair Department", "Manager")
            ],
            roleIds,
            cancellationToken);

        await SeedEmployeeAsync(
            userId: 3,
            fullName: "John Smith",
            email: "johnsmith@example.com",
            phone: null,
            departmentRoles:
            [
                ("Hair Department", "Reception"),
                ("Skin Department", "Reception"),
                ("Dental Department", "Reception"),
                ("Hair Department", "HairTechnician")
            ],
            roleIds,
            cancellationToken);
    }

    private async Task SeedEmployeeAsync(
        int userId,
        string fullName,
        string email,
        string? phone,
        IReadOnlyCollection<(string DepartmentTitle, string RoleName)> departmentRoles,
        IReadOnlyDictionary<string, int> roleIds,
        CancellationToken cancellationToken)
    {
        var employee = await dbContext.Employees
            .Include(item => item.DepartmentAssignments)
            .ThenInclude(item => item.Roles)
            .SingleOrDefaultAsync(
                item => item.UserId == userId,
                cancellationToken);

        if (employee is null)
        {
            employee = new Employee(userId, fullName, email, phone);
            dbContext.Employees.Add(employee);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        else
        {
            employee.Update(fullName, email, phone);
        }

        foreach (var (departmentTitle, roleName) in departmentRoles)
        {
            var department = await dbContext.Departments
                .SingleAsync(
                    item => item.Title == departmentTitle,
                    cancellationToken);

            if (!roleIds.TryGetValue(roleName, out var roleId))
            {
                throw new InvalidOperationException(
                    $"Role '{roleName}' was not found in Identity.");
            }

            var assignment = await dbContext.EmployeeDepartments
                .Include(item => item.Roles)
                .SingleOrDefaultAsync(
                    item => item.EmployeeId == employee.UniqueId &&
                            item.DepartmentId == department.UniqueId,
                    cancellationToken);

            if (assignment is null)
            {
                assignment = new EmployeeDepartment(
                    employee.UniqueId,
                    department.UniqueId);
                dbContext.EmployeeDepartments.Add(assignment);
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            if (!assignment.Roles.Any(role => role.RoleId == roleId))
            {
                assignment.AssignRole(roleId);
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
