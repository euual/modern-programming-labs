using System.Diagnostics;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using UniversityManagement.App;
using UniversityManagement.App.External;
using UniversityManagement.Domain;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Березняк Євгеній Олександрович");
Console.WriteLine("Group: 401-ТК");
Console.WriteLine($"Variant: {DomainInfo.Variant}");
Console.WriteLine($"Domain: {DomainInfo.Name}");
Console.WriteLine($".NET: {Environment.Version.Major}");

// Configuration: ExternalApi section in appsettings.json
var config = new ConfigurationBuilder()
    .AddJsonFile(Path.Combine(AppContext.BaseDirectory, "appsettings.json"), optional: false)
    .Build();

var baseUrl = config["ExternalApi:BaseUrl"]
    ?? throw new InvalidOperationException("ExternalApi:BaseUrl is not configured.");
var timeoutSeconds = int.TryParse(config["ExternalApi:TimeoutSeconds"], out var seconds) && seconds > 0
    ? seconds
    : 10;
var timeout = TimeSpan.FromSeconds(timeoutSeconds);

// University data: must stay unchanged after loading external contacts
var courses = new InMemoryRepository<Course>();
var students = new InMemoryRepository<Student>();
students.AddRange(TestData.CreateStudents());
courses.AddRange(TestData.CreateCourses());
TestData.EnrollStudents(students.GetAll().ToList(), courses.GetAll().ToList());
var enrollmentsBefore = courses.GetAll().Sum(c => c.Enrollments.Count);

// One HttpClient for all requests
using var httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
var contactsClient = new ExternalContactsClient(httpClient);
int[] ids = [1, 2, 3];

// 1. Load three contacts concurrently
Header("1. Student contacts directory (Task.WhenAll)");
Console.WriteLine($"API: {baseUrl}, timeout: {timeoutSeconds} s");
Console.WriteLine("Loading external contacts...");

using (var cts = new CancellationTokenSource(timeout))
{
    var stopwatch = Stopwatch.StartNew();
    var contacts = await SafeAsync("Load contacts", () => contactsClient.GetUsersAsync(ids, cts.Token));
    stopwatch.Stop();

    if (contacts is not null)
    {
        Console.WriteLine($"Received: {contacts.Count}");
        Console.WriteLine($"  {"External Id",-12} | {"Name",-25} | Email");
        foreach (var c in contacts)
            Console.WriteLine($"  {c.Id,-12} | {c.Name,-25} | {c.Email}");
        Console.WriteLine($"Time: {stopwatch.ElapsedMilliseconds} ms");
    }
}

// 2. Sequential vs concurrent
Header("2. Sequential requests vs Task.WhenAll");
using (var cts = new CancellationTokenSource(timeout))
{
    var sequentialTime = Stopwatch.StartNew();
    var sequential = await SafeAsync("Sequential", () => contactsClient.GetUsersSequentiallyAsync(ids, cts.Token));
    sequentialTime.Stop();

    var concurrentTime = Stopwatch.StartNew();
    var concurrent = await SafeAsync("Task.WhenAll", () => contactsClient.GetUsersAsync(ids, cts.Token));
    concurrentTime.Stop();

    if (sequential is not null && concurrent is not null)
    {
        Console.WriteLine($"  3 sequential requests:      {sequentialTime.ElapsedMilliseconds,5} ms");
        Console.WriteLine($"  3 requests with WhenAll:    {concurrentTime.ElapsedMilliseconds,5} ms");
        Console.WriteLine("  Sequential time is roughly the sum of all requests, WhenAll is close to the slowest one.");
        Console.WriteLine("  Results vary between runs: network delay, server load and connection reuse are different each time.");
    }
}

// 3. Domain data is not changed by importing contacts
Header("3. University data after import");
var enrollmentsAfter = courses.GetAll().Sum(c => c.Enrollments.Count);
Console.WriteLine($"  Enrollments before: {enrollmentsBefore}, after: {enrollmentsAfter}");
Console.WriteLine("  External contacts are reference data only: nobody was enrolled to a Course.");

// 4. Error handling
Header("4. Error handling");

Console.WriteLine("Not existing user (id = 999):");
using (var cts = new CancellationTokenSource(timeout))
    await SafeAsync("GetUserAsync(999)", () => contactsClient.GetUserAsync(999, cts.Token));

Console.WriteLine("Not existing server:");
using (var badClient = new HttpClient { BaseAddress = new Uri("https://jsonplaceholder.invalid/") })
using (var cts = new CancellationTokenSource(timeout))
    await SafeAsync("GetUserAsync(1)", () => new ExternalContactsClient(badClient).GetUserAsync(1, cts.Token));

Console.WriteLine("Timeout (1 ms):");
using (var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(1)))
    await SafeAsync("GetUsersAsync", () => contactsClient.GetUsersAsync(ids, cts.Token));

Console.WriteLine();
Console.WriteLine("Program finished without crashing.");

// ---------- helpers ----------

static async Task<T?> SafeAsync<T>(string operation, Func<Task<T>> action)
{
    try
    {
        return await action();
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine($"  {operation}: cancelled (timeout)");
    }
    catch (HttpRequestException ex)
    {
        var status = ex.StatusCode is null ? "no response" : $"{(int)ex.StatusCode} {ex.StatusCode}";
        Console.WriteLine($"  {operation}: HTTP error ({status}) -> {ex.Message}");
    }
    catch (JsonException ex)
    {
        Console.WriteLine($"  {operation}: invalid JSON -> {ex.Message}");
    }
    return default;
}

static void Header(string title)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
}
