namespace EFProject.Models
{
    public class Student
    {
        public int ID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public virtual ICollection<CourseSessionAttendance> Attendances { get; set; } = new List<CourseSessionAttendance>();
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
