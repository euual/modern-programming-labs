using UniversityManagement.Domain;

namespace UniversityManagement.App.Application;

public sealed class ConsoleStudentNotifier : IStudentNotifier
{
    public void Notify(Student student, string message) =>
        Console.WriteLine($"    [To {student.Email}] {message}");
}
