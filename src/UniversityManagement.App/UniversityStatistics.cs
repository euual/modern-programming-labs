using UniversityManagement.Domain;

namespace UniversityManagement.App;

public record StudentAverage(Student Student, decimal Average);
public record CourseStudentCount(CourseCode Code, string Title, int StudentCount);

public class UniversityStatistics
{
    private readonly IEnumerable<Course> _courses;

    public UniversityStatistics(IEnumerable<Course> courses)
    {
        _courses = courses;
    }

    // All enrollments of all courses (SelectMany flattens course -> enrollments)
    private IEnumerable<Enrollment> AllEnrollments => _courses.SelectMany(c => c.Enrollments);

    // Enrollments that have a grade and were not cancelled
    private IEnumerable<Enrollment> GradedEnrollments => AllEnrollments
        .Where(e => e.Score is not null && e.Status != EnrollmentStatus.Cancelled);

    // 1. Active enrollments
    public List<Enrollment> GetActiveEnrollments() => AllEnrollments
        .Where(e => e.Status == EnrollmentStatus.Active)
        .ToList();

    // Average grade of every student (GroupBy student)
    private IEnumerable<StudentAverage> StudentAverages => GradedEnrollments
        .GroupBy(e => e.Student)
        .Select(g => new StudentAverage(g.Key, Math.Round(g.Average(e => e.Score!.Value), 2)));

    // Average grade of every student, lowest first
    public List<StudentAverage> GetStudentAverages() => StudentAverages
        .OrderBy(s => s.Average)
        .ToList();

    // 2. Students with average grade > 80
    public List<StudentAverage> GetStudentsWithAverageAbove(decimal threshold) => StudentAverages
        .Where(s => s.Average > threshold)
        .OrderByDescending(s => s.Average)
        .ToList();

    // 3. Average grade of all students
    public decimal GetOverallAverageGrade() =>
        Math.Round(GradedEnrollments.Average(e => e.Score!.Value), 2);

    // 4. Top-N students by average grade
    public List<StudentAverage> GetTopStudents(int count) => StudentAverages
        .OrderByDescending(s => s.Average)
        .ThenBy(s => s.Student.Name)
        .Take(count)
        .ToList();

    // 5. Number of students on each course (GroupBy course)
    public List<CourseStudentCount> GetStudentCountPerCourse() => AllEnrollments
        .Where(e => e.Status != EnrollmentStatus.Cancelled)
        .GroupBy(e => e.Course)
        .Select(g => new CourseStudentCount(g.Key.Code, g.Key.Title, g.Count()))
        .OrderByDescending(x => x.StudentCount)
        .ThenBy(x => x.Code.ToString())
        .ToList();

    // 6. All assignments of all courses (SelectMany)
    public List<(CourseCode Code, Assignment Assignment)> GetAllAssignments() => _courses
        .SelectMany(c => c.Assignments, (course, assignment) => (course.Code, assignment))
        .OrderBy(x => x.assignment.DueDate)
        .ToList();

    // 7. Course(s) with the largest number of students
    public List<CourseStudentCount> GetMostPopularCourses()
    {
        var counts = GetStudentCountPerCourse();
        var max = counts.Max(c => c.StudentCount);
        return counts.Where(c => c.StudentCount == max).ToList();
    }

    // 8. Students who have at least one grade < 60
    public List<Student> GetStudentsWithFailingGrade() => GradedEnrollments
        .Where(e => e.Score < 60)
        .Select(e => e.Student)
        .Distinct()
        .OrderBy(s => s.Name)
        .ToList();

    // 9. Do all completed enrollments have a final grade? (All)
    public bool AllCompletedHaveGrade() => AllEnrollments
        .Where(e => e.Status == EnrollmentStatus.Completed)
        .All(e => e.Score is not null);

    // 10. Dictionary CourseCode -> AverageGrade
    public Dictionary<CourseCode, decimal> GetAverageGradeByCourse() => _courses
        .Where(c => c.Enrollments.Any(e => e.Score is not null && e.Status != EnrollmentStatus.Cancelled))
        .ToDictionary(
            c => c.Code,
            c => Math.Round(c.Enrollments
                .Where(e => e.Score is not null && e.Status != EnrollmentStatus.Cancelled)
                .Average(e => e.Score!.Value), 2));
}
