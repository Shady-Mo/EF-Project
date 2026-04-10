namespace EFProject.Services
{
    /// <summary>
    /// Centralized event system for notifying all panels about data changes
    /// </summary>
    public static class DataChangeNotifier
    {
        public static event EventHandler? InstructorsChanged;
        public static event EventHandler? DepartmentsChanged;
        public static event EventHandler? StudentsChanged;
        public static event EventHandler? CoursesChanged;
        public static event EventHandler? CourseSessionsChanged;
        public static event EventHandler? AttendancesChanged;

        public static void NotifyInstructorsChanged()
        {
            InstructorsChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void NotifyDepartmentsChanged()
        {
            DepartmentsChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void NotifyStudentsChanged()
        {
            StudentsChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void NotifyCoursesChanged()
        {
            CoursesChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void NotifyCourseSessionsChanged()
        {
            CourseSessionsChanged?.Invoke(null, EventArgs.Empty);
        }

        public static void NotifyAttendancesChanged()
        {
            AttendancesChanged?.Invoke(null, EventArgs.Empty);
        }
    }
}
