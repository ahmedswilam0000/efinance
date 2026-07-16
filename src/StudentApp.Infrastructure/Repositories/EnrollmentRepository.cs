using Microsoft.Data.SqlClient;
using StudentApp.Domain.Entities;
using StudentApp.Domain.Interfaces;

namespace StudentApp.Infrastructure.Repositories;

public class EnrollmentRepository : IEnrollmentRepository
{
    private readonly SqlConnection _conn;
    private readonly SqlTransaction? _tx;

    public EnrollmentRepository(SqlConnection conn, SqlTransaction? tx = null)
    {
        _conn = conn;
        _tx = tx;
    }

    public List<Enrollment> GetAll()
    {
        var list = new List<Enrollment>();
        using var cmd = new SqlCommand(@"
            SELECT sc.Student_Course_Id, sc.Student_Id, sc.Course_Id, sc.Enrollment_Date,
                   s.First_Name + ' ' + s.Last_Name AS StudentName,
                   c.Course_Name
            FROM Student_Courses sc
            JOIN Students s ON s.Student_Id = sc.Student_Id
            JOIN Courses c ON c.Course_Id = sc.Course_Id
            ORDER BY sc.Student_Course_Id DESC", _conn, _tx);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Enrollment
            {
                StudentCourseId = (int)reader["Student_Course_Id"],
                StudentId = (int)reader["Student_Id"],
                StudentName = (string)reader["StudentName"],
                CourseId = (int)reader["Course_Id"],
                CourseName = (string)reader["Course_Name"],
                EnrollmentDate = reader["Enrollment_Date"] as DateTime? ?? DateTime.MinValue
            });
        }
        return list;
    }

    public bool Exists(int studentId, int courseId)
    {
        using var cmd = new SqlCommand(
            "SELECT COUNT(*) FROM Student_Courses WHERE Student_Id = @S AND Course_Id = @C", _conn, _tx);
        cmd.Parameters.AddWithValue("@S", studentId);
        cmd.Parameters.AddWithValue("@C", courseId);

        return (int)cmd.ExecuteScalar() > 0;
    }

    public void Insert(int studentId, int courseId)
    {
        using var cmd = new SqlCommand(
            "INSERT INTO Student_Courses (Student_Id, Course_Id, Enrollment_Date) VALUES (@S, @C, GETDATE())", _conn, _tx);
        cmd.Parameters.AddWithValue("@S", studentId);
        cmd.Parameters.AddWithValue("@C", courseId);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int studentCourseId)
    {
        using var cmd = new SqlCommand(
            "DELETE FROM Student_Courses WHERE Student_Course_Id = @Id", _conn, _tx);
        cmd.Parameters.AddWithValue("@Id", studentCourseId);

        cmd.ExecuteNonQuery();
    }
}
