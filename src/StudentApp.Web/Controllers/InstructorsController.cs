using Microsoft.AspNetCore.Mvc;
using StudentApp.Application.Services;

namespace StudentApp.Web.Controllers;

public class InstructorsController : Controller
{
    private readonly InstructorService _service;

    public InstructorsController(InstructorService service)
    {
        _service = service;
    }

    public IActionResult Index(string? search)
    {
        ViewBag.Search = search;
        return View(_service.ListAll(search));
    }

    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(string firstName, string lastName, string email, string department)
    {
        var (ok, msg) = _service.AddInstructor(firstName, lastName, email, department);
        TempData["Message"] = msg;
        TempData["Success"] = ok;
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var instructor = _service.GetById(id);
        if (instructor == null) return NotFound();
        return View(instructor);
    }

    [HttpPost]
    public IActionResult Edit(int id, string department)
    {
        var (ok, msg) = _service.UpdateInstructor(id, department);
        TempData["Message"] = msg;
        TempData["Success"] = ok;
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var (ok, msg) = _service.DeleteInstructor(id);
        TempData["Message"] = msg;
        TempData["Success"] = ok;
        return RedirectToAction("Index");
    }
}
