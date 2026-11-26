using System.ComponentModel.DataAnnotations;

namespace StudentAttendanceSystem.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }

        [Required(ErrorMessage = "Subject code is required")]
        [Display(Name = "Subject Code")]
        public string SubjectCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Subject name is required")]
        [Display(Name = "Subject Name")]
        public string SubjectName { get; set; } = string.Empty;

        public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
    }
}