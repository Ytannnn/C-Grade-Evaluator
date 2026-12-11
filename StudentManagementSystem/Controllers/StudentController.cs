using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Controllers;

public class StudentController : Controller
{
    private static readonly List<Student> _students = new();
    private static int _nextStudentId = 1;
    private static readonly object _lock = new();

    [HttpGet]
    public IActionResult Index()
    {
        List<Student> studentsSnapshot;
        lock (_lock)
        {
            studentsSnapshot = _students.ToList();
        }

        return View(studentsSnapshot);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Student student)
    {
        if (!ModelState.IsValid)
        {
            return View(student);
        }

        lock (_lock)
        {
            student.StudentId = _nextStudentId++;
            _students.Add(student);
        }

        TempData["SuccessMessage"] = $"Student \"{student.FullName}\" (ID: {student.StudentId}) was registered successfully.";
        return RedirectToAction(nameof(Index));
    }
}
