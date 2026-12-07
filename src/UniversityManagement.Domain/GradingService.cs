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
        ArgumentNullException.ThrowIfNull(enrollment);
        if (rawScore is < Enrollment.MinScore or > Enrollment.MaxScore)
            throw new ArgumentOutOfRangeException(nameof(rawScore), "Score must be between 0 and 100.");

        var policy = bonusPolicy ?? BonusPolicies.NoBonus;
        var finalScore = (decimal)Math.Round(Math.Clamp(policy((double)rawScore), 0, 100), 2);

        enrollment.AssignGrade(finalScore);
        _log($"Grade {finalScore} (raw {rawScore}) assigned to {enrollment.Student} in {enrollment.Course.Code}");

        OnGradeAssigned(new GradeAssignedEventArgs(enrollment, rawScore, finalScore));
    }

    public void Complete(Enrollment enrollment)
    {
        ArgumentNullException.ThrowIfNull(enrollment);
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
