using StudentApp.Domain.Entities;
using StudentApp.Domain.Interfaces;

namespace StudentApp.Application.Services;

public class InstructorService
{
    private readonly IUnitOfWork _uow;

    public InstructorService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public (bool Ok, string Message) AddInstructor(string firstName, string lastName, string email, string department)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            return (false, "First and last name are required.");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            return (false, "A valid email is required.");

        _uow.Instructors.Insert(new Instructor
        {
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            Email = email.Trim().ToLower(),
            Department = department.Trim()
        });

        return (true, "Instructor added successfully.");
    }

    public (bool Ok, string Message) UpdateInstructor(int id, string department)
    {
        var existing = _uow.Instructors.GetById(id);
        if (existing == null)
            return (false, "Instructor not found.");

        existing.Department = department.Trim();
        _uow.Instructors.Update(existing);

        return (true, "Instructor updated successfully.");
    }

    public (bool Ok, string Message) DeleteInstructor(int id)
    {
        var existing = _uow.Instructors.GetById(id);
        if (existing == null)
            return (false, "Instructor not found.");

        _uow.Instructors.Delete(id);
        return (true, "Instructor deleted successfully.");
    }

    public List<Instructor> ListAll(string? search = null) => _uow.Instructors.GetAll()
        .Where(i => SearchHelper.Matches(search, i.InstructorId, i.FirstName, i.LastName, $"{i.FirstName} {i.LastName}"))
        .ToList();

    public Instructor? GetById(int id) => _uow.Instructors.GetById(id);
}
