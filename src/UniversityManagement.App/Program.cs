using System.Text;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using UniversityManagement.App.Application;
using UniversityManagement.Domain;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Березняк Євгеній Олександрович");
Console.WriteLine("Group: 401-ТК");
Console.WriteLine($"Variant: {DomainInfo.Variant}");
Console.WriteLine($"Domain: {DomainInfo.Name}");
Console.WriteLine($".NET: {Environment.Version.Major}");

var course = new Course(new CourseCode("CS", 201), "Object-Oriented Programming", 5, new PercentageGradingStrategy());
var olha = course.EnrollStudent(new Student { Name = "Koval Olha", Email = "olha@univ.edu" });
var ivan = course.EnrollStudent(new Student { Name = "Petrenko Ivan", Email = "ivan@univ.edu", MiddleName = "Mykolaiovych" });

// 1. Composition root: all dependencies are registered here, nowhere else
Header("1. DI container with ConsoleStudentNotifier");
Console.WriteLine("  IStudentNotifier             -> ConsoleStudentNotifier (Singleton)");
Console.WriteLine("  EnrollmentApplicationService -> EnrollmentApplicationService (Transient)");
Console.WriteLine("  ILogger<T>                   -> console logger");

using (var host = BuildHost<ConsoleStudentNotifier>(args))
{
    var service = host.Services.GetRequiredService<EnrollmentApplicationService>();

    // 2. Successful scenario
    Header("2. Valid grade");
    service.AssignGrade(olha, 85);
    WaitForLogs();

    // 3. Error scenario: Warning, grade is not changed
    Header("3. Grade out of range");
    try
    {
        service.AssignGrade(olha, 150);
    }
    catch (ArgumentOutOfRangeException ex)
    {
        WaitForLogs();
        Console.WriteLine($"  Rejected by domain: {ex.Message}");
        Console.WriteLine($"  Grade of {olha.Student} is still {olha.Score}");
    }
}

// 4. Another implementation of IStudentNotifier, service code is the same
Header("4. Same service with InMemoryStudentNotifier");
using (var host = BuildHost<InMemoryStudentNotifier>(args))
{
    var service = host.Services.GetRequiredService<EnrollmentApplicationService>();
    service.AssignGrade(ivan, 92);
    WaitForLogs();

    var notifier = (InMemoryStudentNotifier)host.Services.GetRequiredService<IStudentNotifier>();
    Console.WriteLine($"  Notifications stored in memory: {notifier.Notifications.Count}");
    foreach (var n in notifier.Notifications)
        Console.WriteLine($"    {n.Student.Email}: {n.Message}");
}

Header("5. SOLID in this solution");
Console.WriteLine("  SRP: Enrollment keeps grade rules, EnrollmentApplicationService coordinates,");
Console.WriteLine("       notifiers only send messages, Program.cs only builds and runs.");
Console.WriteLine("  DIP: the service depends on IStudentNotifier and ILogger<T>, not on concrete classes.");
Console.WriteLine("  OCP: a new notifier (e.g. email) is a new class + one registration line.");

// ---------- helpers ----------

static IHost BuildHost<TNotifier>(string[] args) where TNotifier : class, IStudentNotifier
{
    var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
    {
        Args = args,
        ContentRootPath = AppContext.BaseDirectory
    });

    builder.Logging.ClearProviders();
    builder.Logging.AddSimpleConsole(options =>
    {
        options.SingleLine = true;
        options.TimestampFormat = "HH:mm:ss ";
    });

    builder.Services.AddSingleton<IStudentNotifier, TNotifier>();
    builder.Services.AddTransient<EnrollmentApplicationService>();

    return builder.Build();
}

// Console logger writes in the background; a short pause keeps the output in order
static void WaitForLogs() => Thread.Sleep(100);

static void Header(string title)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
}
