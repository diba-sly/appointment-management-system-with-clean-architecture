using AppointmentManagementSystem.Modules.Identity.Domain;
using AppointmentManagementSystem.Modules.Identity.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AppointmentManagementSystem.Modules.Identity.Infrastructure.Seeding;

public sealed class IdentitySeeder(
    IdentityDbContext dbContext,
    RoleManager<ApplicationRole> roleManager) : IIdentitySeeder
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        foreach (var (code, description) in PermissionNames.All)
        {
            var permission = await dbContext.Permissions
                .SingleOrDefaultAsync(item => item.Code == code, cancellationToken);

            if (permission is null)
            {
                permission = new Permission
                {
                    Code = code,
                    Description = description
                };

                dbContext.Permissions.Add(permission);
                await dbContext.SaveChangesAsync(cancellationToken);
            }
        }

        await EnsureRoleAsync(
            "Manager",
            [
                PermissionNames.DepartmentManage,
                PermissionNames.EmployeeManage,
                PermissionNames.RoleManage,
                PermissionNames.AppointmentView,
                PermissionNames.AppointmentCreate,
                PermissionNames.AppointmentUpdate,
                PermissionNames.AppointmentCancel,
                PermissionNames.AppointmentComplete,
                PermissionNames.ClientView,
                PermissionNames.ClientCreate
            ],
            cancellationToken);

        await EnsureRoleAsync(
            "Reception",
            [
                PermissionNames.AppointmentView,
                PermissionNames.AppointmentCreate,
                PermissionNames.AppointmentUpdate,
                PermissionNames.AppointmentCancel,
                PermissionNames.AppointmentComplete,
                PermissionNames.ClientView,
                PermissionNames.ClientCreate
            ],
            cancellationToken);

        await EnsureRoleAsync(
            "Dentist",
            [
                PermissionNames.AppointmentView,
                PermissionNames.AppointmentUpdate,
                PermissionNames.ClientView
            ],
            cancellationToken);

        await EnsureRoleAsync(
            "HairTechnician",
            [
                PermissionNames.AppointmentView,
                PermissionNames.AppointmentUpdate,
                PermissionNames.ClientView
            ],
            cancellationToken);
    }

    private async Task EnsureRoleAsync(
        string roleName,
        IReadOnlyCollection<string> permissionCodes,
        CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByNameAsync(roleName);

        if (role is null)
        {
            var createResult = await roleManager.CreateAsync(new ApplicationRole(roleName));
            createResult.EnsureSucceeded();
            role = await roleManager.FindByNameAsync(roleName);
        }

        if (role is null)
        {
            throw new InvalidOperationException($"Could not create the '{roleName}' role.");
        }

        foreach (var permissionCode in permissionCodes)
        {
            var permission = await dbContext.Permissions
                .SingleAsync(item => item.Code == permissionCode, cancellationToken);

            var existingRolePermission = await dbContext.RolePermissions
                .SingleOrDefaultAsync(
                    item => item.RoleId == role.Id && item.PermissionId == permission.UniqueId,
                    cancellationToken);

            if (existingRolePermission is null)
            {
                dbContext.RolePermissions.Add(new RolePermission
                {
                    RoleId = role.Id,
                    PermissionId = permission.UniqueId
                });
                await dbContext.SaveChangesAsync(cancellationToken);
            }

            var existingClaim = await roleManager.GetClaimsAsync(role);
            if (!existingClaim.Any(claim =>
                    claim.Type == "permission" &&
                    claim.Value == permissionCode))
            {
                var addClaimResult = await roleManager.AddClaimAsync(
                    role,
                    new System.Security.Claims.Claim("permission", permissionCode));
                addClaimResult.EnsureSucceeded();
            }
        }
    }
}
