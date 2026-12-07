namespace UniversityManagement.Domain;

public class Assignment : Entity
{
    public string Title { get; }
    public DateOnly DueDate { get; }

    public Assignment(string title, DateOnly dueDate)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        if (dueDate == default)
            throw new ArgumentException("Due date is required.", nameof(dueDate));

        Title = title.Trim();
        DueDate = dueDate;
    }

    public override string ToString() => $"{Title} (due {DueDate})";
}
