using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApp.Api.Models;
using StudentApp.Application.Services;
using StudentApp.Domain.Entities;

namespace StudentApp.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/enrollments")]
[Produces("application/json")]
public class EnrollmentsApiController : ControllerBase
{
    private readonly EnrollmentService _service;

    public EnrollmentsApiController(EnrollmentService service)
    {
        _service = service;
    }

    /// <summary>Gets all enrollments, optionally filtered by id, student name, or course name.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<Enrollment>), StatusCodes.Status200OK)]
    public ActionResult<List<Enrollment>> GetAll([FromQuery] string? search = null)
    {
        return Ok(_service.ListAll(search));
    }

    /// <summary>Enrolls a student in a course.</summary>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Enroll([FromBody] CreateEnrollmentRequest request)
    {
        var (ok, message) = _service.Enroll(request.StudentId, request.CourseId);
        if (!ok) return BadRequest(new { message });
        return StatusCode(StatusCodes.Status201Created, new { message });
    }

    /// <summary>Removes an enrollment.</summary>
    [Authorize]
    [HttpDelete("{studentCourseId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Unenroll(int studentCourseId)
    {
        var (_, message) = _service.Unenroll(studentCourseId);
        return Ok(new { message });
    }
}
