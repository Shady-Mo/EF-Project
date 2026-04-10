namespace EFProject.Models
{
    public class Course
    {
        public int ID { get; set; }
        public int? DepartmentID { get; set; }
        public int? InstructorID { get; set; }
        public int Duration { get; set; }
        public string Name { get; set; } = string.Empty;

        public virtual Department? Department { get; set; }
        public virtual Instructor? Instructor { get; set; }
        public virtual ICollection<CourseSession> CourseSessions { get; set; } = new List<CourseSession>();
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
