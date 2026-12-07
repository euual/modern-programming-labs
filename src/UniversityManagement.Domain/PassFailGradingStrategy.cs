namespace UniversityManagement.Domain;

public class PassFailGradingStrategy : IGradingStrategy
{
    public string Name => "Pass/Fail";

    public bool IsPassed(decimal score) => score >= 60;

    public string FormatGrade(decimal score) => IsPassed(score) ? "Pass" : "Fail";
}