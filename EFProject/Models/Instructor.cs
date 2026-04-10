namespace EFProject.Models
{
    public class Instructor
    {
        public int ID { get; set; }
        public int? DepartmentID { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        public virtual Department? Department { get; set; }
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
        public virtual ICollection<CourseSession> CourseSessions { get; set; } = new List<CourseSession>();
        public virtual ICollection<Department> ManagedDepartments { get; set; } = new List<Department>();
    }
}
