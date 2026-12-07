namespace UniversityManagement.Domain;

public record CourseCode(string Department, int Number)
{
    public string Department { get; } = !string.IsNullOrWhiteSpace(Department)
        ? Department.ToUpperInvariant()
        : throw new ArgumentException("Department is required.", nameof(Department));

    public int Number { get; } = Number is >= 100 and <= 999
        ? Number
        : throw new ArgumentOutOfRangeException(nameof(Number), "Course number must be between 100 and 999.");

    public override string ToString() => $"{Department}-{Number}";
}