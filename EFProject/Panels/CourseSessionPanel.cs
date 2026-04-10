using EFProject.Models;
using EFProject.Services;

namespace EFProject
{
    public partial class CourseSessionPanel : UserControl
    {
        private readonly CourseSessionService _courseSessionService;
        private readonly CourseService _courseService;
        private readonly InstructorService _instructorService;
        private List<CourseSession> _courseSessions = new();
        private bool _isDataLoaded = false;
        private SemaphoreSlim _loadingSemaphore = new SemaphoreSlim(1, 1);

        public CourseSessionPanel(CourseSessionService courseSessionService, CourseService courseService, InstructorService instructorService)
        {
            _courseSessionService = courseSessionService;
            _courseService = courseService;
            _instructorService = instructorService;
            InitializeComponent();
            VisibleChanged += CourseSessionPanel_VisibleChanged;

            DataChangeNotifier.CoursesChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
            DataChangeNotifier.InstructorsChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
            DataChangeNotifier.CourseSessionsChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
        }

        private async Task ReloadData()
        {
            if (_isDataLoaded)
            {
                await LoadData();
            }
        }

        private async void CourseSessionPanel_VisibleChanged(object? sender, EventArgs e)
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

            var lblTitle = new Label { Text = "Title:", AutoSize = true, Margin = new Padding(5) };
            var lblDate = new Label { Text = "Date:", AutoSize = true, Margin = new Padding(5) };
            var lblCourse = new Label { Text = "Course:", AutoSize = true, Margin = new Padding(5) };
            var lblInstructor = new Label { Text = "Instructor:", AutoSize = true, Margin = new Padding(5) };

            txtTitle = new TextBox { Margin = new Padding(5), Dock = DockStyle.Fill };
            dtpDate = new DateTimePicker { Margin = new Padding(5), Dock = DockStyle.Fill };
            cboCourse = new ComboBox { Margin = new Padding(5), Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            cboInstructor = new ComboBox { Margin = new Padding(5), Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };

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

            dgvCourseSessions = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoGenerateColumns = false,
                Margin = new Padding(5, 12, 5, 5)
            };
            dgvCourseSessions.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", HeaderText = "ID", Width = 50 },
                new DataGridViewTextBoxColumn { Name = "Title", DataPropertyName = "Title", HeaderText = "Title", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Date", DataPropertyName = "Date", HeaderText = "Date", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "CourseName", DataPropertyName = "CourseName", HeaderText = "Course", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "InstructorName", DataPropertyName = "InstructorName", HeaderText = "Instructor", Width = 120 }
            );
            dgvCourseSessions.CellClick += DgvCourseSessions_CellClick;

            panel.Controls.Add(lblTitle, 0, 0);
            panel.Controls.Add(txtTitle, 1, 0);
            panel.Controls.Add(lblDate, 0, 1);
            panel.Controls.Add(dtpDate, 1, 1);
            panel.Controls.Add(lblCourse, 0, 2);
            panel.Controls.Add(cboCourse, 1, 2);
            panel.Controls.Add(lblInstructor, 0, 3);
            panel.Controls.Add(cboInstructor, 1, 3);
            panel.Controls.Add(btnPanel, 0, 4);
            panel.SetColumnSpan(btnPanel, 2);
            panel.Controls.Add(dgvCourseSessions, 0, 5);
            panel.SetColumnSpan(dgvCourseSessions, 2);

            Controls.Add(panel);
        }

        private async Task LoadData()
        {
            await _loadingSemaphore.WaitAsync();
            try
            {
                _courseSessions = await _courseSessionService.GetAllAsync();
                await LoadCourses();
                await LoadInstructors();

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

        private async Task LoadCourses()
        {
            try
            {
                var courses = await _courseService.GetAllAsync();
                var courseList = new List<Course> { new() { ID = 0, Name = "None" } }
                    .Concat(courses).ToList();
                cboCourse.DataSource = new BindingSource(courseList, null);
                cboCourse.DisplayMember = "Name";
                cboCourse.ValueMember = "ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading courses: {ex.Message}");
            }
        }

        private async Task LoadInstructors()
        {
            try
            {
                var instructors = await _instructorService.GetAllAsync();
                var instrList = new List<Instructor> { new() { ID = 0, FirstName = "None", LastName = "" } }
                    .Concat(instructors).ToList();
                cboInstructor.DataSource = new BindingSource(instrList, null);
                cboInstructor.DisplayMember = "FirstName";
                cboInstructor.ValueMember = "ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading instructors: {ex.Message}");
            }
        }

