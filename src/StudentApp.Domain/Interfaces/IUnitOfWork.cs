namespace StudentApp.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IStudentRepository Students { get; }
    ICourseRepository Courses { get; }
    IInstructorRepository Instructors { get; }
    IEnrollmentRepository Enrollments { get; }

    void BeginTransaction();
    void Commit();
    void Rollback();
}
