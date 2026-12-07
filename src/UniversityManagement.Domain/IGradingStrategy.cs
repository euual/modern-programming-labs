namespace UniversityManagement.Domain;

public interface IGradingStrategy
{
    string Name { get; }
    bool IsPassed(decimal score);
    string FormatGrade(decimal score);
}