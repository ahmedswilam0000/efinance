using Microsoft.Data.SqlClient;
using StudentApp.Domain.Entities;
using StudentApp.Domain.Interfaces;

namespace StudentApp.Infrastructure.Repositories;

public class InstructorRepository : IInstructorRepository
{
    private readonly SqlConnection _conn;
    private readonly SqlTransaction? _tx;

    public InstructorRepository(SqlConnection conn, SqlTransaction? tx = null)
    {
        _conn = conn;
        _tx = tx;
    }

    public List<Instructor> GetAll()
    {
        var list = new List<Instructor>();
        using var cmd = new SqlCommand("SELECT * FROM Instructors", _conn, _tx);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Instructor
            {
                InstructorId = (int)reader["Instructor_Id"],
                FirstName = (string)reader["First_Name"],
                LastName = (string)reader["Last_Name"],
                Email = (string)reader["Email"],
                Department = reader["Department"] as string ?? ""
            });
        }
        return list;
    }

    public Instructor? GetById(int id)
    {
        using var cmd = new SqlCommand("SELECT * FROM Instructors WHERE Instructor_Id = @Id", _conn, _tx);
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new Instructor
            {
                InstructorId = (int)reader["Instructor_Id"],
                FirstName = (string)reader["First_Name"],
                LastName = (string)reader["Last_Name"],
                Email = (string)reader["Email"],
                Department = reader["Department"] as string ?? ""
            };
        }
        return null;
    }

    public void Insert(Instructor i)
    {
        using var cmd = new SqlCommand(
            "INSERT INTO Instructors (First_Name, Last_Name, Email, Department) VALUES (@F, @L, @E, @D)", _conn, _tx);
        cmd.Parameters.AddWithValue("@F", i.FirstName);
        cmd.Parameters.AddWithValue("@L", i.LastName);
        cmd.Parameters.AddWithValue("@E", i.Email);
        cmd.Parameters.AddWithValue("@D", i.Department);

        cmd.ExecuteNonQuery();
    }

    public void Update(Instructor i)
    {
        using var cmd = new SqlCommand(
            "UPDATE Instructors SET First_Name=@F, Last_Name=@L, Email=@E, Department=@D WHERE Instructor_Id=@Id", _conn, _tx);
        cmd.Parameters.AddWithValue("@F", i.FirstName);
        cmd.Parameters.AddWithValue("@L", i.LastName);
        cmd.Parameters.AddWithValue("@E", i.Email);
        cmd.Parameters.AddWithValue("@D", i.Department);
        cmd.Parameters.AddWithValue("@Id", i.InstructorId);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var cmd = new SqlCommand("DELETE FROM Instructors WHERE Instructor_Id = @Id", _conn, _tx);
        cmd.Parameters.AddWithValue("@Id", id);

        cmd.ExecuteNonQuery();
    }
}
