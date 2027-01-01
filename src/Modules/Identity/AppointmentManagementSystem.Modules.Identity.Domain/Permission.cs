namespace AppointmentManagementSystem.Modules.Identity.Domain;

public sealed class Permission
{
    public int UniqueId { get; private init; }

    public required string Code { get; init; }

    public required string Description { get; init; }
}
