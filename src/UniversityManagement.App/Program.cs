using System.Globalization;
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

Action<string> logger = message => Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");

var gradingService = new GradingService(logger);
var notificationService = new StudentNotificationService();
var auditService = new AuditService();
gradingService.GradeAssigned += notificationService.Handle;
gradingService.GradeAssigned += auditService.Handle;

var oop = new Course(new CourseCode("CS", 201), "Object-Oriented Programming", 5, new PercentageGradingStrategy());
var ivan = new Student { Name = "Petrenko Ivan", Email = "ivan@univ.edu", MiddleName = "Mykolaiovych" };
var olha = new Student { Name = "Koval Olha", Email = "olha@univ.edu" };
var ivanOop = oop.EnrollStudent(ivan);
var olhaOop = oop.EnrollStudent(olha);

// 1. Valid operations
Header("1. Valid operations");
Execute("AssignGrade(Petrenko Ivan, 88, +5 points)",
    () => gradingService.AssignGrade(ivanOop, 88, BonusPolicies.PlusFivePoints), ivanOop);
Execute("Complete(Petrenko Ivan)",
    () => gradingService.Complete(ivanOop), ivanOop);
Execute("AssignGrade(Koval Olha, 74)",
    () => gradingService.AssignGrade(olhaOop, 74), olhaOop);

// 2. Invalid operations: state must stay the same, no GradeAssigned event
Header("2. Invalid operations");
Execute("AssignGrade(Koval Olha, 150)",
    () => gradingService.AssignGrade(olhaOop, 150), olhaOop);
Execute("AssignGrade(Petrenko Ivan, 60) after completion",
    () => gradingService.AssignGrade(ivanOop, 60), ivanOop);
Execute("EnrollStudent(Koval Olha) second time",
    () => oop.EnrollStudent(olha), olhaOop);
Execute("Complete(Petrenko Ivan) second time",
    () => gradingService.Complete(ivanOop), ivanOop);
Execute("new Student { Name = \"   \" }",
    () => _ = new Student { Name = "   ", Email = "test@univ.edu" }, olhaOop);
Execute("new Student { Email = \"olha.univ.edu\" }",
    () => _ = new Student { Name = "Test", Email = "olha.univ.edu" }, olhaOop);
Execute("new Course(credits = 0)",
    () => _ = new Course(new CourseCode("CS", 999), "Empty", 0, new PassFailGradingStrategy()), olhaOop);

// 3. Numeric input with TryParse
Header("3. Grade input with TryParse");
var taras = new Student { Name = "Moroz Taras", Email = "taras@univ.edu" };
var tarasOop = oop.EnrollStudent(taras);
string[] inputs = ["abc", "", "120", "91.5"];
foreach (var input in inputs)
{
    Console.WriteLine($"Input: \"{input}\"");
    if (TryReadGrade(input, out var grade))
    {
        gradingService.AssignGrade(tarasOop, grade);
        break;
    }
}

if (!Console.IsInputRedirected)
{
    Console.Write("Enter a new grade for Koval Olha (or press Enter to skip): ");
    var line = Console.ReadLine();
    if (!string.IsNullOrWhiteSpace(line) && TryReadGrade(line, out var userGrade))
        gradingService.AssignGrade(olhaOop, userGrade);
}

// 4. Rethrow with throw; keeps the original stack trace
Header("4. Rethrow with throw;");
try
{
    ImportGrade("Koval Olha;8O", logger);
}
catch (FormatException ex)
{
    Console.WriteLine($"Import failed: {ex.Message}");
    Console.WriteLine($"Stack trace still points to ParseScore: {ex.StackTrace?.Contains("ParseScore") == true}");
}

Header("Final state");
foreach (var e in oop.Enrollments)
    Console.WriteLine($"  {e.GetSummary()}");
Console.WriteLine($"  GradeAssigned events in audit: {auditService.Entries.Count}");

// ---------- helpers ----------

void Execute(string operation, Action action, Enrollment watched)
{
    var eventsBefore = auditService.Entries.Count;
    Console.WriteLine($"Operation: {operation}");
    try
    {
        action();
        Console.WriteLine("Result: OK");
    }
    catch (DomainRuleViolationException ex)
    {
        Console.WriteLine($"Rule violated [{ex.Rule}]: {ex.Message}");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine($"Error (out of range): {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Error (invalid argument): {ex.Message}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Error (invalid operation): {ex.Message}");
    }
    finally
    {
        Console.WriteLine($"Enrollment: {watched.Student}, score = {watched.Score?.ToString() ?? "-"}, status = {watched.Status}");
        Console.WriteLine($"New GradeAssigned events: {auditService.Entries.Count - eventsBefore}");
        Console.WriteLine();
    }
}

static bool TryReadGrade(string? input, out decimal grade)
{
    if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out grade))
    {
        Console.WriteLine("  Enter a valid number, e.g. 85 or 91.5");
        return false;
    }
    if (grade is < Enrollment.MinScore or > Enrollment.MaxScore)
    {
        Console.WriteLine($"  Grade must be between {Enrollment.MinScore} and {Enrollment.MaxScore}");
        return false;
    }
    return true;
}

static decimal ParseScore(string text) => decimal.Parse(text, CultureInfo.InvariantCulture);

static void ImportGrade(string line, Action<string> log)
{
    try
    {
        var parts = line.Split(';');
        ParseScore(parts[1]);
    }
    catch (FormatException)
    {
        log($"Import: score in \"{line}\" has wrong format, passing the error up");
        throw;
    }
}

static void Header(string title)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
}
