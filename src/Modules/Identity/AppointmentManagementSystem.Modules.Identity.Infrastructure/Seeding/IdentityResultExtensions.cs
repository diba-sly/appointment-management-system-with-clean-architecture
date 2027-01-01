using Microsoft.AspNetCore.Identity;

namespace AppointmentManagementSystem.Modules.Identity.Infrastructure.Seeding;

internal static class IdentityResultExtensions
{
    public static void EnsureSucceeded(this IdentityResult result)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Identity operation failed: {errors}");
        }
    }
}
