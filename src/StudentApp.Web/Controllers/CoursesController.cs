using Microsoft.AspNetCore.Mvc;
using StudentApp.Application.Services;

namespace StudentApp.Web.Controllers;

public class CoursesController : Controller
{
    private readonly CourseService _service;
    private readonly InstructorService _instructorService;

    public CoursesController(CourseService service, InstructorService instructorService)
    {
        _service = service;
        _instructorService = instructorService;
    }

    public IActionResult Index(string? search)
    {
        ViewBag.Search = search;
        return View(_service.ListAll(search));
    }

    public IActionResult Create()
    {
        ViewBag.Instructors = _instructorService.ListAll();
        return View();
    }

    [HttpPost]
    public IActionResult Create(string courseName, string courseCode, int creditHours, int? instructorId)
    {
        var (ok, msg) = _service.AddCourse(courseName, courseCode, creditHours, instructorId);
        TempData["Message"] = msg;
        TempData["Success"] = ok;
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var course = _service.GetById(id);
        if (course == null) return NotFound();
        ViewBag.Instructors = _instructorService.ListAll();
        return View(course);
    }

    [HttpPost]
    public IActionResult Edit(int id, int creditHours, int? instructorId)
    {
        var (ok, msg) = _service.UpdateCourse(id, creditHours, instructorId);
        TempData["Message"] = msg;
        TempData["Success"] = ok;
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var (ok, msg) = _service.DeleteCourse(id);
        TempData["Message"] = msg;
        TempData["Success"] = ok;
        return RedirectToAction("Index");
    }
}
