namespace StudentApp.Api.Models;

public record RegisterStudentRequest(string FirstName, string LastName, string Email, int EnrollmentYear);
public record UpdateStudentRequest(int EnrollmentYear);

public record CreateCourseRequest(string CourseName, string CourseCode, int CreditHours, int? InstructorId);
public record UpdateCourseRequest(int CreditHours, int? InstructorId);

public record CreateInstructorRequest(string FirstName, string LastName, string Email, string Department);
public record UpdateInstructorRequest(string Department);

public record CreateEnrollmentRequest(int StudentId, int CourseId);

public record LoginRequest(string Username, string Password);
