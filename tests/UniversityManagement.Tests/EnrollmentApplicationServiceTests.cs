using Microsoft.Extensions.Logging.Abstractions;
using UniversityManagement.App.Application;
using UniversityManagement.Domain;
using Xunit;

namespace UniversityManagement.Tests;

// Additional task: external dependency is replaced with InMemoryStudentNotifier
public class EnrollmentApplicationServiceTests
{
    private static Enrollment CreateEnrollment() =>
        new Course(new CourseCode("CS", 201), "Object-Oriented Programming", 5, new PercentageGradingStrategy())
            .EnrollStudent(new Student { Name = "Koval Olha", Email = "olha@univ.edu" });

    private static EnrollmentApplicationService CreateService(InMemoryStudentNotifier notifier) =>
        new(notifier, NullLogger<EnrollmentApplicationService>.Instance);

    [Fact]
    public void AssignGrade_ValidScore_NotifiesStudentOnce()
    {
        // Arrange
        var notifier = new InMemoryStudentNotifier();
        var service = CreateService(notifier);
        var enrollment = CreateEnrollment();

        // Act
        service.AssignGrade(enrollment, 85);

        // Assert
        var notification = Assert.Single(notifier.Notifications);
        Assert.Same(enrollment.Student, notification.Student);
        Assert.Equal(85, enrollment.Score);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void AssignGrade_OutOfRange_DoesNotNotifyAndKeepsGrade(int invalidScore)
    {
        // Arrange
        var notifier = new InMemoryStudentNotifier();
        var service = CreateService(notifier);
        var enrollment = CreateEnrollment();
        enrollment.AssignGrade(70);

        // Act
        Assert.Throws<ArgumentOutOfRangeException>(() => service.AssignGrade(enrollment, invalidScore));

        // Assert
        Assert.Empty(notifier.Notifications);
        Assert.Equal(70, enrollment.Score);
    }
}
