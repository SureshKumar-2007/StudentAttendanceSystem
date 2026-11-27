using Microsoft.EntityFrameworkCore;
using StudentAttendanceSystem.Models;

namespace StudentAttendanceSystem.Data
{
    /// <summary>
    /// Central EF Core Database Context managing Students, Subjects, and AttendanceRecords.
    /// Configures table schemas, composite unique constraints, and seed data.
    /// </summary>
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // UNIQUE COMPOSITE INDEX: Prevents duplicate attendance records for the same student, subject, and date.
            // Guarantees database-level consistency alongside the controller upsert logic.
            modelBuilder.Entity<AttendanceRecord>()
                .HasIndex(a => new { a.StudentId, a.SubjectId, a.AttendanceDate })
                .IsUnique();

            // Initial seed data for demo students
            modelBuilder.Entity<Student>().HasData(
                new Student { StudentId = 1, EnrollmentNo = "92400103438", FullName = "Amit Kumar", ClassName = "5EC3" },
                new Student { StudentId = 2, EnrollmentNo = "92400103229", FullName = "Suresh Kumar", ClassName = "5EC3" },
                new Student { StudentId = 3, EnrollmentNo = "92400103007", FullName = "Nirbhay Mishra", ClassName = "5EC3" }
            );

            // Initial seed data for curriculum subjects
            modelBuilder.Entity<Subject>().HasData(
                new Subject { SubjectId = 1, SubjectCode = "01CE1503", SubjectName = "DAA" },
                new Subject { SubjectId = 2, SubjectCode = "01CE1523", SubjectName = ".NET" },
                new Subject { SubjectId = 3, SubjectCode = "01CE0526", SubjectName = "OST" },
                new Subject { SubjectId = 4, SubjectCode = "01CE0514", SubjectName = "CCE" },
                new Subject { SubjectId = 5, SubjectCode = "01CE0509", SubjectName = "FM" },
                new Subject { SubjectId = 6, SubjectCode = "01CE0525", SubjectName = "AI" }
            );
        }
    }
}