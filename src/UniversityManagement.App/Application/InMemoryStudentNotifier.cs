using UniversityManagement.Domain;

namespace UniversityManagement.App.Application;

public sealed record StudentNotification(Student Student, string Message);

public sealed class InMemoryStudentNotifier : IStudentNotifier
{
    private readonly List<StudentNotification> _notifications = [];

    public IReadOnlyList<StudentNotification> Notifications => _notifications;

    public void Notify(Student student, string message) =>
        _notifications.Add(new StudentNotification(student, message));
}
