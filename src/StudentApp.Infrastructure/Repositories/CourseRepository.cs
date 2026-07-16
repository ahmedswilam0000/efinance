using Microsoft.Data.SqlClient;
using StudentApp.Domain.Entities;
using StudentApp.Domain.Interfaces;

namespace StudentApp.Infrastructure.Repositories;

public class CourseRepository : ICourseRepository
{
    private readonly SqlConnection _conn;
    private readonly SqlTransaction? _tx;

    public CourseRepository(SqlConnection conn, SqlTransaction? tx = null)
    {
        _conn = conn;
        _tx = tx;
    }

    public List<Course> GetAll()
    {
        var list = new List<Course>();
        using var cmd = new SqlCommand(@"
            SELECT c.Course_Id, c.Course_Name, c.Course_Code, c.Credit_Hours, c.Instructor_Id,
                   i.First_Name, i.Last_Name
            FROM Courses c
            LEFT JOIN Instructors i ON i.Instructor_Id = c.Instructor_Id", _conn, _tx);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Course
            {
                CourseId = (int)reader["Course_Id"],
                CourseName = (string)reader["Course_Name"],
                CourseCode = reader["Course_Code"] as string ?? "",
                CreditHours = reader["Credit_Hours"] as int? ?? 0,
                InstructorId = reader["Instructor_Id"] as int?,
                InstructorName = reader["First_Name"] == DBNull.Value ? null
                    : $"{reader["First_Name"]} {reader["Last_Name"]}"
            });
        }
        return list;
    }

    public Course? GetById(int id)
    {
        using var cmd = new SqlCommand("SELECT * FROM Courses WHERE Course_Id = @Id", _conn, _tx);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Course
            {
                CourseId = (int)reader["Course_Id"],
                CourseName = (string)reader["Course_Name"],
                CourseCode = reader["Course_Code"] as string ?? "",
                CreditHours = reader["Credit_Hours"] as int? ?? 0,
                InstructorId = reader["Instructor_Id"] as int?
            };
        }
        return null;
    }

    public void Insert(Course c)
    {
        using var cmd = new SqlCommand(
            "INSERT INTO Courses (Course_Name, Course_Code, Credit_Hours, Instructor_Id) VALUES (@N, @C, @H, @I)", _conn, _tx);
        cmd.Parameters.AddWithValue("@N", c.CourseName);
        cmd.Parameters.AddWithValue("@C", c.CourseCode);
        cmd.Parameters.AddWithValue("@H", c.CreditHours);
        cmd.Parameters.AddWithValue("@I", (object?)c.InstructorId ?? DBNull.Value);

        cmd.ExecuteNonQuery();
    }

    public void Update(Course c)
    {
        using var cmd = new SqlCommand(
            "UPDATE Courses SET Course_Name=@N, Course_Code=@C, Credit_Hours=@H, Instructor_Id=@I WHERE Course_Id=@Id", _conn, _tx);
        cmd.Parameters.AddWithValue("@N", c.CourseName);
        cmd.Parameters.AddWithValue("@C", c.CourseCode);
        cmd.Parameters.AddWithValue("@H", c.CreditHours);
        cmd.Parameters.AddWithValue("@I", (object?)c.InstructorId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@Id", c.CourseId);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var cmd = new SqlCommand("DELETE FROM Courses WHERE Course_Id = @Id", _conn, _tx);
        cmd.Parameters.AddWithValue("@Id", id);

        cmd.ExecuteNonQuery();
    }
}
