namespace StudentApp.Domain.Entities;

public class Student
{
    public int StudentId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public int EnrollmentYear { get; set; }
    public bool IsDeleted { get; set; }
}
