namespace UniversityManagement.Domain;

public class Student : Entity
{
    public string FullName { get; }
    public string Email { get; }

    public Student(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Student name is required.", nameof(fullName));
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new ArgumentException("Email is invalid.", nameof(email));

        FullName = fullName;
        Email = email;
    }

    public override string ToString() => FullName;
}