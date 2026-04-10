namespace EFProject.Models
{
    public class CourseSessionAttendance
    {
        public int Id { get; set; }
        public int? CourseSessionId { get; set; }
        public int? StudentId { get; set; }
        public string Grade { get; set; } = string.Empty;
        public string Notes { get; set; } = string.Empty;

        public virtual CourseSession? CourseSession { get; set; }
        public virtual Student? Student { get; set; }
    }
}
