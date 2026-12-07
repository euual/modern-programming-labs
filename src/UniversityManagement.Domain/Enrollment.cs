namespace UniversityManagement.Domain;

public class Enrollment : Entity
{
    public const decimal MinScore = 0;
    public const decimal MaxScore = 100;

    public Student Student { get; }
    public Course Course { get; }
    public EnrollmentStatus Status { get; private set; } = EnrollmentStatus.Active;
    public decimal? Score { get; private set; }

    internal Enrollment(Student student, Course course)
    {
        Student = student;
        Course = course;
    }

    public void AssignGrade(decimal score)
    {
        if (Status != EnrollmentStatus.Active)
            throw new InvalidOperationException($"Cannot change grade: enrollment is {Status}.");
        if (score is < MinScore or > MaxScore)
            throw new ArgumentOutOfRangeException(nameof(score), $"Score must be between {MinScore} and {MaxScore}.");

        Score = score;
    }

    public void Complete()
    {
        if (Status != EnrollmentStatus.Active)
            throw new InvalidOperationException($"Cannot complete: enrollment is {Status}.");
        if (Score is not decimal score)
            throw new InvalidOperationException("Cannot complete enrollment without a grade.");

        Status = Course.GradingStrategy.IsPassed(score)
            ? EnrollmentStatus.Completed
            : EnrollmentStatus.Failed;
    }

    public void Cancel()
    {
        if (Status != EnrollmentStatus.Active)
            throw new InvalidOperationException($"Only active enrollment can be cancelled (current: {Status}).");

        Status = EnrollmentStatus.Cancelled;
    }

    public GradeCategory? Category => Score is null ? null : GradeScale.GetCategory(Score.Value);

    public bool IsHonors => this is { Status: EnrollmentStatus.Completed, Score: >= 90 };

    public string GetEnrollmentStatusDescription() => Status switch
    {
        EnrollmentStatus.Active => "Student is studying the course",
        EnrollmentStatus.Completed => "Course successfully completed",
        EnrollmentStatus.Failed => "Course failed, retake required",
        EnrollmentStatus.Cancelled => "Enrollment was cancelled",
        _ => "Unknown status"
    };

    public string FinalGrade => Score is null
        ? "no grade"
        : Course.GradingStrategy.FormatGrade(Score.Value);

    public override string ToString() => $"{Student} -> {Course.Title}: {FinalGrade} [{Status}]";
}