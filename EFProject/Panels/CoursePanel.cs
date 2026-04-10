using EFProject.Models;
using EFProject.Services;

namespace EFProject
{
    public partial class CoursePanel : UserControl
    {
        private readonly CourseService _courseService;
        private readonly DepartmentService _departmentService;
        private readonly InstructorService _instructorService;
        private List<Course> _courses = new();
        private bool _isDataLoaded = false;
        private SemaphoreSlim _loadingSemaphore = new SemaphoreSlim(1, 1);

        public CoursePanel(CourseService courseService, DepartmentService departmentService, InstructorService instructorService)
        {
            _courseService = courseService;
            _departmentService = departmentService;
            _instructorService = instructorService;
            InitializeComponent();
            VisibleChanged += CoursePanel_VisibleChanged;

            DataChangeNotifier.DepartmentsChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
            DataChangeNotifier.InstructorsChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
            DataChangeNotifier.CoursesChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
        }

        private async Task ReloadData()
        {
            if (_isDataLoaded)
            {
                await LoadData();
            }
        }

        private async void CoursePanel_VisibleChanged(object? sender, EventArgs e)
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

            var lblName = new Label { Text = "Course Name:", AutoSize = true, Margin = new Padding(5) };
            var lblDuration = new Label { Text = "Duration (hours):", AutoSize = true, Margin = new Padding(5) };
            var lblDepartment = new Label { Text = "Department:", AutoSize = true, Margin = new Padding(5) };
            var lblInstructor = new Label { Text = "Instructor:", AutoSize = true, Margin = new Padding(5) };

            txtName = new TextBox { Margin = new Padding(5), Dock = DockStyle.Fill };
            txtDuration = new TextBox { Margin = new Padding(5), Dock = DockStyle.Fill };
            cboDepartment = new ComboBox { Margin = new Padding(5), Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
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

            dgvCourses = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoGenerateColumns = false,
                Margin = new Padding(5, 12, 5, 5)
            };
            dgvCourses.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "ID", DataPropertyName = "ID", HeaderText = "ID", Width = 50 },
                new DataGridViewTextBoxColumn { Name = "Name", DataPropertyName = "Name", HeaderText = "Course Name", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Duration", DataPropertyName = "Duration", HeaderText = "Duration", Width = 80 },
                new DataGridViewTextBoxColumn { Name = "DepartmentName", DataPropertyName = "DepartmentName", HeaderText = "Department", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "InstructorName", DataPropertyName = "InstructorName", HeaderText = "Instructor", Width = 120 }
            );
            dgvCourses.CellClick += DgvCourses_CellClick;

            panel.Controls.Add(lblName, 0, 0);
            panel.Controls.Add(txtName, 1, 0);
            panel.Controls.Add(lblDuration, 0, 1);
            panel.Controls.Add(txtDuration, 1, 1);
            panel.Controls.Add(lblDepartment, 0, 2);
            panel.Controls.Add(cboDepartment, 1, 2);
            panel.Controls.Add(lblInstructor, 0, 3);
            panel.Controls.Add(cboInstructor, 1, 3);
            panel.Controls.Add(btnPanel, 0, 4);
            panel.SetColumnSpan(btnPanel, 2);
            panel.Controls.Add(dgvCourses, 0, 5);
            panel.SetColumnSpan(dgvCourses, 2);

