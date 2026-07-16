using StudentApp.Domain.Entities;

namespace StudentApp.Domain.Interfaces;

public interface IEnrollmentRepository
{
    List<Enrollment> GetAll();
    bool Exists(int studentId, int courseId);
    void Insert(int studentId, int courseId);
    void Delete(int studentCourseId);
}
