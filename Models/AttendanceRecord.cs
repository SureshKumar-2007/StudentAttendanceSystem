using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentAttendanceSystem.Models
{
    /// <summary>
    /// Represents an individual attendance record for a student in a specific subject on a specific date.
    /// A unique composite index on (StudentId, SubjectId, AttendanceDate) is enforced in ApplicationDbContext.
    /// </summary>
    public class AttendanceRecord
    {
        [Key]
        public int AttendanceId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int SubjectId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Date")]
        public DateTime AttendanceDate { get; set; } = DateTime.Today;

        [Display(Name = "Present")]
        public bool IsPresent { get; set; }

        // Navigation properties
        [ForeignKey(nameof(StudentId))]
        public Student? Student { get; set; }

        [ForeignKey(nameof(SubjectId))]
        public Subject? Subject { get; set; }
    }
}