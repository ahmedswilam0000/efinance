using System.Data;
using Microsoft.Data.SqlClient;
using StudentApp.Domain.Entities;
using StudentApp.Domain.Interfaces;

namespace StudentApp.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly SqlConnection _conn;
    private readonly SqlTransaction? _tx;

    public StudentRepository(SqlConnection conn, SqlTransaction? tx = null)
    {
        _conn = conn;
        _tx = tx;
    }

    // Returns (StatusCode, StatusMessage)
    public (int Code, string Message) InsertStudent(Student s)
    {
        using var cmd = new SqlCommand("sp_ManipulateStudent", _conn, _tx);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@Action", "INSERT");
        cmd.Parameters.AddWithValue("@First_Name", s.FirstName);
        cmd.Parameters.AddWithValue("@Last_Name", s.LastName);
        cmd.Parameters.AddWithValue("@Email", s.Email);
        cmd.Parameters.AddWithValue("@Enrollment_Year", s.EnrollmentYear);

        var codeParam = new SqlParameter("@StatusCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var msgParam = new SqlParameter("@StatusMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
        cmd.Parameters.Add(codeParam);
        cmd.Parameters.Add(msgParam);

        cmd.ExecuteNonQuery();

        return ((int)codeParam.Value, (string)msgParam.Value);
    }

    public (int Code, string Message) UpdateStudent(int studentId, int enrollmentYear)
    {
        using var cmd = new SqlCommand("sp_ManipulateStudent", _conn, _tx);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@Action", "UPDATE");
        cmd.Parameters.AddWithValue("@Student_Id", studentId);
        cmd.Parameters.AddWithValue("@Enrollment_Year", enrollmentYear);

        var codeParam = new SqlParameter("@StatusCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var msgParam = new SqlParameter("@StatusMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
        cmd.Parameters.Add(codeParam);
        cmd.Parameters.Add(msgParam);

        cmd.ExecuteNonQuery();

        return ((int)codeParam.Value, (string)msgParam.Value);
    }

    public (int Code, string Message) DeleteStudent(int studentId, bool hardDelete = false)
    {
        using var cmd = new SqlCommand("sp_ManipulateStudent", _conn, _tx);
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.AddWithValue("@Action", "DELETE");
        cmd.Parameters.AddWithValue("@Student_Id", studentId);
        cmd.Parameters.AddWithValue("@HardDelete", hardDelete);

        var codeParam = new SqlParameter("@StatusCode", SqlDbType.Int) { Direction = ParameterDirection.Output };
        var msgParam = new SqlParameter("@StatusMessage", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output };
        cmd.Parameters.Add(codeParam);
        cmd.Parameters.Add(msgParam);

        cmd.ExecuteNonQuery();

        return ((int)codeParam.Value, (string)msgParam.Value);
    }

    public List<Student> GetAllActive()
    {
        var list = new List<Student>();

        using var cmd = new SqlCommand("SELECT * FROM Students WHERE Is_Deleted = 0", _conn, _tx);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Student
            {
                StudentId = (int)reader["Student_Id"],
                FirstName = (string)reader["First_Name"],
                LastName = (string)reader["Last_Name"],
                Email = (string)reader["Email"],
                EnrollmentYear = (int)reader["Enrollment_Year"],
                IsDeleted = (bool)reader["Is_Deleted"]
            });
        }

        return list;
    }
}
