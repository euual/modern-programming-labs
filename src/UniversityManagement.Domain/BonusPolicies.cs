namespace UniversityManagement.Domain;

public static class BonusPolicies
{
    public static readonly Func<double, double> NoBonus = score => score;

    public static readonly Func<double, double> PlusFivePoints = score => Math.Min(100, score + 5);

    public static readonly Func<double, double> PlusTenPercent = score => Math.Min(100, score * 1.10);
}
