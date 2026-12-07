using System.Text;
using UniversityManagement.Domain;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Березняк Євгеній Олександрович");
Console.WriteLine("Group: 401-ТК");
Console.WriteLine($"Variant: {DomainInfo.Variant}");
Console.WriteLine($"Domain: {DomainInfo.Name}");
Console.WriteLine($".NET: {Environment.Version.Major}");
Console.WriteLine();

// 1. Polymorphism: one interface variable, different implementations
Console.WriteLine("=== Polymorphism ===");
IGradingStrategy[] strategies = [new PercentageGradingStrategy(), new PassFailGradingStrategy()];
foreach (IGradingStrategy strategy in strategies)
{
    Console.WriteLine($"{strategy.Name,-10} | 87 -> {strategy.FormatGrade(87),-8} | 45 -> {strategy.FormatGrade(45)}");
}
Console.WriteLine();

// 2. Domain model
Console.WriteLine("=== Courses ===");
var oop = new Course(new CourseCode("CS", 201), "Object-Oriented Programming", 5, new PercentageGradingStrategy());
var pe = new Course(new CourseCode("PE", 101), "Physical Education", 2, new PassFailGradingStrategy());

oop.AddAssignment(new Assignment("Lab 1: Git", new DateOnly(2026, 12, 10)));
oop.AddAssignment(new Assignment("Lab 2: OOP", new DateOnly(2026, 12, 17)));

var ivan = new Student { Name = "Petrenko Ivan", Email = "ivan@univ.edu", MiddleName = "Mykolaiovych" };
var olha = new Student { Name = "Koval Olha", Email = "olha@univ.edu" };

var ivanOop = oop.EnrollStudent(ivan);
var olhaOop = oop.EnrollStudent(olha);
var ivanPe = pe.EnrollStudent(ivan);

ivanOop.AssignGrade(92);
olhaOop.AssignGrade(71);
ivanPe.AssignGrade(80);
ivanOop.Complete();

foreach (var course in new[] { oop, pe })
{
    Console.WriteLine(course);
    foreach (var assignment in course.Assignments)
        Console.WriteLine($"  assignment: {assignment}");
    foreach (var enrollment in course.Enrollments)
        Console.WriteLine($"  {enrollment}");
}
Console.WriteLine();

// 3. Business rules: invalid operations are rejected
Console.WriteLine("=== Validation ===");
Try("Enroll Ivan twice", () => oop.EnrollStudent(ivan));
Try("Grade 150", () => olhaOop.AssignGrade(150));
Try("Change grade after completion", () => ivanOop.AssignGrade(50));
Try("Remove completed student", () => oop.RemoveStudent(ivan));
Try("Course with 0 credits", () => new Course(new CourseCode("XX", 100), "Empty", 0, new PassFailGradingStrategy()));

static void Try(string action, Action operation)
{
    try
    {
        operation();
        Console.WriteLine($"{action}: OK");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{action}: rejected -> {ex.Message}");
    }
}