using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAttendanceSystem.Data;

namespace StudentAttendanceSystem.Controllers;

/// <summary>
/// Handles user authentication, session role initialization, and logout for Faculty and Students.
/// Utilizes HttpContext.Session for lightweight state management without heavy identity tables.
/// </summary>
public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;

    public AccountController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: /Account/Login
    // Redirects already-authenticated users to their respective dashboards based on session role.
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
    // Validates credentials and writes Role, UserName, and StudentId into HttpContext.Session.
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string role, string? username, string? password, string? enrollmentNo)
    {
        // Clear previous session state on every login attempt to prevent role leakage
        HttpContext.Session.Clear();

        // 1. FACULTY AUTHENTICATION: Verified against configured faculty credentials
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

        // 2. STUDENT AUTHENTICATION: Verified against existing Student record by Enrollment Number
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

            // Store StudentId in session; strictly isolates subsequent queries to this student's data
            HttpContext.Session.SetString("Role", "Student");
            HttpContext.Session.SetInt32("StudentId", student.StudentId);
            HttpContext.Session.SetString("UserName", student.FullName);
            return RedirectToAction("MyAttendance", "Attendance");
        }

        ViewBag.Error = "Please select a role (Faculty or Student).";
        return View();
    }

    // GET & POST: /Account/Logout
    // Clears the entire session and redirects back to Login.
    [HttpGet, HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction(nameof(Login));
    }
}