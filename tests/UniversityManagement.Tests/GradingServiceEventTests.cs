using UniversityManagement.Domain;
using Xunit;

namespace UniversityManagement.Tests;

public class GradingServiceEventTests
{
    private static Enrollment CreateEnrollment() =>
        new Course(new CourseCode("CS", 201), "Object-Oriented Programming", 5, new PercentageGradingStrategy())
            .EnrollStudent(new Student { Name = "Koval Olha", Email = "olha@univ.edu" });

    // 5. GradeAssigned is NOT raised for an invalid grade
    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void AssignGrade_InvalidScore_DoesNotRaiseGradeAssigned(int invalidScore)
    {
        // Arrange
        var logger = new FakeLogger();
        var service = new GradingService(logger.Log);
        var enrollment = CreateEnrollment();
        var eventCount = 0;
        service.GradeAssigned += (_, _) => eventCount++;

        // Act
        Assert.Throws<ArgumentOutOfRangeException>(() => service.AssignGrade(enrollment, invalidScore));

        // Assert
        Assert.Equal(0, eventCount);
        Assert.Null(enrollment.Score);
        Assert.Empty(logger.Messages);
    }

    [Fact]
    public void AssignGrade_ValidScore_RaisesGradeAssignedOnceWithBonus()
    {
        // Arrange
        var logger = new FakeLogger();
        var service = new GradingService(logger.Log);
        var enrollment = CreateEnrollment();
        var events = new List<GradeAssignedEventArgs>();
        service.GradeAssigned += (_, e) => events.Add(e);

        // Act
        service.AssignGrade(enrollment, 88, BonusPolicies.PlusFivePoints);

        // Assert
        var e = Assert.Single(events);
        Assert.Same(enrollment, e.Enrollment);
        Assert.Equal(88, e.RawScore);
        Assert.Equal(93, e.FinalScore);
        Assert.Equal(93, enrollment.Score);
        Assert.Single(logger.Messages);
    }

    [Fact]
    public void AssignGrade_CompletedEnrollment_ThrowsAndDoesNotRaiseEvent()
    {
        // Arrange
        var service = new GradingService(new FakeLogger().Log);
        var enrollment = CreateEnrollment();
        service.AssignGrade(enrollment, 80);
        service.Complete(enrollment);
        var eventCount = 0;
        service.GradeAssigned += (_, _) => eventCount++;

        // Act
        Assert.Throws<InvalidOperationException>(() => service.AssignGrade(enrollment, 95));

        // Assert
        Assert.Equal(0, eventCount);
        Assert.Equal(80, enrollment.Score);
    }

    // Additional task: two subscribers of one event are both called
    [Fact]
    public void AssignGrade_TwoSubscribers_BothAreCalledOnce()
    {
        // Arrange
        var service = new GradingService(new FakeLogger().Log);
        var enrollment = CreateEnrollment();
        var notifications = 0;
        var auditRecords = 0;
        service.GradeAssigned += (_, _) => notifications++;
        service.GradeAssigned += (_, _) => auditRecords++;

        // Act
        service.AssignGrade(enrollment, 75);

        // Assert
        Assert.Equal(1, notifications);
        Assert.Equal(1, auditRecords);
    }
}
