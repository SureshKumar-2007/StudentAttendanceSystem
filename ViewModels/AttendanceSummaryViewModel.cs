namespace StudentAttendanceSystem.ViewModels;

public class AttendanceSummaryViewModel
{
    public int StudentId { get; set; }
    public string EnrollmentNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public int AttendedClasses { get; set; }
    public int TotalClasses { get; set; }

    public double Percentage => TotalClasses == 0
        ? 0
        : Math.Round(AttendedClasses * 100.0 / TotalClasses, 1);

    // green: 75% and above, amber: 50% to below 75%, red: below 50%
    public string BadgeCssClass =>
        Percentage >= 75 ? "att-high" :
        Percentage >= 50 ? "att-medium" : "att-low";
}