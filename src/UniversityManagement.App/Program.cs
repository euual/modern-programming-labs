using System.Diagnostics;
using System.Text;
using Microsoft.Extensions.Configuration;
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

// One HttpClient for all requests
using var httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
var contactsClient = new ExternalContactsClient(httpClient);
int[] ids = [1, 2, 3];

// 1. Load three contacts concurrently
Header("1. Student contacts directory (Task.WhenAll)");
Console.WriteLine($"API: {baseUrl}");
Console.WriteLine("Loading external contacts...");

var stopwatch = Stopwatch.StartNew();
var contacts = await contactsClient.GetUsersAsync(ids, CancellationToken.None);
stopwatch.Stop();

Console.WriteLine($"Received: {contacts.Count}");
Console.WriteLine($"  {"External Id",-12} | {"Name",-25} | Email");
foreach (var c in contacts)
    Console.WriteLine($"  {c.Id,-12} | {c.Name,-25} | {c.Email}");
Console.WriteLine($"Time: {stopwatch.ElapsedMilliseconds} ms");

// 2. Sequential vs concurrent
Header("2. Sequential requests vs Task.WhenAll");
var sequentialTime = Stopwatch.StartNew();
await contactsClient.GetUsersSequentiallyAsync(ids, CancellationToken.None);
sequentialTime.Stop();

var concurrentTime = Stopwatch.StartNew();
await contactsClient.GetUsersAsync(ids, CancellationToken.None);
concurrentTime.Stop();

Console.WriteLine($"  3 sequential requests:      {sequentialTime.ElapsedMilliseconds,5} ms");
Console.WriteLine($"  3 requests with WhenAll:    {concurrentTime.ElapsedMilliseconds,5} ms");
Console.WriteLine("  Sequential time is roughly the sum of all requests, WhenAll is close to the slowest one.");
Console.WriteLine("  Results vary between runs: network delay, server load and connection reuse are different each time.");

static void Header(string title)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
}
