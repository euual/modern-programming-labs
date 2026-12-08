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

Header("Student contacts directory");
Console.WriteLine($"API: {baseUrl}");
Console.WriteLine("Loading external contacts...");
foreach (var id in ids)
{
    var contact = await contactsClient.GetUserAsync(id, CancellationToken.None);
    if (contact is not null)
        Console.WriteLine($"  {contact.Id} | {contact.Name} | {contact.Email}");
}

static void Header(string title)
{
    Console.WriteLine();
    Console.WriteLine($"=== {title} ===");
}
