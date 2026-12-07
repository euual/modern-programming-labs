using System.Text;
using UniversityManagement.Domain;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Modern Programming Course");
Console.WriteLine("Student: Березняк Євгеній Олександрович");
Console.WriteLine("Group: 401-ТК");
Console.WriteLine($"Variant: {DomainInfo.Variant}");
Console.WriteLine($"Domain: {DomainInfo.Name}");
Console.WriteLine($".NET: {Environment.Version.Major}");