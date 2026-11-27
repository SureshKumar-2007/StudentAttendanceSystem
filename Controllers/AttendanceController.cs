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

    /// <summary>
    /// Server-side authorization guard.
    /// Ensures only authenticated Faculty can access management and marking actions.
    /// Unauthenticated users are sent to Login; Students are redirected to MyAttendance.
    /// </summary>
    private IActionResult? EnsureFaculty()
    {
        if (string.IsNullOrEmpty(CurrentRole))
            return RedirectToAction("Login", "Account");

        if (CurrentRole != "Faculty")
            return RedirectToAction(nameof(MyAttendance));

        return null;
    }

    /// <summary>
    /// Faculty Attendance Summary Dashboard.
    /// Supports optional Subject, Date Range (fromDate/toDate), and Below 75% Only filters.
    /// Executes a single efficient LINQ projection querying total and attended counts.
    /// </summary>
    public async Task<IActionResult> Index(int? subjectId, DateTime? fromDate, DateTime? toDate, bool below75Only = false)
    {
        var guard = EnsureFaculty();
        if (guard != null) return guard;

        await LoadSubjectsAsync(subjectId);
        DateTime? from = fromDate?.Date;
        DateTime? to = toDate?.Date;
        bool all = !subjectId.HasValue;
        int targetSubjectId = subjectId.GetValueOrDefault();
        DateTime fromVal = from.GetValueOrDefault();
        DateTime toVal = to.GetValueOrDefault();

        // LINQ Projection: Evaluates TotalClasses and AttendedClasses directly in the database
        var summary = await _context.Students
            .OrderBy(s => s.EnrollmentNo)
            .Select(s => new AttendanceSummaryViewModel
            {
                StudentId = s.StudentId,
                EnrollmentNo = s.EnrollmentNo,
                FullName = s.FullName,
                ClassName = s.ClassName,
                TotalClasses = s.AttendanceRecords
                    .Count(r => (all || r.SubjectId == targetSubjectId) &&
                                (!from.HasValue || r.AttendanceDate >= fromVal) &&
                                (!to.HasValue || r.AttendanceDate <= toVal)),
                AttendedClasses = s.AttendanceRecords
                    .Count(r => r.IsPresent &&
                                (all || r.SubjectId == targetSubjectId) &&
                                (!from.HasValue || r.AttendanceDate >= fromVal) &&
                                (!to.HasValue || r.AttendanceDate <= toVal))
            })
            .ToListAsync();

        // In-memory filter for Below 75% threshold
        if (below75Only)
        {
            summary = summary.Where(s => s.Percentage < 75.0).ToList();
        }

        ViewBag.SelectedSubjectId = subjectId;
        ViewBag.FromDate = from?.ToString("yyyy-MM-dd");
        ViewBag.ToDate = to?.ToString("yyyy-MM-dd");
        ViewBag.Below75Only = below75Only;

        return View(summary);
    }

    /// <summary>
    /// Exports the filtered attendance summary as a downloadable CSV file.
    /// Strictly adheres to active Subject, Date Range, and Below 75% filters.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> ExportCsv(int? subjectId, DateTime? fromDate, DateTime? toDate, bool below75Only = false)
    {
        var guard = EnsureFaculty();
        if (guard != null) return guard;

        DateTime? from = fromDate?.Date;
        DateTime? to = toDate?.Date;
        bool all = !subjectId.HasValue;
        int targetSubjectId = subjectId.GetValueOrDefault();
        DateTime fromVal = from.GetValueOrDefault();
        DateTime toVal = to.GetValueOrDefault();

        var summary = await _context.Students
            .OrderBy(s => s.EnrollmentNo)
            .Select(s => new AttendanceSummaryViewModel
            {
                StudentId = s.StudentId,
                EnrollmentNo = s.EnrollmentNo,
                FullName = s.FullName,
                ClassName = s.ClassName,
                TotalClasses = s.AttendanceRecords
                    .Count(r => (all || r.SubjectId == targetSubjectId) &&
                                (!from.HasValue || r.AttendanceDate >= fromVal) &&
                                (!to.HasValue || r.AttendanceDate <= toVal)),
                AttendedClasses = s.AttendanceRecords
                    .Count(r => r.IsPresent &&
                                (all || r.SubjectId == targetSubjectId) &&
                                (!from.HasValue || r.AttendanceDate >= fromVal) &&
                                (!to.HasValue || r.AttendanceDate <= toVal))
            })
            .ToListAsync();

        if (below75Only)
        {
            summary = summary.Where(s => s.Percentage < 75.0).ToList();
        }

        // Build RFC 4180 compliant CSV stream
        var sb = new System.Text.StringBuilder();
        sb.AppendLine("Enrollment No,Student Name,Class,Attended Classes,Total Classes,Attendance Percentage,Status");

        foreach (var item in summary)
        {
            sb.AppendLine(string.Join(",",
                EscapeCsv(item.EnrollmentNo),
                EscapeCsv(item.FullName),
                EscapeCsv(item.ClassName),
                item.AttendedClasses,
                item.TotalClasses,
                $"{item.Percentage:0.0}%",
                EscapeCsv(item.StatusText)
            ));
        }

        string dateSuffix = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var fileName = $"Attendance_Summary_{dateSuffix}.csv";
        var bytes = System.Text.Encoding.UTF8.GetBytes(sb.ToString());
        return File(bytes, "text/csv", fileName);
    }

    /// <summary>
    /// Escapes special CSV characters (commas, quotes, newlines) to prevent format breaking.
    /// </summary>
    private static string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }

    /// <summary>
    /// Student Attendance View with strict session isolation.
    /// Students cannot see other students' records because the query binds exclusively to CurrentStudentId.
    /// </summary>
    public async Task<IActionResult> MyAttendance()
    {
        if (string.IsNullOrEmpty(CurrentRole))
            return RedirectToAction("Login", "Account");

        if (CurrentRole == "Faculty")
            return RedirectToAction(nameof(Index));

        // Enforce student session isolation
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

        // Load attendance records ONLY for the authenticated student
        var records = await _context.AttendanceRecords
            .Where(r => r.StudentId == student.StudentId)
            .ToListAsync();

        // Calculate subject-wise breakdown in memory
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

    /// <summary>
    /// Loads the daily attendance sheet for a chosen subject and date.
    /// Pre-populates checkboxes from existing database records if already marked, or defaults to Present (true).
    /// </summary>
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
            // Fetch existing attendance records into a dictionary for O(1) status lookup by StudentId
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

            // Default to Present unless an existing record marks the student Absent
            foreach (var item in model.Students)
            {
                item.IsPresent =
                    !existing.TryGetValue(item.StudentId, out var p) || p;
            }
        }
        return View(model);
    }

    /// <summary>
    /// Saves attendance using an UPSERT strategy (Update existing record, or Insert new record).
    /// Prevents duplicate entries on the database level via the unique composite index.
    /// </summary>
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

        // Fetch existing records for this subject and date into memory
        var existing = await _context.AttendanceRecords
            .Where(r => r.SubjectId == model.SubjectId && r.AttendanceDate == date)
            .ToDictionaryAsync(r => r.StudentId);

        // Perform UPSERT: If record exists in dictionary -> update IsPresent; otherwise -> add new entity
        foreach (var item in model.Students)
        {
            if (existing.TryGetValue(item.StudentId, out var record))
            {
                record.IsPresent = item.IsPresent;                  // UPDATE
            }
            else
            {
                _context.AttendanceRecords.Add(new AttendanceRecord // INSERT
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
        catch (DbUpdateException)   // Safety catch if the unique composite index is violated concurrently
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