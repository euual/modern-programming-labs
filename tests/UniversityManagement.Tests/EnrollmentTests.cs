using UniversityManagement.Domain;
using Xunit;

namespace UniversityManagement.Tests;

public class EnrollmentTests
{
    private static Course CreateCourse() =>
        new(new CourseCode("CS", 201), "Object-Oriented Programming", 5, new PercentageGradingStrategy());

    private static Student CreateStudent() =>
        new() { Name = "Petrenko Ivan", Email = "ivan@univ.edu" };

    // 1. Successful enrollment
    [Fact]
    public void EnrollStudent_NewStudent_AddsActiveEnrollment()
    {
        // Arrange
        var course = CreateCourse();
        var student = CreateStudent();

        // Act
        var enrollment = course.EnrollStudent(student);

        // Assert
        Assert.Single(course.Enrollments);
        Assert.Same(student, enrollment.Student);
        Assert.Equal(EnrollmentStatus.Active, enrollment.Status);
        Assert.Null(enrollment.Score);
    }

    // 3. Valid grade is assigned (boundaries included)
    [Theory]
    [InlineData(0)]
    [InlineData(75)]
    [InlineData(100)]
    public void AssignGrade_ValidScore_SetsScore(int score)
    {
        // Arrange
        var enrollment = CreateCourse().EnrollStudent(CreateStudent());

        // Act
        enrollment.AssignGrade(score);

        // Assert
        Assert.Equal(score, enrollment.Score);
        Assert.Equal(EnrollmentStatus.Active, enrollment.Status);
    }

    [Fact]
    public void Complete_WithPassingGrade_ChangesStatusToCompleted()
    {
        // Arrange
        var enrollment = CreateCourse().EnrollStudent(CreateStudent());
        enrollment.AssignGrade(85);

        // Act
        enrollment.Complete();

        // Assert
        Assert.Equal(EnrollmentStatus.Completed, enrollment.Status);
        Assert.True(enrollment.IsPassed());
    }
}
