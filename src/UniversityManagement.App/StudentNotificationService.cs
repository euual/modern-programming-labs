using UniversityManagement.Domain;

namespace UniversityManagement.App;

public class StudentNotificationService
{
    public void Handle(object? sender, GradeAssignedEventArgs e)
    {
        var enrollment = e.Enrollment;
        Console.WriteLine($"    [Notification] To {enrollment.Student.Email}: " +
                          $"your grade in {enrollment.Course.Title} is {enrollment.FinalGrade}");
    }
}
