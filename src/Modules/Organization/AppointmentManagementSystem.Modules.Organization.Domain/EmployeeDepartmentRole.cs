namespace AppointmentManagementSystem.Modules.Organization.Domain;

public sealed class EmployeeDepartmentRole
{
    public int EmployeeId { get; private set; }

    public int DepartmentId { get; private set; }

    public int RoleId { get; private set; }

    private EmployeeDepartmentRole()
    {
    }

    public EmployeeDepartmentRole(
        int employeeId,
        int departmentId,
        int roleId)
    {
        EmployeeId = employeeId;
        DepartmentId = departmentId;
        RoleId = roleId;
    }
}
