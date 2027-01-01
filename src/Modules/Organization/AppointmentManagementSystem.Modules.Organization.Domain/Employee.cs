namespace AppointmentManagementSystem.Modules.Organization.Domain;

public sealed class Employee
{
    public int UniqueId { get; private set; }

    public int UserId { get; private set; }

    public string FullName { get; private set; } = null!;

    public string Email { get; private set; } = null!;

    public string? Phone { get; private set; }

    private readonly List<EmployeeDepartment> _departmentAssignments = [];

    public IReadOnlyCollection<EmployeeDepartment> DepartmentAssignments =>
        _departmentAssignments.AsReadOnly();

    private Employee()
    {
    }

    public Employee(int userId, string fullName, string email, string? phone)
    {
        if (userId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(userId));
        }

        UserId = userId;
        SetPersonalDetails(fullName, email, phone);
    }

    public void Update(string fullName, string email, string? phone)
    {
        SetPersonalDetails(fullName, email, phone);
    }

    public void AssignToDepartment(int departmentId)
    {
        if (_departmentAssignments.Any(item => item.DepartmentId == departmentId))
        {
            return;
        }

        _departmentAssignments.Add(
            new EmployeeDepartment(UniqueId, departmentId));
    }

    public void RemoveFromDepartment(int departmentId)
    {
        var assignment = _departmentAssignments
            .SingleOrDefault(item => item.DepartmentId == departmentId);

        if (assignment is not null)
        {
            _departmentAssignments.Remove(assignment);
        }
    }

    private void SetPersonalDetails(
        string fullName,
        string email,
        string? phone)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("Employee full name is required.", nameof(fullName));
        }

        if (fullName.Trim().Length > 200)
        {
            throw new ArgumentException(
                "Employee full name cannot exceed 200 characters.",
                nameof(fullName));
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Employee email is required.", nameof(email));
        }

        FullName = fullName.Trim();
        Email = email.Trim();
        Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();
    }
}
