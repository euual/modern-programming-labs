namespace UniversityManagement.App.Reports;

// DTO for export: plain data only, no business rules.
// FinalGrade is null while the enrollment is not finished.
public sealed record EnrollmentReport(
    string StudentName,
    string CourseCode,
    string Status,
    decimal? FinalGrade,
    bool Passed);
