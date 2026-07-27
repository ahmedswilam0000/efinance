using StudentApp.Domain.Entities;
using StudentApp.Domain.Interfaces;

namespace StudentApp.Application.Services;

public class CourseService
{
    private readonly IUnitOfWork _uow;

    public CourseService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public (bool Ok, string Message) AddCourse(string name, string code, int creditHours, int? instructorId)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(code))
            return (false, "Course name and code are required.");

        if (creditHours <= 0)
            return (false, "Credit hours must be greater than zero.");

        _uow.Courses.Insert(new Course
        {
            CourseName = name.Trim(),
            CourseCode = code.Trim(),
            CreditHours = creditHours,
            InstructorId = instructorId
        });

        return (true, "Course added successfully.");
    }

    public (bool Ok, string Message) UpdateCourse(int id, int creditHours, int? instructorId)
    {
        var existing = _uow.Courses.GetById(id);
        if (existing == null)
            return (false, "Course not found.");

        if (creditHours <= 0)
            return (false, "Credit hours must be greater than zero.");

        existing.CreditHours = creditHours;
        existing.InstructorId = instructorId;
        _uow.Courses.Update(existing);

        return (true, "Course updated successfully.");
    }

    public (bool Ok, string Message) DeleteCourse(int id)
    {
        var existing = _uow.Courses.GetById(id);
        if (existing == null)
            return (false, "Course not found.");

        _uow.Courses.Delete(id);
        return (true, "Course deleted successfully.");
    }

    public List<Course> ListAll(string? search = null) => _uow.Courses.GetAll()
        .Where(c => SearchHelper.Matches(search, c.CourseId, c.CourseName, c.CourseCode))
        .ToList();

    public Course? GetById(int id) => _uow.Courses.GetById(id);
}
