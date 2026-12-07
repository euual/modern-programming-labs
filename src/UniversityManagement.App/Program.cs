using System.Text;
using UniversityManagement.App;
using UniversityManagement.Domain;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Березняк Євгеній Олександрович");
Console.WriteLine("Group: 401-ТК");
Console.WriteLine($"Variant: {DomainInfo.Variant}");
Console.WriteLine($"Domain: {DomainInfo.Name}");
Console.WriteLine($".NET: {Environment.Version.Major}");
Console.WriteLine();

// Generic repositories filled with test data
var studentRepository = new InMemoryRepository<Student>();
var courseRepository = new InMemoryRepository<Course>();

studentRepository.AddRange(TestData.CreateStudents());
courseRepository.AddRange(TestData.CreateCourses());
TestData.EnrollStudents(studentRepository.GetAll().ToList(), courseRepository.GetAll().ToList());

Console.WriteLine($"Students: {studentRepository.Count}, courses: {courseRepository.Count}, " +
                  $"enrollments: {courseRepository.GetAll().Sum(c => c.Enrollments.Count)}");

var stats = new UniversityStatistics(courseRepository.GetAll());

Header("1. Active enrollments");
var active = stats.GetActiveEnrollments();
Console.WriteLine($"Total: {active.Count}");
foreach (var e in active.Take(5))
    Console.WriteLine($"  {e.Student,-30} {e.Course.Code,-7} {e.FinalGrade}");
Console.WriteLine("  ...");

Header("2. Students with average grade > 80");
foreach (var s in stats.GetStudentsWithAverageAbove(80))
    Console.WriteLine($"  {s.Student,-30} {s.Average}");

Header("3. Average grade of all students");
Console.WriteLine($"  {stats.GetOverallAverageGrade()}");

Header("4. Top-5 students by average grade");
var place = 1;
foreach (var s in stats.GetTopStudents(5))
    Console.WriteLine($"  {place++}. {s.Student,-30} {s.Average}");

Header("5. Number of students on each course (GroupBy)");
foreach (var c in stats.GetStudentCountPerCourse())
    Console.WriteLine($"  {c.Code,-7} {c.Title,-30} {c.StudentCount}");

Header("6. All assignments of all courses (SelectMany)");
foreach (var (code, assignment) in stats.GetAllAssignments())
    Console.WriteLine($"  {code,-7} {assignment}");

Header("7. Course(s) with the most students");
foreach (var c in stats.GetMostPopularCourses())
    Console.WriteLine($"  {c.Code} {c.Title}: {c.StudentCount} students");

Header("8. Students with at least one grade < 60");
foreach (var s in stats.GetStudentsWithFailingGrade())
    Console.WriteLine($"  {s}");

Header("9. All completed enrollments have a final grade (All)");
Console.WriteLine($"  {stats.AllCompletedHaveGrade()}");

Header("10. Dictionary CourseCode -> AverageGrade");
foreach (var (code, average) in stats.GetAverageGradeByCourse())
    Console.WriteLine($"  {code,-7} {average}");

static void Header(string title)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
}
