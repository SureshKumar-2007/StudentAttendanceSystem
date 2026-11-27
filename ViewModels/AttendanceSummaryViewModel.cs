namespace StudentAttendanceSystem.ViewModels;

/// <summary>
/// Data Transfer Object representing aggregate attendance statistics for a student or subject.
/// Computes live attendance percentages, badges, and academic standing status on the fly.
/// </summary>
public class AttendanceSummaryViewModel
{
    public int StudentId { get; set; }
    public string EnrollmentNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public int AttendedClasses { get; set; }
    public int TotalClasses { get; set; }

    /// <summary>
    /// Calculated percentage rounded to one decimal place. Returns 0 if no classes have occurred.
    /// </summary>
    public double Percentage => TotalClasses == 0
        ? 0
        : Math.Round(AttendedClasses * 100.0 / TotalClasses, 1);

    /// <summary>
    /// CSS class mapping:
    /// Green (.att-high): 75% and above (Examination eligible)
    /// Amber (.att-medium): 50% to below 75% (Shortage warning)
    /// Red (.att-low): below 50% (Critical attendance shortage)
    /// </summary>
    public string BadgeCssClass =>
        Percentage >= 75 ? "att-high" :
        Percentage >= 50 ? "att-medium" : "att-low";

    /// <summary>
    /// Number of missed / absent classes.
    /// </summary>
    public int MissedClasses => Math.Max(0, TotalClasses - AttendedClasses);

    /// <summary>
    /// Human-readable academic standing description.
    /// </summary>
    public string StatusText =>
        Percentage >= 75 ? "Good Standing" :
        Percentage >= 50 ? "Warning" : "Critical";
}