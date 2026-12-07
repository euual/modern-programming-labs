namespace UniversityManagement.Domain;

public class GradingService
{
    private readonly Action<string> _log;

    public event EventHandler<GradeAssignedEventArgs>? GradeAssigned;

    public GradingService(Action<string> logger)
    {
        _log = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void AssignGrade(Enrollment enrollment, decimal rawScore, Func<double, double>? bonusPolicy = null)
    {
        // 1. Validate arguments
        ArgumentNullException.ThrowIfNull(enrollment);
        ArgumentOutOfRangeException.ThrowIfLessThan(rawScore, Enrollment.MinScore);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(rawScore, Enrollment.MaxScore);

        // 2. Validate state of the object
        if (enrollment.Status != EnrollmentStatus.Active)
            throw new InvalidOperationException(
                $"Cannot assign grade: enrollment of {enrollment.Student} in {enrollment.Course.Code} is {enrollment.Status}.");

        // 3. Change state (only after all checks)
        var policy = bonusPolicy ?? BonusPolicies.NoBonus;
        var finalScore = (decimal)Math.Round(Math.Clamp(policy((double)rawScore), 0, 100), 2);

        enrollment.AssignGrade(finalScore);
        _log($"Grade {finalScore} (raw {rawScore}) assigned to {enrollment.Student} in {enrollment.Course.Code}");

        // 4. Raise the success event last: it is never raised if anything above threw
        OnGradeAssigned(new GradeAssignedEventArgs(enrollment, rawScore, finalScore));
    }

    public void Complete(Enrollment enrollment)
    {
        ArgumentNullException.ThrowIfNull(enrollment);
        if (enrollment.Status != EnrollmentStatus.Active)
            throw new InvalidOperationException(
                $"Cannot complete: enrollment of {enrollment.Student} in {enrollment.Course.Code} is {enrollment.Status}.");

        enrollment.Complete();
        _log($"{enrollment.Student} finished {enrollment.Course.Code}: {enrollment.Status}");
    }

    public void Cancel(Enrollment enrollment)
    {
        ArgumentNullException.ThrowIfNull(enrollment);
        enrollment.Cancel();
        _log($"Enrollment of {enrollment.Student} in {enrollment.Course.Code} cancelled");
    }

    protected virtual void OnGradeAssigned(GradeAssignedEventArgs e) => GradeAssigned?.Invoke(this, e);
}
