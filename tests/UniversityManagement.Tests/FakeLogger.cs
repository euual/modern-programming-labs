namespace UniversityManagement.Tests;

// Fake dependency: replaces console logger in GradingService and remembers messages
public class FakeLogger
{
    private readonly List<string> _messages = [];

    public IReadOnlyList<string> Messages => _messages;

    public void Log(string message) => _messages.Add(message);
}
