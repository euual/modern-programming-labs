using UniversityManagement.Domain;

namespace UniversityManagement.App.Application;

// Abstraction of an external dependency (DIP): the service does not know how students are notified
public interface IStudentNotifier
{
    void Notify(Student student, string message);
}
