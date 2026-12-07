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

// Action<string>: logger used by domain operations
Action<string> logger = message => Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");

// 1. Func<double, double>: bonus policies
Header("1. Bonus policies (Func + lambda)");
var policies = new Dictionary<string, Func<double, double>>
{
    ["No bonus"] = BonusPolicies.NoBonus,
    ["+5 points"] = BonusPolicies.PlusFivePoints,
    ["+10%"] = BonusPolicies.PlusTenPercent,
    ["Custom: +2 points"] = score => Math.Min(100, score + 2)
};
foreach (var (name, policy) in policies)
    Console.WriteLine($"  {name,-18} 70 -> {policy(70),-5} 97 -> {policy(97)}");

// 2. Event GradeAssigned with two subscribers
Header("2. Event GradeAssigned (publisher + 2 subscribers)");
var gradingService = new GradingService(logger);
var notificationService = new StudentNotificationService();
var auditService = new AuditService();

gradingService.GradeAssigned += notificationService.Handle;
gradingService.GradeAssigned += auditService.Handle;

var oop = new Course(new CourseCode("CS", 201), "Object-Oriented Programming", 5, new PercentageGradingStrategy());
var pe = new Course(new CourseCode("PE", 101), "Physical Education", 2, new PassFailGradingStrategy());

var ivan = new Student { Name = "Petrenko Ivan", Email = "ivan@univ.edu", MiddleName = "Mykolaiovych" };
var olha = new Student { Name = "Koval Olha", Email = "olha@univ.edu" };
var taras = new Student { Name = "Moroz Taras", Email = "taras@univ.edu" };

var ivanOop = oop.EnrollStudent(ivan);
var olhaOop = oop.EnrollStudent(olha);
var tarasOop = oop.EnrollStudent(taras);
var ivanPe = pe.EnrollStudent(ivan);

gradingService.AssignGrade(ivanOop, 88, BonusPolicies.PlusFivePoints);
gradingService.AssignGrade(olhaOop, 52, BonusPolicies.PlusTenPercent);
gradingService.AssignGrade(ivanPe, 75);

gradingService.Complete(ivanOop);
gradingService.Complete(olhaOop);
gradingService.Cancel(tarasOop);

// 3. Unsubscribe with -=
Header("3. Unsubscribe notifications (-=)");
gradingService.GradeAssigned -= notificationService.Handle;
var olhaPe = pe.EnrollStudent(olha);
gradingService.AssignGrade(olhaPe, 64);
Console.WriteLine($"  Audit entries: {auditService.Entries.Count}");
foreach (var entry in auditService.Entries)
    Console.WriteLine($"    {entry}");

// 4. Extension methods
Header("4. Extension methods");
foreach (var e in oop.Enrollments.Concat(pe.Enrollments))
    Console.WriteLine($"  {e.GetSummary()}");
Console.WriteLine();
foreach (var s in new[] { ivan, olha, taras })
    Console.WriteLine($"  {s,-30} initials: {s.GetInitials(),-8} middle name: {(s.HasMiddleName ? "yes" : "no")}");

// 5. Predicate<T>: students with average grade < 60
Header("5. Students at risk (Predicate: average < 60)");
var students = new InMemoryRepository<Student>();
var courses = new InMemoryRepository<Course>();
students.AddRange(TestData.CreateStudents());
courses.AddRange(TestData.CreateCourses());
TestData.EnrollStudents(students.GetAll().ToList(), courses.GetAll().ToList());

var stats = new UniversityStatistics(courses.GetAll());
var averages = stats.GetStudentAverages();

Predicate<StudentAverage> isAtRisk = s => s.Average < 60;
var atRisk = averages.FindAll(isAtRisk);

Console.WriteLine($"  Students with grades: {averages.Count}, at risk: {atRisk.Count}");
foreach (var s in atRisk)
    Console.WriteLine($"    {s.Student,-30} {s.Average}");
Console.WriteLine($"  Anyone at risk: {averages.Exists(isAtRisk)}");

static void Header(string title)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
}
