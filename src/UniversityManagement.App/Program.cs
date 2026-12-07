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

// 1. record vs class: value equality vs identity
Console.WriteLine("=== Record vs class ===");
var code1 = new CourseCode("cs", 201);
var code2 = new CourseCode("CS", 201);
Console.WriteLine($"{code1} == {code2}: {code1 == code2}");
Console.WriteLine($"Same object in memory: {ReferenceEquals(code1, code2)}");

var a = new Student { Name = "Petrenko Ivan", Email = "ivan@univ.edu" };
var b = new Student { Name = "Petrenko Ivan", Email = "ivan@univ.edu" };
Console.WriteLine($"Two students with same data are equal: {a == b}");
Console.WriteLine();

// 2. required, init, nullable
Console.WriteLine("=== Students ===");
var ivan = new Student { Name = "Petrenko Ivan", Email = "ivan@univ.edu", MiddleName = "Mykolaiovych" };
var olha = new Student { Name = "Koval Olha", Email = "olha@univ.edu" };
foreach (var s in new[] { ivan, olha })
{
    Console.WriteLine($"{s.FullName,-35} middle name: {s.MiddleName ?? "(none)"}");
}
Console.WriteLine();

// 3. Polymorphism: one interface variable, different implementations
Console.WriteLine("=== Polymorphism ===");
IGradingStrategy[] strategies = [new PercentageGradingStrategy(), new PassFailGradingStrategy()];
foreach (IGradingStrategy strategy in strategies)
{
    Console.WriteLine($"{strategy.Name,-10} | 87 -> {strategy.FormatGrade(87),-8} | 45 -> {strategy.FormatGrade(45)}");
}
Console.WriteLine();

var oop = new Course(new CourseCode("CS", 201), "Object-Oriented Programming", 5, new PercentageGradingStrategy());
var pe = new Course(new CourseCode("PE", 101), "Physical Education", 2, new PassFailGradingStrategy());

oop.AddAssignment(new Assignment("Lab 1: Git", new DateOnly(2026, 12, 10)));
oop.AddAssignment(new Assignment("Lab 2: OOP", new DateOnly(2026, 12, 17)));

var ivanOop = oop.EnrollStudent(ivan);
var olhaOop = oop.EnrollStudent(olha);
var ivanPe = pe.EnrollStudent(ivan);
var olhaPe = pe.EnrollStudent(olha);

ivanOop.AssignGrade(92);
ivanOop.Complete();
olhaOop.AssignGrade(55);
olhaOop.Complete();
ivanPe.AssignGrade(80);
olhaPe.Cancel();

// 4. Pattern matching: status description, grade category, honors
Console.WriteLine("=== Enrollments ===");
foreach (var course in new[] { oop, pe })
{
    Console.WriteLine(course);
    foreach (var assignment in course.Assignments)
        Console.WriteLine($"  assignment: {assignment}");
    foreach (var e in course.Enrollments)
    {
        Console.WriteLine($"  {e}");
        Console.WriteLine($"    status:   {e.GetEnrollmentStatusDescription()}");
        Console.WriteLine($"    category: {e.Category?.ToString() ?? "-"}");
        Console.WriteLine($"    honors:   {(e.IsHonors ? "yes" : "no")}");
    }
}
Console.WriteLine();

Console.WriteLine("=== Grade scale (relational patterns) ===");
foreach (var score in new decimal[] { 45, 59, 60, 73, 74, 89, 90, 100 })
{
    Console.WriteLine($"{score,5} -> {GradeScale.GetCategory(score)}");
}
Console.WriteLine();

// 5. Rules
Console.WriteLine("=== Validation ===");
Try("Enroll Ivan twice", () => oop.EnrollStudent(ivan));
Try("Course number 42", () => new CourseCode("CS", 42));
Try("Student with invalid email", () => new Student { Name = "Test", Email = "test" });
Try("Grade a failed enrollment", () => olhaOop.AssignGrade(70));
Try("Cancel a completed enrollment", () => ivanOop.Cancel());
Try("Remove a failed student", () => oop.RemoveStudent(olha));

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