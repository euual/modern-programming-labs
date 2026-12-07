using UniversityManagement.Domain;

namespace UniversityManagement.App;

public static class TestData
{
    public static List<Student> CreateStudents() =>
    [
        new() { Name = "Petrenko Ivan", Email = "petrenko@univ.edu", MiddleName = "Mykolaiovych" },
        new() { Name = "Koval Olha", Email = "koval@univ.edu" },
        new() { Name = "Shevchenko Andrii", Email = "shevchenko@univ.edu", MiddleName = "Petrovych" },
        new() { Name = "Bondarenko Maria", Email = "bondarenko@univ.edu" },
        new() { Name = "Tkachenko Dmytro", Email = "tkachenko@univ.edu" },
        new() { Name = "Kravchenko Sofiia", Email = "kravchenko@univ.edu", MiddleName = "Ivanivna" },
        new() { Name = "Melnyk Oleksandr", Email = "melnyk@univ.edu" },
        new() { Name = "Boiko Anna", Email = "boiko@univ.edu" },
        new() { Name = "Moroz Taras", Email = "moroz@univ.edu", MiddleName = "Vasylovych" },
        new() { Name = "Lysenko Yuliia", Email = "lysenko@univ.edu" },
        new() { Name = "Savchenko Maksym", Email = "savchenko@univ.edu" },
        new() { Name = "Rudenko Iryna", Email = "rudenko@univ.edu" },
        new() { Name = "Marchenko Bohdan", Email = "marchenko@univ.edu", MiddleName = "Serhiiovych" },
        new() { Name = "Polishchuk Kateryna", Email = "polishchuk@univ.edu" },
        new() { Name = "Hnatiuk Yevhen", Email = "hnatiuk@univ.edu" },
        new() { Name = "Ivanenko Daryna", Email = "ivanenko@univ.edu" },
        new() { Name = "Kovalenko Artem", Email = "kovalenko@univ.edu" },
        new() { Name = "Zinchenko Viktoriia", Email = "zinchenko@univ.edu", MiddleName = "Olehivna" },
        new() { Name = "Pavlenko Roman", Email = "pavlenko@univ.edu" },
        new() { Name = "Sydorenko Alina", Email = "sydorenko@univ.edu" }
    ];

    public static List<Course> CreateCourses()
    {
        var percentage = new PercentageGradingStrategy();
        var passFail = new PassFailGradingStrategy();

        var oop = new Course(new CourseCode("CS", 201), "Object-Oriented Programming", 5, percentage);
        oop.AddAssignment(new Assignment("Lab 1: Git", new DateOnly(2026, 9, 15)));
        oop.AddAssignment(new Assignment("Lab 2: OOP", new DateOnly(2026, 10, 1)));
        oop.AddAssignment(new Assignment("Lab 3: Modern C#", new DateOnly(2026, 10, 20)));

        var db = new Course(new CourseCode("CS", 305), "Databases", 4, percentage);
        db.AddAssignment(new Assignment("ER diagram", new DateOnly(2026, 9, 30)));
        db.AddAssignment(new Assignment("SQL queries", new DateOnly(2026, 11, 5)));

        var math = new Course(new CourseCode("MA", 101), "Higher Mathematics", 6, percentage);
        math.AddAssignment(new Assignment("Limits", new DateOnly(2026, 9, 20)));
        math.AddAssignment(new Assignment("Derivatives", new DateOnly(2026, 10, 15)));
        math.AddAssignment(new Assignment("Integrals", new DateOnly(2026, 11, 25)));

        var english = new Course(new CourseCode("EN", 110), "Technical English", 3, percentage);
        english.AddAssignment(new Assignment("Essay", new DateOnly(2026, 10, 10)));

        var pe = new Course(new CourseCode("PE", 101), "Physical Education", 2, passFail);

        return [oop, db, math, english, pe];
    }

    public static void EnrollStudents(IReadOnlyList<Student> students, IReadOnlyList<Course> courses)
    {
        var random = new Random(2026);

        for (var i = 0; i < students.Count; i++)
        {
            for (var j = 0; j < courses.Count; j++)
            {
                if ((i + j) % 3 == 0)
                    continue; // not every student takes every course

                var enrollment = courses[j].EnrollStudent(students[i]);

                switch ((i * 7 + j) % 10)
                {
                    case 0:
                        enrollment.Cancel();
                        break;
                    case 1:
                    case 2:
                        break; // active, no grade yet
                    case 3:
                        enrollment.AssignGrade(random.Next(45, 101));
                        break; // active, graded
                    default:
                        enrollment.AssignGrade(random.Next(45, 101));
                        enrollment.Complete(); // Completed or Failed
                        break;
                }
            }
        }
    }
}
