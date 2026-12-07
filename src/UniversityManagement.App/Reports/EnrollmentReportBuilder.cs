using UniversityManagement.Domain;

namespace UniversityManagement.App.Reports;

public static class EnrollmentReportBuilder
{
    public static List<EnrollmentReport> Build(IEnumerable<Course> courses) => courses
        .SelectMany(c => c.Enrollments)
        .Select(ToReport)
        .OrderBy(r => r.CourseCode)
        .ThenBy(r => r.StudentName)
        .ToList();

    private static EnrollmentReport ToReport(Enrollment enrollment)
    {
        var isFinished = enrollment.Status is EnrollmentStatus.Completed or EnrollmentStatus.Failed;

        return new EnrollmentReport(
            StudentName: enrollment.Student.FullName,
            CourseCode: enrollment.Course.Code.ToString(),
            Status: enrollment.Status.ToString(),
            FinalGrade: isFinished ? enrollment.Score : null,
            Passed: isFinished && enrollment.IsPassed());
    }
}