            Controls.Add(panel);
        }

        private async Task LoadData()
        {
            await _loadingSemaphore.WaitAsync();
            try
            {
                _courses = await _courseService.GetAllAsync();
                await LoadDepartments();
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

        private async Task LoadDepartments()
        {
            try
            {
                var departments = await _departmentService.GetAllAsync();
                var deptList = new List<Department> { new() { DepartmentID = 0, Name = "None" } }
                    .Concat(departments).ToList();
                cboDepartment.DataSource = new BindingSource(deptList, null);
                cboDepartment.DisplayMember = "Name";
                cboDepartment.ValueMember = "DepartmentID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading departments: {ex.Message}");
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
            dgvCourses.DataSource = null;
            var displayData = _courses.Select(c => new
            {
                c.ID,
                c.Name,
                c.Duration,
                DepartmentName = c.Department?.Name ?? "Unassigned",
                InstructorName = c.Instructor != null ? $"{c.Instructor.FirstName} {c.Instructor.LastName}" : "Unassigned"
            }).ToList();
            dgvCourses.DataSource = displayData;
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtDuration.Text))
            {
                MessageBox.Show("Please fill all required fields");
                return;
            }

            if (!int.TryParse(txtDuration.Text, out int duration))
            {
                MessageBox.Show("Please enter a valid duration");
                return;
            }

            try
            {
                var course = new Course
                {
                    Name = txtName.Text,
                    Duration = duration,
                    DepartmentID = cboDepartment.SelectedValue as int? == 0 ? null : cboDepartment.SelectedValue as int?,
                    InstructorID = cboInstructor.SelectedValue as int? == 0 ? null : cboInstructor.SelectedValue as int?
                };

                await _courseService.AddAsync(course);
                MessageBox.Show("Course added successfully");
                BtnClear_Click(null, EventArgs.Empty);
                await LoadData();
                DataChangeNotifier.NotifyCoursesChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding course: {ex.Message}");
            }
        }

        private async void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (dgvCourses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a course to update");
                return;
            }

            if (!int.TryParse(txtDuration.Text, out int duration))
            {
                MessageBox.Show("Please enter a valid duration");
                return;
            }

            try
            {
                var selectedId = (int)dgvCourses.SelectedRows[0].Cells["ID"].Value;
                var course = await _courseService.GetByIdAsync(selectedId);

                if (course != null)
                {
                    course.Name = txtName.Text;
                    course.Duration = duration;
                    course.DepartmentID = cboDepartment.SelectedValue as int? == 0 ? null : cboDepartment.SelectedValue as int?;
                    course.InstructorID = cboInstructor.SelectedValue as int? == 0 ? null : cboInstructor.SelectedValue as int?;

                    await _courseService.UpdateAsync(course);
                    MessageBox.Show("Course updated successfully");
                    BtnClear_Click(null, EventArgs.Empty);
                    await LoadData();
                    DataChangeNotifier.NotifyCoursesChanged();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating course: {ex.Message}");
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvCourses.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a course to delete");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this course?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                var selectedId = (int)dgvCourses.SelectedRows[0].Cells["ID"].Value;
                await _courseService.DeleteAsync(selectedId);
                MessageBox.Show("Course deleted successfully");

                var courseToRemove = _courses.FirstOrDefault(c => c.ID == selectedId);
                if (courseToRemove != null)
                {
                    _courses.Remove(courseToRemove);
                }

                RefreshGrid();
                BtnClear_Click(null, EventArgs.Empty);

                DataChangeNotifier.NotifyCoursesChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting course: {ex.Message}");
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            txtName.Clear();
            txtDuration.Clear();
            cboDepartment.SelectedIndex = 0;
            cboInstructor.SelectedIndex = 0;
        }

        private void DgvCourses_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvCourses.Rows[e.RowIndex];
                var id = (int)row.Cells["ID"].Value;
                var course = _courses.FirstOrDefault(c => c.ID == id);

                if (course != null)
                {
                    txtName.Text = course.Name;
                    txtDuration.Text = course.Duration.ToString();
                    cboDepartment.SelectedValue = course.DepartmentID ?? 0;
                    cboInstructor.SelectedValue = course.InstructorID ?? 0;
                }
            }
        }

        private TextBox txtName = null!;
        private TextBox txtDuration = null!;
        private ComboBox cboDepartment = null!;
        private ComboBox cboInstructor = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private DataGridView dgvCourses = null!;
    }
}
