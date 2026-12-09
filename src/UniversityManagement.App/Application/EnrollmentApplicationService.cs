using UniversityManagement.Domain;

namespace UniversityManagement.App.Application;

// Application service (SRP): coordinates one operation - grade assignment.
// Grade rules (0-100, no changes after completion) stay in the domain class Enrollment.
// The notifier comes through the constructor (DI), the service depends on the interface (DIP).
public sealed class EnrollmentApplicationService(IStudentNotifier notifier)
{
    public void AssignGrade(Enrollment enrollment, decimal score)
    {
        ArgumentNullException.ThrowIfNull(enrollment);

        enrollment.AssignGrade(score);

        notifier.Notify(
            enrollment.Student,
            $"Your grade in {enrollment.Course.Title}: {enrollment.FinalGrade}");
    }
}
