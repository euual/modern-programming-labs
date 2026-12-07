namespace UniversityManagement.Domain;

public class Course : Entity
{
    public const int MaxCredits = 30;

    private readonly List<Enrollment> _enrollments = [];
    private readonly List<Assignment> _assignments = [];

    public CourseCode Code { get; }
    public string Title { get; }
    public int Credits { get; }
    public IGradingStrategy GradingStrategy { get; }

    public IReadOnlyCollection<Enrollment> Enrollments => _enrollments.AsReadOnly();
    public IReadOnlyCollection<Assignment> Assignments => _assignments.AsReadOnly();

    public Course(CourseCode code, string title, int credits, IGradingStrategy gradingStrategy)
    {
        ArgumentNullException.ThrowIfNull(code);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(credits);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(credits, MaxCredits);
        ArgumentNullException.ThrowIfNull(gradingStrategy);

        Code = code;
        Title = title.Trim();
        Credits = credits;
        GradingStrategy = gradingStrategy;
    }

    public Enrollment EnrollStudent(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);

        if (_enrollments.Any(e => e.Student.Id == student.Id))
            throw new DomainRuleViolationException(
                "UniqueEnrollment",
                $"{student} is already enrolled in {Code} {Title}.");

        var enrollment = new Enrollment(student, this);
        _enrollments.Add(enrollment);
        return enrollment;
    }

    public void RemoveStudent(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);

        var enrollment = _enrollments.FirstOrDefault(e => e.Student.Id == student.Id)
            ?? throw new InvalidOperationException($"{student} is not enrolled in {Title}.");

        if (enrollment.Status is EnrollmentStatus.Completed or EnrollmentStatus.Failed)
            throw new InvalidOperationException("Finished enrollment cannot be removed.");

        _enrollments.Remove(enrollment);
    }

    public void AddAssignment(Assignment assignment)
    {
        ArgumentNullException.ThrowIfNull(assignment);

        if (_assignments.Any(a => a.Title == assignment.Title))
            throw new InvalidOperationException($"Assignment '{assignment.Title}' already exists.");

        _assignments.Add(assignment);
    }

    public override string ToString() => $"{Code} {Title} ({Credits} credits, {GradingStrategy.Name})";
}
