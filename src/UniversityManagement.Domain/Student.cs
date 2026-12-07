namespace UniversityManagement.Domain;

public class Student : Entity
{
    private readonly string _name = string.Empty;
    private readonly string _email = string.Empty;

    public required string Name
    {
        get => _name;
        init => _name = !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new ArgumentException("Student name is required.", nameof(Name));
    }

    public required string Email
    {
        get => _email;
        init => _email = value is not null && value.Contains('@')
            ? value
            : throw new ArgumentException("Email is invalid.", nameof(Email));
    }

    public string? MiddleName { get; init; }

    public string FullName => MiddleName is null ? Name : $"{Name} {MiddleName}";

    public override string ToString() => FullName;
}