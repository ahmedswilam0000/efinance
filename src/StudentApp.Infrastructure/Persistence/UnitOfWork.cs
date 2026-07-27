using Microsoft.Data.SqlClient;
using StudentApp.Domain.Interfaces;
using StudentApp.Infrastructure.Repositories;

namespace StudentApp.Infrastructure.Persistence;

// Shares a single connection (and, when needed, a single transaction) across
// all repositories so that multi-step operations commit or roll back together.
public class UnitOfWork : IUnitOfWork
{
    private readonly SqlConnection _connection;
    private SqlTransaction? _transaction;

    private StudentRepository? _students;
    private CourseRepository? _courses;
    private InstructorRepository? _instructors;
    private EnrollmentRepository? _enrollments;

    public UnitOfWork(string connectionString)
    {
        _connection = new SqlConnection(connectionString);
        var opened = false;
        try
        {
            _connection.Open();
            opened = true;
        }
        catch
        {
            throw;
        }
        finally
        {
            // If Open() failed, the connection never entered a usable state for the
            // rest of this UnitOfWork's lifetime, so release it here instead of relying
            // on the caller to dispose a half-constructed UnitOfWork.
            if (!opened)
            {
                _connection.Close();
                _connection.Dispose();
            }
        }
    }

    public IStudentRepository Students => _students ??= new StudentRepository(_connection, _transaction);
    public ICourseRepository Courses => _courses ??= new CourseRepository(_connection, _transaction);
    public IInstructorRepository Instructors => _instructors ??= new InstructorRepository(_connection, _transaction);
    public IEnrollmentRepository Enrollments => _enrollments ??= new EnrollmentRepository(_connection, _transaction);

    public void BeginTransaction()
    {
        if (_transaction != null)
            throw new InvalidOperationException("A transaction is already in progress.");

        _transaction = _connection.BeginTransaction();
        ResetRepositories();
    }

    public void Commit()
    {
        if (_transaction == null)
            throw new InvalidOperationException("No transaction is in progress.");

        try
        {
            _transaction.Commit();
        }
        catch
        {
            _transaction.Rollback();
            throw;
        }
        finally
        {
            _transaction.Dispose();
            _transaction = null;
            ResetRepositories();
        }
    }

    public void Rollback()
    {
        if (_transaction == null)
            return;

        _transaction.Rollback();
        _transaction.Dispose();
        _transaction = null;
        ResetRepositories();
    }

    private void ResetRepositories()
    {
        _students = null;
        _courses = null;
        _instructors = null;
        _enrollments = null;
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _connection.Dispose();
    }
}
