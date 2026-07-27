using StudentApp.Domain.Entities;
using StudentApp.Domain.Interfaces;

namespace StudentApp.Application.Services;

public class StudentService
{
    private readonly IUnitOfWork _uow;

    public StudentService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public (int Code, string Message) RegisterStudent(string firstName, string lastName, string email, int enrollmentYear)
    {
        // Business rules checked here, in C#, before ever touching the database
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            return (0, "First and last name are required.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            return (0, "A valid email is required.");

        int currentYear = DateTime.Now.Year;
        if (enrollmentYear < 2000 || enrollmentYear > currentYear)
            return (0, $"Enrollment year must be between 2000 and {currentYear}.");

        var student = new Student
        {
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            Email = email.Trim().ToLower(),
            EnrollmentYear = enrollmentYear
        };

        return _uow.Students.InsertStudent(student);
    }

    public (int Code, string Message) ChangeEnrollmentYear(int studentId, int newYear)
    {
        int currentYear = DateTime.Now.Year;
        if (newYear < 2000 || newYear > currentYear)
            return (0, $"Enrollment year must be between 2000 and {currentYear}.");

        return _uow.Students.UpdateStudent(studentId, newYear);
    }

    public (int Code, string Message) RemoveStudent(int studentId, bool permanently = false)
    {
        if (studentId <= 0)
            return (0, "Invalid student id.");

        return _uow.Students.DeleteStudent(studentId, permanently);
    }

    public List<Student> ListActiveStudents(string? search = null)
    {
        return _uow.Students.GetAllActive()
            .Where(s => SearchHelper.Matches(search, s.StudentId, s.FirstName, s.LastName, $"{s.FirstName} {s.LastName}"))
            .ToList();
    }
}
