namespace StudentAttendanceSystem.ViewModels;

public class StudentAttendanceItem
{
    public int StudentId { get; set; }
    public string EnrollmentNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public bool IsPresent { get; set; } = true;
}

public class MarkAttendanceViewModel
{
    public int SubjectId { get; set; }
    public DateTime AttendanceDate { get; set; } = DateTime.Today;
    public List<StudentAttendanceItem> Students { get; set; } = new();
}