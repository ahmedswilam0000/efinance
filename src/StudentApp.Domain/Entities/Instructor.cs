namespace StudentApp.Domain.Entities;

public class Instructor
{
    public int InstructorId { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Department { get; set; } = "";
}
