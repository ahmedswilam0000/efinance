using StudentApp.Domain.Entities;

namespace StudentApp.Domain.Interfaces;

public interface IStudentRepository
{
    // Returns (StatusCode, StatusMessage)
    (int Code, string Message) InsertStudent(Student s);
    (int Code, string Message) UpdateStudent(int studentId, int enrollmentYear);
    (int Code, string Message) DeleteStudent(int studentId, bool hardDelete = false);
    List<Student> GetAllActive();
}
