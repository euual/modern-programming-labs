namespace UniversityManagement.Domain;

public static class EnrollmentExtensions
{
    public static bool IsPassed(this Enrollment enrollment) =>
        enrollment.Status != EnrollmentStatus.Cancelled
        && enrollment.Score is decimal score
        && enrollment.Course.GradingStrategy.IsPassed(score);

    public static string GetSummary(this Enrollment enrollment) =>
        $"{enrollment.Student} | {enrollment.Course.Code} | {enrollment.FinalGrade} | " +
        $"{enrollment.Status} | {(enrollment.IsPassed() ? "passed" : "not passed")}";
}
