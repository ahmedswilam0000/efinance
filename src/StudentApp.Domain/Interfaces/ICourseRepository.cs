using StudentApp.Domain.Entities;

namespace StudentApp.Domain.Interfaces;

public interface ICourseRepository
{
    List<Course> GetAll();
    Course? GetById(int id);
    void Insert(Course c);
    void Update(Course c);
    void Delete(int id);
}
