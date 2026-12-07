using System.Text.Json;
using UniversityManagement.App.Reports;

namespace UniversityManagement.App.Storage;

public class JsonReportStorage
{
    private readonly JsonSerializerOptions _options;

    public string FilePath { get; }

    public JsonReportStorage(string filePath, bool writeIndented = true)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        FilePath = filePath;
        _options = new JsonSerializerOptions
        {
            WriteIndented = writeIndented,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task SaveAsync(IReadOnlyCollection<EnrollmentReport> reports)
    {
        ArgumentNullException.ThrowIfNull(reports);

        var directory = Path.GetDirectoryName(FilePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(reports, _options);
        await File.WriteAllTextAsync(FilePath, json);
    }

    public async Task<List<EnrollmentReport>> LoadAsync()
    {
        if (!File.Exists(FilePath))
            throw new FileNotFoundException("Report file not found.", FilePath);

        var json = await File.ReadAllTextAsync(FilePath);

        var reports = JsonSerializer.Deserialize<List<EnrollmentReport>>(json, _options)
            ?? throw new JsonException("Report file contains no data (null).");

        if (reports.Any(r => string.IsNullOrWhiteSpace(r.StudentName) || string.IsNullOrWhiteSpace(r.CourseCode)))
            throw new JsonException("Report file contains records without student name or course code.");

        return reports;
    }
}
