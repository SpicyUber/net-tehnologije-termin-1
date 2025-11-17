using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using WebApplicationMVC.Models;

namespace WebApplicationMVC.Controllers
{
    public class StudentController : Controller
    {
        static List<StudentModel> students = new();
        public IActionResult Save(StudentModel student)
        {
            if (!ModelState.IsValid) { ViewData["Message"] = "Could not save student."; ViewData["Students"] = students; return View("Student",student); }
            students.Add(student);
            ViewData["Message"] = "Student saved.";
            ViewData["Students"] = students;
            return View("Student", null);
        }

        public IActionResult Create(StudentModel student)
        {
            if (student == null) student = new();
            ViewData["Students"] = students;
            return View("Student",student);
        }
    }
}
