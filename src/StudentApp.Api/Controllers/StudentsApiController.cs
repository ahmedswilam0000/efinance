using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApp.Api.Models;
using StudentApp.Application.Services;
using StudentApp.Domain.Entities;

namespace StudentApp.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/students")]
[Produces("application/json")]
public class StudentsApiController : ControllerBase
{
    private readonly StudentService _service;

    public StudentsApiController(StudentService service)
    {
        _service = service;
    }

    /// <summary>Gets all active (non-deleted) students, optionally filtered by id or name.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<Student>), StatusCodes.Status200OK)]
    public ActionResult<List<Student>> GetAll([FromQuery] string? search = null)
    {
        return Ok(_service.ListActiveStudents(search));
    }

    /// <summary>Gets a single active student by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Student), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Student> GetById(int id)
    {
        var student = _service.ListActiveStudents().FirstOrDefault(s => s.StudentId == id);
        if (student == null) return NotFound();
        return Ok(student);
    }

    /// <summary>Registers a new student.</summary>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Register([FromBody] RegisterStudentRequest request)
    {
        var (code, message) = _service.RegisterStudent(request.FirstName, request.LastName, request.Email, request.EnrollmentYear);
        if (code != 1) return BadRequest(new { message });
        return StatusCode(StatusCodes.Status201Created, new { message });
    }

    /// <summary>Changes a student's enrollment year.</summary>
    [Authorize]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Update(int id, [FromBody] UpdateStudentRequest request)
    {
        var (code, message) = _service.ChangeEnrollmentYear(id, request.EnrollmentYear);
        if (code != 1) return BadRequest(new { message });
        return Ok(new { message });
    }

    /// <summary>Soft-deletes (or, optionally, hard-deletes) a student.</summary>
    [Authorize]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Delete(int id, [FromQuery] bool permanently = false)
    {
        var (code, message) = _service.RemoveStudent(id, permanently);
        if (code != 1) return BadRequest(new { message });
        return Ok(new { message });
    }
}
