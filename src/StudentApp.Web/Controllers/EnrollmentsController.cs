using Microsoft.AspNetCore.Mvc;
using StudentApp.Application.Services;

namespace StudentApp.Web.Controllers;

public class EnrollmentsController : Controller
{
    private readonly EnrollmentService _service;
    private readonly StudentService _studentService;
    private readonly CourseService _courseService;

    public EnrollmentsController(EnrollmentService service, StudentService studentService, CourseService courseService)
    {
        _service = service;
        _studentService = studentService;
        _courseService = courseService;
    }

    public IActionResult Index(string? search)
    {
        ViewBag.Search = search;
        return View(_service.ListAll(search));
    }

    public IActionResult Create()
    {
        ViewBag.Students = _studentService.ListActiveStudents();
        ViewBag.Courses = _courseService.ListAll();
        return View();
    }

    [HttpPost]
    public IActionResult Create(int studentId, int courseId)
    {
        var (ok, msg) = _service.Enroll(studentId, courseId);
        TempData["Message"] = msg;
        TempData["Success"] = ok;
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var (ok, msg) = _service.Unenroll(id);
        TempData["Message"] = msg;
        TempData["Success"] = ok;
        return RedirectToAction("Index");
    }
}
