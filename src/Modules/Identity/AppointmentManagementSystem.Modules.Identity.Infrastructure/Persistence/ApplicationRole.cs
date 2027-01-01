using Microsoft.AspNetCore.Identity;

namespace AppointmentManagementSystem.Modules.Identity.Infrastructure.Persistence;

public sealed class ApplicationRole : IdentityRole<int>
{
    public ApplicationRole()
    {
    }

    public ApplicationRole(string roleName)
        : base(roleName)
    {
    }
}
