using UniversityManagement.Domain;
using Xunit;

namespace UniversityManagement.Tests;

public class DomainRuleTests
{
    private static Course CreateCourse() =>
        new(new CourseCode("CS", 201), "Object-Oriented Programming", 5, new PercentageGradingStrategy());

    private static Student CreateStudent(string name, string email) =>
        new() { Name = name, Email = email };

    // 2. Grades -1 and 101 are rejected, previous grade stays
    [Theory]
    [InlineData(-1)]
    [InlineData(101)]
    public void AssignGrade_OutOfRange_ThrowsAndKeepsPreviousScore(int invalidScore)
    {
        // Arrange
        var enrollment = CreateCourse().EnrollStudent(CreateStudent("Koval Olha", "olha@univ.edu"));
        enrollment.AssignGrade(70);

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => enrollment.AssignGrade(invalidScore));

        // Assert
        Assert.Equal("score", exception.ParamName);
        Assert.Equal(70, enrollment.Score);
        Assert.Equal(EnrollmentStatus.Active, enrollment.Status);
    }

    // 4. Second enrollment of the same student is rejected, count is unchanged
    [Fact]
    public void EnrollStudent_SameStudentTwice_ThrowsAndKeepsStudentCount()
    {
        // Arrange
        var course = CreateCourse();
        var student = CreateStudent("Petrenko Ivan", "ivan@univ.edu");
        course.EnrollStudent(student);
        course.EnrollStudent(CreateStudent("Koval Olha", "olha@univ.edu"));

        // Act
        var exception = Assert.Throws<DomainRuleViolationException>(() => course.EnrollStudent(student));

        // Assert
        Assert.Equal("UniqueEnrollment", exception.Rule);
        Assert.Equal(2, course.Enrollments.Count);
    }

    [Fact]
    public void AssignGrade_AfterCompletion_ThrowsAndKeepsGrade()
    {
        // Arrange
        var enrollment = CreateCourse().EnrollStudent(CreateStudent("Petrenko Ivan", "ivan@univ.edu"));
        enrollment.AssignGrade(90);
        enrollment.Complete();

        // Act
        Assert.Throws<InvalidOperationException>(() => enrollment.AssignGrade(50));

        // Assert
        Assert.Equal(90, enrollment.Score);
        Assert.Equal(EnrollmentStatus.Completed, enrollment.Status);
    }

    [Theory]
    [InlineData(59, GradeCategory.Unsatisfactory)]
    [InlineData(60, GradeCategory.Satisfactory)]
    [InlineData(74, GradeCategory.Good)]
    [InlineData(90, GradeCategory.Excellent)]
    public void GetCategory_BoundaryScores_ReturnsExpectedCategory(int score, GradeCategory expected)
    {
        // Act
        var category = GradeScale.GetCategory(score);

        // Assert
        Assert.Equal(expected, category);
    }
}
