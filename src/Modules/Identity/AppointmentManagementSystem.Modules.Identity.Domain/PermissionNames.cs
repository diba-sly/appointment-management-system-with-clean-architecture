namespace AppointmentManagementSystem.Modules.Identity.Domain;

public static class PermissionNames
{
    public const string DepartmentManage = "Department.Manage";
    public const string EmployeeManage = "Employee.Manage";
    public const string RoleManage = "Role.Manage";
    public const string AppointmentView = "Appointment.View";
    public const string AppointmentCreate = "Appointment.Create";
    public const string AppointmentUpdate = "Appointment.Update";
    public const string AppointmentCancel = "Appointment.Cancel";
    public const string AppointmentComplete = "Appointment.Complete";
    public const string ClientView = "Client.View";
    public const string ClientCreate = "Client.Create";

    public static IReadOnlyCollection<(string Code, string Description)> All { get; } =
    [
        (DepartmentManage, "Manage departments"),
        (EmployeeManage, "Manage employee assignments"),
        (RoleManage, "Manage roles and permissions"),
        (AppointmentView, "View appointments"),
        (AppointmentCreate, "Create appointments"),
        (AppointmentUpdate, "Modify appointments"),
        (AppointmentCancel, "Cancel appointments"),
        (AppointmentComplete, "Complete appointments"),
        (ClientView, "View client information"),
        (ClientCreate, "Register clients")
    ];
}
