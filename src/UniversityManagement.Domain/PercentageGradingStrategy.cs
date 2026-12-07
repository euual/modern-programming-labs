namespace UniversityManagement.Domain;

public class PercentageGradingStrategy : IGradingStrategy
{
    public string Name => "Percentage";

    public bool IsPassed(decimal score) => score >= 60;

    public string FormatGrade(decimal score) => $"{score}% ({GetLetter(score)})";

    private static string GetLetter(decimal score) => score switch
    {
        >= 90 => "A",
        >= 82 => "B",
        >= 74 => "C",
        >= 64 => "D",
        >= 60 => "E",
        _ => "F"
    };
}