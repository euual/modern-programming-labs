using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using UniversityManagement.App;
using UniversityManagement.App.Reports;
using UniversityManagement.App.Storage;
using UniversityManagement.Domain;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Березняк Євгеній Олександрович");
Console.WriteLine("Group: 401-ТК");
Console.WriteLine($"Variant: {DomainInfo.Variant}");
Console.WriteLine($"Domain: {DomainInfo.Name}");
Console.WriteLine($".NET: {Environment.Version.Major}");

// 1. Configuration from appsettings.json
Header("1. Configuration (appsettings.json)");
var configFile = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
var config = new ConfigurationBuilder()
    .AddJsonFile(configFile, optional: false)
    .Build();

var relativePath = config["Storage:FilePath"]
    ?? throw new InvalidOperationException("Storage:FilePath is not configured.");
var writeIndented = !bool.TryParse(config["Storage:WriteIndented"], out var indented) || indented;
var filePath = Path.Combine(AppContext.BaseDirectory, relativePath);

Console.WriteLine($"  Storage:FilePath      = {relativePath}");
Console.WriteLine($"  Storage:WriteIndented = {writeIndented}");
Console.WriteLine($"  Full path             = {filePath}");

// 2. Domain data -> report (DTO)
Header("2. Build report from domain data");
var students = new InMemoryRepository<Student>();
var courses = new InMemoryRepository<Course>();
students.AddRange(TestData.CreateStudents());
courses.AddRange(TestData.CreateCourses());
TestData.EnrollStudents(students.GetAll().ToList(), courses.GetAll().ToList());

var reports = EnrollmentReportBuilder.Build(courses.GetAll());
Console.WriteLine($"  Report records: {reports.Count}");

// 3. Save to JSON file
Header("3. Save report to JSON");
var storage = new JsonReportStorage(filePath, writeIndented);
if (await TrySaveAsync(storage, reports))
{
    Console.WriteLine($"  Saved {reports.Count} records, file size {new FileInfo(storage.FilePath).Length} bytes");
    Console.WriteLine($"  Open in editor:  code \"{storage.FilePath}\"");
    Console.WriteLine("  First lines of the file:");
    foreach (var line in File.ReadLines(storage.FilePath).Take(9))
        Console.WriteLine($"    {(line.Length > 100 ? line[..100] + " ..." : line)}");
}

// 4. Read the file back and print records
Header("4. Load report from JSON");
var loaded = await TryLoadAsync(storage);
if (loaded is not null)
{
    Console.WriteLine($"  {"Student",-30} {"Course",-7} {"Status",-10} {"Grade",-6} Passed");
    foreach (var r in loaded)
        Console.WriteLine($"  {r.StudentName,-30} {r.CourseCode,-7} {r.Status,-10} {r.FinalGrade?.ToString() ?? "-",-6} {(r.Passed ? "yes" : "no")}");

    var successfullyCompleted = loaded.Count(r => r.Status == nameof(EnrollmentStatus.Completed) && r.Passed);
    Console.WriteLine();
    Console.WriteLine($"  Records loaded: {loaded.Count}");
    Console.WriteLine($"  Successfully completed: {successfullyCompleted}");
}

// 5. Error handling: missing file and broken JSON
Header("5. Error handling");
var dataDirectory = Path.GetDirectoryName(filePath)!;

Console.WriteLine("Missing file:");
await TryLoadAsync(new JsonReportStorage(Path.Combine(dataDirectory, "missing.json")));

Console.WriteLine("Broken JSON:");
var brokenPath = Path.Combine(dataDirectory, "broken.json");
await File.WriteAllTextAsync(brokenPath, "[ { \"studentName\": \"Koval Olha\", \"courseCode\": ");
await TryLoadAsync(new JsonReportStorage(brokenPath));

Console.WriteLine();
Console.WriteLine("Program finished without crashing.");

// ---------- helpers ----------

static async Task<bool> TrySaveAsync(JsonReportStorage storage, IReadOnlyCollection<EnrollmentReport> reports)
{
    try
    {
        await storage.SaveAsync(reports);
        return true;
    }
    catch (UnauthorizedAccessException ex)
    {
        Console.WriteLine($"  No access to file: {ex.Message}");
    }
    catch (IOException ex)
    {
        Console.WriteLine($"  File error: {ex.Message}");
    }
    return false;
}

static async Task<List<EnrollmentReport>?> TryLoadAsync(JsonReportStorage storage)
{
    try
    {
        return await storage.LoadAsync();
    }
    catch (FileNotFoundException ex)
    {
        Console.WriteLine($"  Error: file not found -> {ex.FileName}");
    }
    catch (JsonException ex)
    {
        Console.WriteLine($"  Error: invalid JSON -> {ex.Message}");
    }
    catch (UnauthorizedAccessException ex)
    {
        Console.WriteLine($"  Error: no access -> {ex.Message}");
    }
    catch (IOException ex)
    {
        Console.WriteLine($"  Error: file problem -> {ex.Message}");
    }
    return null;
}

static void Header(string title)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
}
