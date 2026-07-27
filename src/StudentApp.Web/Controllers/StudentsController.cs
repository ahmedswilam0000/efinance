using Microsoft.AspNetCore.Mvc;
using StudentApp.Application.Services;

namespace StudentApp.Web.Controllers;

public class StudentsController : Controller
{
    private readonly StudentService _service;

    public StudentsController(StudentService service)
    {
        _service = service;
    }

    // GET: /Students
    public IActionResult Index(string? search)
    {
        ViewBag.Search = search;
        var students = _service.ListActiveStudents(search);
        return View(students);
    }

    // GET: /Students/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: /Students/Create
    [HttpPost]
    public IActionResult Create(string firstName, string lastName, string email, int enrollmentYear)
    {
        var (code, msg) = _service.RegisterStudent(firstName, lastName, email, enrollmentYear);
        TempData["Message"] = msg;
        TempData["Success"] = code == 1;
        return RedirectToAction("Index");
    }

    // GET: /Students/Edit/5
    public IActionResult Edit(int id)
    {
        var student = _service.ListActiveStudents().FirstOrDefault(s => s.StudentId == id);
        if (student == null) return NotFound();
        return View(student);
    }

    // POST: /Students/Edit/5
    [HttpPost]
    public IActionResult Edit(int id, int enrollmentYear)
    {
        var (code, msg) = _service.ChangeEnrollmentYear(id, enrollmentYear);
        TempData["Message"] = msg;
        TempData["Success"] = code == 1;
        return RedirectToAction("Index");
    }

    // POST: /Students/Delete/5
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var (code, msg) = _service.RemoveStudent(id, permanently: false);
        TempData["Message"] = msg;
        TempData["Success"] = code == 1;
        return RedirectToAction("Index");
    }
}
