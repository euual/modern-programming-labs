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
        if (Status == EnrollmentStatus.Completed)
            throw new InvalidOperationException("Cannot change grade of a completed enrollment.");
        if (score < MinScore || score > MaxScore)
            throw new ArgumentOutOfRangeException(nameof(score), $"Score must be between {MinScore} and {MaxScore}.");

        Score = score;
    }

    public void Complete()
    {
        if (Status == EnrollmentStatus.Completed)
            throw new InvalidOperationException("Enrollment is already completed.");
        if (Score is null)
            throw new InvalidOperationException("Cannot complete enrollment without a grade.");

        Status = EnrollmentStatus.Completed;
    }

    public string FinalGrade => Score is null
        ? "no grade"
        : Course.GradingStrategy.FormatGrade(Score.Value);

    public override string ToString() => $"{Student} -> {Course.Title}: {FinalGrade} [{Status}]";
}