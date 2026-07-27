using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApp.Api.Models;
using StudentApp.Application.Services;
using StudentApp.Domain.Entities;

namespace StudentApp.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/courses")]
[Produces("application/json")]
public class CoursesApiController : ControllerBase
{
    private readonly CourseService _service;

    public CoursesApiController(CourseService service)
    {
        _service = service;
    }

    /// <summary>Gets all courses, optionally filtered by id, name, or code.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<Course>), StatusCodes.Status200OK)]
    public ActionResult<List<Course>> GetAll([FromQuery] string? search = null)
    {
        return Ok(_service.ListAll(search));
    }

    /// <summary>Gets a single course by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Course), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Course> GetById(int id)
    {
        var course = _service.GetById(id);
        if (course == null) return NotFound();
        return Ok(course);
    }

    /// <summary>Creates a new course.</summary>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Create([FromBody] CreateCourseRequest request)
    {
        var (ok, message) = _service.AddCourse(request.CourseName, request.CourseCode, request.CreditHours, request.InstructorId);
        if (!ok) return BadRequest(new { message });
        return StatusCode(StatusCodes.Status201Created, new { message });
    }

    /// <summary>Updates a course's credit hours and/or instructor.</summary>
    [Authorize]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Update(int id, [FromBody] UpdateCourseRequest request)
    {
        var (ok, message) = _service.UpdateCourse(id, request.CreditHours, request.InstructorId);
        if (!ok) return BadRequest(new { message });
        return Ok(new { message });
    }

    /// <summary>Deletes a course.</summary>
    [Authorize]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Delete(int id)
    {
        var (ok, message) = _service.DeleteCourse(id);
        if (!ok) return BadRequest(new { message });
        return Ok(new { message });
    }
}
