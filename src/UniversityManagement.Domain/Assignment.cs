namespace UniversityManagement.Domain;

public class Assignment : Entity
{
    public string Title { get; }
    public DateOnly DueDate { get; }

    public Assignment(string title, DateOnly dueDate)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Assignment title is required.", nameof(title));

        Title = title;
        DueDate = dueDate;
    }

    public override string ToString() => $"{Title} (due {DueDate})";
}