using StudentApp.Domain.Entities;
using StudentApp.Domain.Interfaces;

namespace StudentApp.Application.Services;

public class EnrollmentService
{
    private readonly IUnitOfWork _uow;

    public EnrollmentService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public (bool Ok, string Message) Enroll(int studentId, int courseId)
    {
        if (studentId <= 0 || courseId <= 0)
            return (false, "Please choose both a student and a course.");

        _uow.BeginTransaction();
        try
        {
            if (_uow.Enrollments.Exists(studentId, courseId))
            {
                _uow.Rollback();
                return (false, "This student is already enrolled in this course.");
            }

            _uow.Enrollments.Insert(studentId, courseId);
            _uow.Commit();
            return (true, "Student enrolled successfully.");
        }
        catch
        {
            _uow.Rollback();
            throw;
        }
    }

    public (bool Ok, string Message) Unenroll(int studentCourseId)
    {
        _uow.Enrollments.Delete(studentCourseId);
        return (true, "Enrollment removed.");
    }

    public List<Enrollment> ListAll(string? search = null) => _uow.Enrollments.GetAll()
        .Where(e => SearchHelper.Matches(search, e.StudentCourseId, e.StudentName, e.CourseName))
        .ToList();
}
