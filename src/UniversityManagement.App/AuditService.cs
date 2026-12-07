using UniversityManagement.Domain;

namespace UniversityManagement.App;

public class AuditService
{
    private readonly List<string> _entries = [];

    public IReadOnlyList<string> Entries => _entries.AsReadOnly();

    public void Handle(object? sender, GradeAssignedEventArgs e)
    {
        var entry = $"{e.AssignedAt:HH:mm:ss} {e.Enrollment.Course.Code} {e.Enrollment.Student}: " +
                    $"raw={e.RawScore}, final={e.FinalScore}";
        _entries.Add(entry);
        Console.WriteLine($"    [Audit] record #{_entries.Count} saved");
    }
}
