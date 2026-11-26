using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAttendanceSystem.Data;

namespace StudentAttendanceSystem.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Account/Login
    [HttpGet]
    public IActionResult Login()
    {
        var role = HttpContext.Session.GetString("Role");
        if (role == "Faculty")
            return RedirectToAction("Index", "Attendance");

        if (role == "Student")
            return RedirectToAction("MyAttendance", "Attendance");

        return View();
    }

    // POST: /Account/Login
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string role, string? username, string? password, string? enrollmentNo)
    {
        HttpContext.Session.Clear();

        if (role == "Faculty")
        {
            var cleanUser = username?.Trim() ?? string.Empty;
            var cleanPass = password ?? string.Empty;

            if (cleanUser == "faculty" && cleanPass == "faculty123")
            {
                HttpContext.Session.SetString("Role", "Faculty");
                HttpContext.Session.SetString("UserName", "Faculty");
                return RedirectToAction("Index", "Attendance");
            }

            ViewBag.Error = "Invalid faculty username or password.";
            ViewBag.SelectedRole = "Faculty";
            return View();
        }

        if (role == "Student")
        {
            var cleanEnrollment = enrollmentNo?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(cleanEnrollment))
            {
                ViewBag.Error = "Please enter your Enrollment Number.";
                ViewBag.SelectedRole = "Student";
                return View();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.EnrollmentNo == cleanEnrollment);

            if (student == null)
            {
                ViewBag.Error = "Student record not found for this Enrollment Number.";
                ViewBag.SelectedRole = "Student";
                return View();
            }

            HttpContext.Session.SetString("Role", "Student");
            HttpContext.Session.SetInt32("StudentId", student.StudentId);
            HttpContext.Session.SetString("UserName", student.FullName);
            return RedirectToAction("MyAttendance", "Attendance");
        }

        ViewBag.Error = "Please select a role (Faculty or Student).";
        return View();
    }

    // GET & POST: /Account/Logout
    [HttpGet, HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}