using EFProject.Models;
using EFProject.Services;

namespace EFProject
{
    public partial class AttendancePanel : UserControl
    {
        private readonly CourseSessionAttendanceService _attendanceService;
        private readonly CourseSessionService _courseSessionService;
        private readonly StudentService _studentService;
        private List<CourseSessionAttendance> _attendances = new();
        private bool _isDataLoaded = false;
        private SemaphoreSlim _loadingSemaphore = new SemaphoreSlim(1, 1);

        public AttendancePanel(CourseSessionAttendanceService attendanceService, CourseSessionService courseSessionService, StudentService studentService)
        {
            _attendanceService = attendanceService;
            _courseSessionService = courseSessionService;
            _studentService = studentService;
            InitializeComponent();
            VisibleChanged += AttendancePanel_VisibleChanged;

            DataChangeNotifier.CourseSessionsChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
            DataChangeNotifier.StudentsChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
            DataChangeNotifier.AttendancesChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
        }

        private async Task ReloadData()
        {
            if (_isDataLoaded)
            {
                await LoadData();
            }
        }

        private async void AttendancePanel_VisibleChanged(object? sender, EventArgs e)
        {
            if (Visible)
            {
                if (!_isDataLoaded)
                {
                    _isDataLoaded = true;
                }
                await LoadData();
            }
        }

        private void InitializeComponent()
        {
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 6 };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var lblCourseSession = new Label { Text = "Course Session:", AutoSize = true, Margin = new Padding(5) };
            var lblStudent = new Label { Text = "Student:", AutoSize = true, Margin = new Padding(5) };
            var lblGrade = new Label { Text = "Grade:", AutoSize = true, Margin = new Padding(5) };
            var lblNotes = new Label { Text = "Notes:", AutoSize = true, Margin = new Padding(5) };

            cboCourseSession = new ComboBox { Margin = new Padding(5), Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cboStudent = new ComboBox { Margin = new Padding(5), Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            txtGrade = new TextBox { Margin = new Padding(5), Dock = DockStyle.Fill };
            txtNotes = new TextBox { Margin = new Padding(5), Dock = DockStyle.Fill };

            var btnPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, Margin = new Padding(5), WrapContents = false, FlowDirection = FlowDirection.LeftToRight };
            btnAdd = new Button { Text = "Add", Width = 80, Height = 30, Margin = new Padding(5) };
            btnUpdate = new Button { Text = "Update", Width = 80, Height = 30, Margin = new Padding(5) };
            btnDelete = new Button { Text = "Delete", Width = 80, Height = 30, Margin = new Padding(5) };
            btnClear = new Button { Text = "Clear", Width = 80, Height = 30, Margin = new Padding(5) };

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            btnPanel.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear });

