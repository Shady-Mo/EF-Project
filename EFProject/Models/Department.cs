namespace EFProject.Models
{
    public class Department
    {
        public int DepartmentID { get; set; }
        public int? ManagerID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;

        public virtual Instructor? Manager { get; set; }
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
        public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
    }
}
