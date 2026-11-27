namespace StudentAttendanceSystem.ViewModels;

/// <summary>
/// Represents a single student row on the Mark Attendance sheet with an editable IsPresent checkbox.
/// </summary>
public class StudentAttendanceItem
{
    public int StudentId { get; set; }
    public string EnrollmentNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsPresent { get; set; } = true;
}

/// <summary>
/// ViewModel binding the daily attendance sheet for a selected subject and date.
/// </summary>
public class MarkAttendanceViewModel
{
    public int SubjectId { get; set; }
    public DateTime AttendanceDate { get; set; } = DateTime.Today;
    public List<StudentAttendanceItem> Students { get; set; } = new();
}