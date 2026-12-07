namespace UniversityManagement.Domain;

// C# 14 extension block
public static class StudentExtensions
{
    extension(Student student)
    {
        public bool HasMiddleName => student.MiddleName is not null;

        public string GetInitials() => string.Concat(
            student.FullName
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(part => $"{part[0]}."));
    }
}