        private void RefreshGrid()
        {
            dgvCourseSessions.DataSource = null;
            var displayData = _courseSessions.Select(cs => new
            {
                cs.Id,
                cs.Title,
                Date = cs.Date.ToString("yyyy-MM-dd"),
                CourseName = cs.Course?.Name ?? "Unassigned",
                InstructorName = cs.Instructor != null ? $"{cs.Instructor.FirstName} {cs.Instructor.LastName}" : "Unassigned"
            }).ToList();
            dgvCourseSessions.DataSource = displayData;
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Please fill all required fields");
                return;
            }

            try
            {
                var courseSession = new CourseSession
                {
                    Title = txtTitle.Text,
                    Date = dtpDate.Value,
                    CourseID = cboCourse.SelectedValue as int? == 0 ? null : cboCourse.SelectedValue as int?,
                    InstructorID = cboInstructor.SelectedValue as int? == 0 ? null : cboInstructor.SelectedValue as int?
                };

                await _courseSessionService.AddAsync(courseSession);
                MessageBox.Show("Course Session added successfully");
                BtnClear_Click(null, EventArgs.Empty);
                await LoadData();
                DataChangeNotifier.NotifyCourseSessionsChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding course session: {ex.Message}");
            }
        }

        private async void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (dgvCourseSessions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a course session to update");
                return;
            }

            try
            {
                var selectedId = (int)dgvCourseSessions.SelectedRows[0].Cells["Id"].Value;
                var courseSession = await _courseSessionService.GetByIdAsync(selectedId);

                if (courseSession != null)
                {
                    courseSession.Title = txtTitle.Text;
                    courseSession.Date = dtpDate.Value;
                    courseSession.CourseID = cboCourse.SelectedValue as int? == 0 ? null : cboCourse.SelectedValue as int?;
                    courseSession.InstructorID = cboInstructor.SelectedValue as int? == 0 ? null : cboInstructor.SelectedValue as int?;

                    await _courseSessionService.UpdateAsync(courseSession);
                    MessageBox.Show("Course Session updated successfully");
                    BtnClear_Click(null, EventArgs.Empty);
                    await LoadData();
                    DataChangeNotifier.NotifyCourseSessionsChanged();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating course session: {ex.Message}");
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvCourseSessions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a course session to delete");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this course session?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                var selectedId = (int)dgvCourseSessions.SelectedRows[0].Cells["Id"].Value;
                await _courseSessionService.DeleteAsync(selectedId);
                MessageBox.Show("Course Session deleted successfully");

                var courseSessionToRemove = _courseSessions.FirstOrDefault(cs => cs.Id == selectedId);
                if (courseSessionToRemove != null)
                {
                    _courseSessions.Remove(courseSessionToRemove);
                }

                RefreshGrid();
                BtnClear_Click(null, EventArgs.Empty);

                DataChangeNotifier.NotifyCourseSessionsChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting course session: {ex.Message}");
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            txtTitle.Clear();
            dtpDate.Value = DateTime.Now;
            cboCourse.SelectedIndex = 0;
            cboInstructor.SelectedIndex = 0;
        }

        private void DgvCourseSessions_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvCourseSessions.Rows[e.RowIndex];
                var id = (int)row.Cells["Id"].Value;
                var courseSession = _courseSessions.FirstOrDefault(cs => cs.Id == id);

                if (courseSession != null)
                {
                    txtTitle.Text = courseSession.Title;
                    dtpDate.Value = courseSession.Date;
                    cboCourse.SelectedValue = courseSession.CourseID ?? 0;
                    cboInstructor.SelectedValue = courseSession.InstructorID ?? 0;
                }
            }
        }

        private TextBox txtTitle = null!;
        private DateTimePicker dtpDate = null!;
        private ComboBox cboCourse = null!;
        private ComboBox cboInstructor = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private DataGridView dgvCourseSessions = null!;
    }
}
