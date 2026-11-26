using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentAttendanceSystem.Data;
using StudentAttendanceSystem.Models;
using StudentAttendanceSystem.ViewModels;

namespace StudentAttendanceSystem.Controllers;

public class AttendanceController : Controller
{
    private readonly ApplicationDbContext _context;

    public AttendanceController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string? CurrentRole => HttpContext.Session.GetString("Role");
    private int? CurrentStudentId => HttpContext.Session.GetInt32("StudentId");

    private IActionResult? EnsureFaculty()
    {
        if (string.IsNullOrEmpty(CurrentRole))
            return RedirectToAction("Login", "Account");

        if (CurrentRole != "Faculty")
            return RedirectToAction(nameof(MyAttendance));

        return null;
    }

    // GET: /Attendance?subjectId=2  -> Faculty summary, optionally for one subject
    public async Task<IActionResult> Index(int? subjectId)
    {
        var guard = EnsureFaculty();
        if (guard != null) return guard;

        await LoadSubjectsAsync(subjectId);
        bool all = !subjectId.HasValue;

        var summary = await _context.Students
            .OrderBy(s => s.EnrollmentNo)
            .Select(s => new AttendanceSummaryViewModel
            {
                StudentId = s.StudentId,
                EnrollmentNo = s.EnrollmentNo,
                FullName = s.FullName,
                ClassName = s.ClassName,
                TotalClasses = s.AttendanceRecords
                    .Count(r => all || r.SubjectId == subjectId),
                AttendedClasses = s.AttendanceRecords
                    .Count(r => r.IsPresent &&
                                (all || r.SubjectId == subjectId))
            })
            .ToListAsync();

        return View(summary);
    }

    // GET: /Attendance/MyAttendance -> Student view (overall + subject-wise)
    public async Task<IActionResult> MyAttendance()
    {
        if (string.IsNullOrEmpty(CurrentRole))
            return RedirectToAction("Login", "Account");

        if (CurrentRole == "Faculty")
            return RedirectToAction(nameof(Index));

        if (!CurrentStudentId.HasValue)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        var student = await _context.Students
            .FirstOrDefaultAsync(s => s.StudentId == CurrentStudentId.Value);

        if (student == null)
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Account");
        }

        var subjects = await _context.Subjects
            .OrderBy(s => s.SubjectId)
            .ToListAsync();

        var records = await _context.AttendanceRecords
            .Where(r => r.StudentId == student.StudentId)
            .ToListAsync();

        var subjectBreakdown = subjects.Select(subj =>
        {
            var subjRecords = records.Where(r => r.SubjectId == subj.SubjectId).ToList();
            return new AttendanceSummaryViewModel
            {
                StudentId = student.StudentId,
                EnrollmentNo = subj.SubjectCode,
                FullName = subj.SubjectName,
                ClassName = student.ClassName,
                TotalClasses = subjRecords.Count,
                AttendedClasses = subjRecords.Count(r => r.IsPresent)
            };
        }).ToList();

        ViewBag.Student = student;
        ViewBag.OverallAttended = records.Count(r => r.IsPresent);
        ViewBag.OverallTotal = records.Count;
        ViewBag.OverallPercentage = records.Count == 0
            ? 0.0
            : Math.Round(records.Count(r => r.IsPresent) * 100.0 / records.Count, 1);

        return View(subjectBreakdown);
    }

    // GET: /Attendance/AddStudent
    public IActionResult AddStudent()
    {
        var guard = EnsureFaculty();
        if (guard != null) return guard;

        return View(new Student());   // class 5EC3
    }

    // POST: /Attendance/AddStudent
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddStudent(
        [Bind("EnrollmentNo,FullName,ClassName")] Student student)
    {
        var guard = EnsureFaculty();
        if (guard != null) return guard;

        student.EnrollmentNo = student.EnrollmentNo?.Trim() ?? string.Empty;

        bool exists = await _context.Students
            .AnyAsync(s => s.EnrollmentNo == student.EnrollmentNo);

        if (exists)
        {
            ModelState.AddModelError(nameof(Student.EnrollmentNo),
                "A student with this Enrollment No already exists.");
        }

        if (!ModelState.IsValid) return View(student);

        _context.Students.Add(student);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Student added successfully.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Attendance/Mark?subjectId=2&date=2026-11-20
    public async Task<IActionResult> Mark(int? subjectId, DateTime? date)
    {
        var guard = EnsureFaculty();
        if (guard != null) return guard;

        var model = new MarkAttendanceViewModel
        {
            SubjectId = subjectId ?? 0,
            AttendanceDate = (date ?? DateTime.Today).Date
        };
        await LoadSubjectsAsync(subjectId);

        if (subjectId.HasValue)
        {
            var existing = await _context.AttendanceRecords
                .Where(r => r.SubjectId == subjectId &&
                            r.AttendanceDate == model.AttendanceDate)
                .ToDictionaryAsync(r => r.StudentId, r => r.IsPresent);

            model.Students = await _context.Students
                .OrderBy(s => s.EnrollmentNo)
                .Select(s => new StudentAttendanceItem
                {
                    StudentId = s.StudentId,
                    EnrollmentNo = s.EnrollmentNo,
                    FullName = s.FullName
                })
                .ToListAsync();

            foreach (var item in model.Students)   // default: Present
            {
                item.IsPresent =
                    !existing.TryGetValue(item.StudentId, out var p) || p;
            }
        }
        return View(model);
    }

    // POST: /Attendance/Mark  (upsert: update existing, insert new)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Mark(MarkAttendanceViewModel model)
    {
        var guard = EnsureFaculty();
        if (guard != null) return guard;

        if (model.SubjectId <= 0 || !model.Students.Any())
        {
            TempData["Error"] = "Select a subject and load the students first.";
            return RedirectToAction(nameof(Mark));
        }

        var date = model.AttendanceDate.Date;
        var existing = await _context.AttendanceRecords
            .Where(r => r.SubjectId == model.SubjectId && r.AttendanceDate == date)
            .ToDictionaryAsync(r => r.StudentId);

        foreach (var item in model.Students)
        {
            if (existing.TryGetValue(item.StudentId, out var record))
            {
                record.IsPresent = item.IsPresent;                  // update
            }
            else
            {
                _context.AttendanceRecords.Add(new AttendanceRecord // insert
                {
                    StudentId = item.StudentId,
                    SubjectId = model.SubjectId,
                    AttendanceDate = date,
                    IsPresent = item.IsPresent
                });
            }
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)   // unique composite index violated
        {
            TempData["Error"] = "Attendance already exists for this date.";
            return RedirectToAction(nameof(Mark), new
            {
                subjectId = model.SubjectId,
                date = date.ToString("yyyy-MM-dd")
            });
        }

        TempData["Success"] = "Attendance saved successfully.";
        return RedirectToAction(nameof(Index), new { subjectId = model.SubjectId });
    }

    private async Task LoadSubjectsAsync(int? selectedId)
    {
        var subjects = await _context.Subjects
            .OrderBy(s => s.SubjectId)
            .Select(s => new
            {
                s.SubjectId,
                Text = s.SubjectName + " (" + s.SubjectCode + ")"
            })
            .ToListAsync();

        ViewBag.Subjects =
            new SelectList(subjects, "SubjectId", "Text", selectedId);
    }
}