namespace UniversityManagement.Domain;

public class GradeAssignedEventArgs : EventArgs
{
    public Enrollment Enrollment { get; }
    public decimal RawScore { get; }
    public decimal FinalScore { get; }
    public DateTime AssignedAt { get; } = DateTime.Now;

    public GradeAssignedEventArgs(Enrollment enrollment, decimal rawScore, decimal finalScore)
    {
        Enrollment = enrollment;
        RawScore = rawScore;
        FinalScore = finalScore;
    }
}
