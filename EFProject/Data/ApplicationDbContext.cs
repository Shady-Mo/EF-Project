using Microsoft.EntityFrameworkCore;
using EFProject.Models;

namespace EFProject.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseSession> CourseSessions { get; set; }
        public DbSet<CourseSessionAttendance> CourseSessionAttendances { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "data source=.; initial catalog=EFProjectDb; trust server certificate=true; integrated security=true; Connection Timeout=30; Max Pool Size=100;",
                options => options.CommandTimeout(30));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Department>()
                .HasOne(d => d.Manager)
                .WithMany(i => i.ManagedDepartments)
                .HasForeignKey(d => d.ManagerID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Instructor>()
                .HasOne(i => i.Department)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.DepartmentID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Course>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Courses)
                .HasForeignKey(c => c.DepartmentID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Course>()
                .HasOne(c => c.Instructor)
                .WithMany(i => i.Courses)
                .HasForeignKey(c => c.InstructorID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<CourseSession>()
                .HasOne(cs => cs.Course)
                .WithMany(c => c.CourseSessions)
                .HasForeignKey(cs => cs.CourseID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<CourseSession>()
                .HasOne(cs => cs.Instructor)
                .WithMany(i => i.CourseSessions)
                .HasForeignKey(cs => cs.InstructorID)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<CourseSessionAttendance>()
                .HasOne(csa => csa.CourseSession)
                .WithMany(cs => cs.Attendances)
                .HasForeignKey(csa => csa.CourseSessionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CourseSessionAttendance>()
                .HasOne(csa => csa.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(csa => csa.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Course>()
                .HasMany(c => c.Students)
                .WithMany(s => s.Courses)
                .UsingEntity<Dictionary<string, object>>(
                    "CourseStudent",
                    r => r.HasOne<Student>().WithMany().HasForeignKey("StudentID").OnDelete(DeleteBehavior.Cascade),
                    l => l.HasOne<Course>().WithMany().HasForeignKey("CourseID").OnDelete(DeleteBehavior.Cascade));
        }
    }
}
