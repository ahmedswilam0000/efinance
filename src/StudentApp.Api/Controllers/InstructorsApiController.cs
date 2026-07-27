using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentApp.Api.Models;
using StudentApp.Application.Services;
using StudentApp.Domain.Entities;

namespace StudentApp.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/instructors")]
[Produces("application/json")]
public class InstructorsApiController : ControllerBase
{
    private readonly InstructorService _service;

    public InstructorsApiController(InstructorService service)
    {
        _service = service;
    }

    /// <summary>Gets all instructors, optionally filtered by id or name.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<Instructor>), StatusCodes.Status200OK)]
    public ActionResult<List<Instructor>> GetAll([FromQuery] string? search = null)
    {
        return Ok(_service.ListAll(search));
    }

    /// <summary>Gets a single instructor by id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Instructor), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Instructor> GetById(int id)
    {
        var instructor = _service.GetById(id);
        if (instructor == null) return NotFound();
        return Ok(instructor);
    }

    /// <summary>Creates a new instructor.</summary>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Create([FromBody] CreateInstructorRequest request)
    {
        var (ok, message) = _service.AddInstructor(request.FirstName, request.LastName, request.Email, request.Department);
        if (!ok) return BadRequest(new { message });
        return StatusCode(StatusCodes.Status201Created, new { message });
    }

    /// <summary>Updates an instructor's department.</summary>
    [Authorize]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Update(int id, [FromBody] UpdateInstructorRequest request)
    {
        var (ok, message) = _service.UpdateInstructor(id, request.Department);
        if (!ok) return BadRequest(new { message });
        return Ok(new { message });
    }

    /// <summary>Deletes an instructor.</summary>
    [Authorize]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Delete(int id)
    {
        var (ok, message) = _service.DeleteInstructor(id);
        if (!ok) return BadRequest(new { message });
        return Ok(new { message });
    }
}
