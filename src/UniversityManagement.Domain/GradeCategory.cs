namespace UniversityManagement.Domain;

public enum GradeCategory
{
    Unsatisfactory,
    Satisfactory,
    Good,
    Excellent
}

public static class GradeScale
{
    public static GradeCategory GetCategory(decimal score) => score switch
    {
        < 0 or > 100 => throw new ArgumentOutOfRangeException(nameof(score), "Score must be between 0 and 100."),
        < 60 => GradeCategory.Unsatisfactory,
        < 74 => GradeCategory.Satisfactory,
        < 90 => GradeCategory.Good,
        _ => GradeCategory.Excellent
    };
}