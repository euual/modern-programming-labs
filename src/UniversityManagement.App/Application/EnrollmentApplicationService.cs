using Microsoft.Extensions.Logging;
using UniversityManagement.Domain;

namespace UniversityManagement.App.Application;

// Application service (SRP): coordinates one operation - grade assignment.
// Grade rules (0-100, no changes after completion) stay in the domain class Enrollment.
public sealed class EnrollmentApplicationService(
    IStudentNotifier notifier,
    ILogger<EnrollmentApplicationService> logger)
{
    public void AssignGrade(Enrollment enrollment, decimal score)
    {
        ArgumentNullException.ThrowIfNull(enrollment);

        logger.LogInformation(
            "Assigning grade {Score} to {Student} in {CourseCode}",
            score, enrollment.Student.FullName, enrollment.Course.Code);

        try
        {
            enrollment.AssignGrade(score);
        }
        catch (ArgumentOutOfRangeException)
        {
            logger.LogWarning(
                "Grade {Score} for {Student} in {CourseCode} is out of range {Min}-{Max}; current grade {CurrentScore} is kept",
                score, enrollment.Student.FullName, enrollment.Course.Code,
                Enrollment.MinScore, Enrollment.MaxScore, enrollment.Score);
            throw;
        }

        notifier.Notify(
            enrollment.Student,
            $"Your grade in {enrollment.Course.Title}: {enrollment.FinalGrade}");

        logger.LogInformation(
            "Grade {Score} assigned to {Student} in {CourseCode}, student notified",
            score, enrollment.Student.FullName, enrollment.Course.Code);
    }
}
