namespace EFProject.Models
{
    public class CourseSession
    {
        public int Id { get; set; }
        public int? CourseID { get; set; }
        public int? InstructorID { get; set; }
        public DateTime Date { get; set; }
        public string Title { get; set; } = string.Empty;

        public virtual Course? Course { get; set; }
        public virtual Instructor? Instructor { get; set; }
        public virtual ICollection<CourseSessionAttendance> Attendances { get; set; } = new List<CourseSessionAttendance>();
    }
}
