namespace StudentApp.Domain.Entities;

public class Course
{
    public int CourseId { get; set; }
    public string CourseName { get; set; } = "";
    public string CourseCode { get; set; } = "";
    public int CreditHours { get; set; }
    public int? InstructorId { get; set; }
    public string? InstructorName { get; set; }  // for display only, joined in
}
