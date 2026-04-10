using EFProject.Data;
using EFProject.Models;
using EFProject.Services;

namespace EFProject
{
    public partial class MainForm : Form
    {
        private readonly ApplicationDbContext _context;
        private readonly InstructorService _instructorService;
        private readonly DepartmentService _departmentService;
        private readonly StudentService _studentService;
        private readonly CourseService _courseService;
        private readonly CourseSessionService _courseSessionService;
        private readonly CourseSessionAttendanceService _attendanceService;

        private InstructorPanel? _instructorPanel;
        private DepartmentPanel? _departmentPanel;
        private StudentPanel? _studentPanel;
        private CoursePanel? _coursePanel;
        private CourseSessionPanel? _courseSessionPanel;
        private AttendancePanel? _attendancePanel;

        public MainForm()
        {
            InitializeComponent();
            _context = new ApplicationDbContext();
            _instructorService = new InstructorService(_context);
            _departmentService = new DepartmentService(_context);
            _studentService = new StudentService(_context);
            _courseService = new CourseService(_context);
            _courseSessionService = new CourseSessionService(_context);
            _attendanceService = new CourseSessionAttendanceService(_context);

            InitializeTabs();
        }

        private void InitializeTabs()
        {
            _instructorPanel = new InstructorPanel(_instructorService, _departmentService);
            instructorTab.Controls.Add(_instructorPanel);
            _instructorPanel.Dock = DockStyle.Fill;

            _departmentPanel = new DepartmentPanel(_departmentService, _instructorService);
            departmentTab.Controls.Add(_departmentPanel);
            _departmentPanel.Dock = DockStyle.Fill;

            _studentPanel = new StudentPanel(_studentService);
            studentTab.Controls.Add(_studentPanel);
            _studentPanel.Dock = DockStyle.Fill;

            _coursePanel = new CoursePanel(_courseService, _departmentService, _instructorService);
            courseTab.Controls.Add(_coursePanel);
            _coursePanel.Dock = DockStyle.Fill;

            _courseSessionPanel = new CourseSessionPanel(_courseSessionService, _courseService, _instructorService);
            courseSessionTab.Controls.Add(_courseSessionPanel);
            _courseSessionPanel.Dock = DockStyle.Fill;

            _attendancePanel = new AttendancePanel(_attendanceService, _courseSessionService, _studentService);
            attendanceTab.Controls.Add(_attendancePanel);
            _attendancePanel.Dock = DockStyle.Fill;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _context?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