            dgvAttendance = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoGenerateColumns = false,
                Margin = new Padding(5, 12, 5, 5)
            };
            dgvAttendance.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", HeaderText = "ID", Width = 50 },
                new DataGridViewTextBoxColumn { Name = "CourseSessionTitle", DataPropertyName = "CourseSessionTitle", HeaderText = "Course Session", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "StudentName", DataPropertyName = "StudentName", HeaderText = "Student", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Grade", DataPropertyName = "Grade", HeaderText = "Grade", Width = 80 },
                new DataGridViewTextBoxColumn { Name = "Notes", DataPropertyName = "Notes", HeaderText = "Notes", Width = 200 }
            );
            dgvAttendance.CellClick += DgvAttendance_CellClick;

            panel.Controls.Add(lblCourseSession, 0, 0);
            panel.Controls.Add(cboCourseSession, 1, 0);
            panel.Controls.Add(lblStudent, 0, 1);
            panel.Controls.Add(cboStudent, 1, 1);
            panel.Controls.Add(lblGrade, 0, 2);
            panel.Controls.Add(txtGrade, 1, 2);
            panel.Controls.Add(lblNotes, 0, 3);
            panel.Controls.Add(txtNotes, 1, 3);
            panel.Controls.Add(btnPanel, 0, 4);
            panel.SetColumnSpan(btnPanel, 2);
            panel.Controls.Add(dgvAttendance, 0, 5);
            panel.SetColumnSpan(dgvAttendance, 2);

            Controls.Add(panel);
        }

        private async Task LoadData()
        {
            await _loadingSemaphore.WaitAsync();
            try
            {
                _attendances = await _attendanceService.GetAllAsync();
                await LoadCourseSessions();
                await LoadStudents();

                if (InvokeRequired)
                {
                    Invoke(RefreshGrid);
                }
                else
                {
                    RefreshGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}");
            }
            finally
            {
                _loadingSemaphore.Release();
            }
        }

        private async Task LoadCourseSessions()
        {
            try
            {
                var courseSessions = await _courseSessionService.GetAllAsync();
                var sessionList = new List<CourseSession> { new() { Id = 0, Title = "None" } }
                    .Concat(courseSessions).ToList();
                cboCourseSession.DataSource = new BindingSource(sessionList, null);
                cboCourseSession.DisplayMember = "Title";
                cboCourseSession.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading course sessions: {ex.Message}");
            }
        }

        private async Task LoadStudents()
        {
            try
            {
                var students = await _studentService.GetAllAsync();
                var studentList = new List<Student> { new() { ID = 0, FirstName = "None", LastName = "" } }
                    .Concat(students).ToList();
                cboStudent.DataSource = new BindingSource(studentList, null);
                cboStudent.DisplayMember = "FirstName";
                cboStudent.ValueMember = "ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading students: {ex.Message}");
            }
        }

        private void RefreshGrid()
        {
            dgvAttendance.DataSource = null;
            var displayData = _attendances.Select(a => new
            {
                a.Id,
                CourseSessionTitle = a.CourseSession?.Title ?? "Unassigned",
                StudentName = a.Student != null ? $"{a.Student.FirstName} {a.Student.LastName}" : "Unassigned",
                a.Grade,
                a.Notes
            }).ToList();
            dgvAttendance.DataSource = displayData;
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (cboCourseSession.SelectedValue as int? == 0 || cboStudent.SelectedValue as int? == 0)
            {
                MessageBox.Show("Please select both course session and student");
                return;
            }

            try
            {
                var attendance = new CourseSessionAttendance
                {
                    CourseSessionId = cboCourseSession.SelectedValue as int?,
                    StudentId = cboStudent.SelectedValue as int?,
                    Grade = txtGrade.Text,
                    Notes = txtNotes.Text
                };

                await _attendanceService.AddAsync(attendance);
                MessageBox.Show("Attendance added successfully");
                BtnClear_Click(null, EventArgs.Empty);
                await LoadData();
                DataChangeNotifier.NotifyAttendancesChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding attendance: {ex.Message}");
            }
        }

        private async void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (dgvAttendance.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an attendance record to update");
                return;
            }

            try
            {
                var selectedId = (int)dgvAttendance.SelectedRows[0].Cells["Id"].Value;
                var attendance = await _attendanceService.GetByIdAsync(selectedId);

                if (attendance != null)
                {
                    attendance.CourseSessionId = cboCourseSession.SelectedValue as int?;
                    attendance.StudentId = cboStudent.SelectedValue as int?;
                    attendance.Grade = txtGrade.Text;
                    attendance.Notes = txtNotes.Text;

                    await _attendanceService.UpdateAsync(attendance);
                    MessageBox.Show("Attendance updated successfully");
                    BtnClear_Click(null, EventArgs.Empty);
                    await LoadData();
                    DataChangeNotifier.NotifyAttendancesChanged();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating attendance: {ex.Message}");
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvAttendance.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an attendance record to delete");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this attendance record?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                var selectedId = (int)dgvAttendance.SelectedRows[0].Cells["Id"].Value;
                await _attendanceService.DeleteAsync(selectedId);
                MessageBox.Show("Attendance deleted successfully");

                var attendanceToRemove = _attendances.FirstOrDefault(a => a.Id == selectedId);
                if (attendanceToRemove != null)
                {
                    _attendances.Remove(attendanceToRemove);
                }

                RefreshGrid();
                BtnClear_Click(null, EventArgs.Empty);

                DataChangeNotifier.NotifyAttendancesChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting attendance: {ex.Message}");
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            cboCourseSession.SelectedIndex = 0;
            cboStudent.SelectedIndex = 0;
            txtGrade.Clear();
            txtNotes.Clear();
        }

        private void DgvAttendance_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvAttendance.Rows[e.RowIndex];
                var id = (int)row.Cells["Id"].Value;
                var attendance = _attendances.FirstOrDefault(a => a.Id == id);

                if (attendance != null)
                {
                    cboCourseSession.SelectedValue = attendance.CourseSessionId ?? 0;
                    cboStudent.SelectedValue = attendance.StudentId ?? 0;
                    txtGrade.Text = attendance.Grade;
                    txtNotes.Text = attendance.Notes;
                }
            }
        }

        private ComboBox cboCourseSession = null!;
        private ComboBox cboStudent = null!;
        private TextBox txtGrade = null!;
        private TextBox txtNotes = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private DataGridView dgvAttendance = null!;
    }
}
