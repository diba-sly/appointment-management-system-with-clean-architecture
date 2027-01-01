namespace AppointmentManagementSystem.Modules.Organization.Domain;

public sealed class EmployeeDepartmentService
{
    public int EmployeeId { get; private set; }

    public int DepartmentId { get; private set; }

    public int ServiceId { get; private set; }

    private EmployeeDepartmentService()
    {
    }

    public EmployeeDepartmentService(
        int employeeId,
        int departmentId,
        int serviceId)
    {
        EmployeeId = employeeId;
        DepartmentId = departmentId;
        ServiceId = serviceId;
    }
}
