namespace AppointmentManagementSystem.Modules.Organization.Domain;

public sealed class Department
{
    public int UniqueId { get; private set; }

    public string Title { get; private set; } = null!;

    public string? Description { get; private set; }

    private Department()
    {
    }

    public Department(string title, string? description)
    {
        SetTitle(title);
        Description = description?.Trim();
    }

    public void Update(string title, string? description)
    {
        SetTitle(title);
        Description = description?.Trim();
    }

    private void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Department title is required.", nameof(title));
        }

        if (title.Trim().Length > 200)
        {
            throw new ArgumentException(
                "Department title cannot exceed 200 characters.",
                nameof(title));
        }

        Title = title.Trim();
    }
}
