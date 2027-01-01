namespace AppointmentManagementSystem.Modules.Organization.Domain;

public sealed class EmployeeDepartment
{
    public int EmployeeId { get; private set; }

    public int DepartmentId { get; private set; }

    private readonly List<EmployeeDepartmentRole> _roles = [];

    private readonly List<EmployeeDepartmentService> _services = [];

    public IReadOnlyCollection<EmployeeDepartmentRole> Roles =>
        _roles.AsReadOnly();

    public IReadOnlyCollection<EmployeeDepartmentService> Services =>
        _services.AsReadOnly();

    private EmployeeDepartment()
    {
    }

    public EmployeeDepartment(int employeeId, int departmentId)
    {
        EmployeeId = employeeId;
        DepartmentId = departmentId;
    }

    public void AssignRole(int roleId)
    {
        if (!_roles.Any(role => role.RoleId == roleId))
        {
            _roles.Add(new EmployeeDepartmentRole(EmployeeId, DepartmentId, roleId));
        }
    }

    public void RemoveRole(int roleId)
    {
        var role = _roles.SingleOrDefault(item => item.RoleId == roleId);

        if (role is not null)
        {
            _roles.Remove(role);
        }
    }

    public void QualifyForService(int serviceId)
    {
        if (!_services.Any(service => service.ServiceId == serviceId))
        {
            _services.Add(
                new EmployeeDepartmentService(
                    EmployeeId,
                    DepartmentId,
                    serviceId));
        }
    }

    public void RemoveServiceQualification(int serviceId)
    {
        var service = _services
            .SingleOrDefault(item => item.ServiceId == serviceId);

        if (service is not null)
        {
            _services.Remove(service);
        }
    }
}
