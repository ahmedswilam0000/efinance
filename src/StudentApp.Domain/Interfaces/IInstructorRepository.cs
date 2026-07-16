using StudentApp.Domain.Entities;

namespace StudentApp.Domain.Interfaces;

public interface IInstructorRepository
{
    List<Instructor> GetAll();
    Instructor? GetById(int id);
    void Insert(Instructor i);
    void Update(Instructor i);
    void Delete(int id);
}
