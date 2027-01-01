namespace AppointmentManagementSystem.Modules.Organization.Domain;

public sealed class Service
{
    public int UniqueId { get; private set; }

    public int DepartmentId { get; private set; }

    public string Title { get; private set; } = null!;

    public string? Description { get; private set; }

    private Service()
    {
    }

    public Service(int departmentId, string title, string? description)
    {
        if (departmentId <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(departmentId));
        }

        DepartmentId = departmentId;
        SetDetails(title, description);
    }

    public void Update(string title, string? description)
    {
        SetDetails(title, description);
    }

    private void SetDetails(string title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Service title is required.", nameof(title));
        }

        if (title.Trim().Length > 200)
        {
            throw new ArgumentException(
                "Service title cannot exceed 200 characters.",
                nameof(title));
        }

        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();
    }
}
