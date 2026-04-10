using EFProject.Models;
using EFProject.Services;

namespace EFProject
{
    public partial class StudentPanel : UserControl
    {
        private readonly StudentService _studentService;
        private List<Student> _students = new();
        private bool _isDataLoaded = false;
        private SemaphoreSlim _loadingSemaphore = new SemaphoreSlim(1, 1);

        public StudentPanel(StudentService studentService)
        {
            _studentService = studentService;
            InitializeComponent();
            VisibleChanged += StudentPanel_VisibleChanged;

            DataChangeNotifier.StudentsChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
        }

        private async Task ReloadData()
        {
            if (_isDataLoaded)
            {
                await LoadData();
            }
        }

        private async void StudentPanel_VisibleChanged(object? sender, EventArgs e)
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
            var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 5 };
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var lblFirstName = new Label { Text = "First Name:", AutoSize = true, Margin = new Padding(5) };
            var lblLastName = new Label { Text = "Last Name:", AutoSize = true, Margin = new Padding(5) };
            var lblPhone = new Label { Text = "Phone:", AutoSize = true, Margin = new Padding(5) };

            txtFirstName = new TextBox { Margin = new Padding(5), Dock = DockStyle.Fill };
            txtLastName = new TextBox { Margin = new Padding(5), Dock = DockStyle.Fill };
            txtPhone = new TextBox { Margin = new Padding(5), Dock = DockStyle.Fill };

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

            dgvStudents = new DataGridView {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoGenerateColumns = false,
                Margin = new Padding(5, 12, 5, 5)
            };
            dgvStudents.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "ID", DataPropertyName = "ID", HeaderText = "ID", Width = 50 },
                new DataGridViewTextBoxColumn { Name = "FirstName", DataPropertyName = "FirstName", HeaderText = "First Name", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "LastName", DataPropertyName = "LastName", HeaderText = "Last Name", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Phone", DataPropertyName = "Phone", HeaderText = "Phone", Width = 150 }
            );
            dgvStudents.CellClick += DgvStudents_CellClick;

            panel.Controls.Add(lblFirstName, 0, 0);
            panel.Controls.Add(txtFirstName, 1, 0);
            panel.Controls.Add(lblLastName, 0, 1);
            panel.Controls.Add(txtLastName, 1, 1);
            panel.Controls.Add(lblPhone, 0, 2);
            panel.Controls.Add(txtPhone, 1, 2);
            panel.Controls.Add(btnPanel, 0, 3);
            panel.SetColumnSpan(btnPanel, 2);
            panel.Controls.Add(dgvStudents, 0, 4);
            panel.SetColumnSpan(dgvStudents, 2);

            Controls.Add(panel);
        }

        private async Task LoadData()
        {
            await _loadingSemaphore.WaitAsync();
            try
            {
                _students = await _studentService.GetAllAsync();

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

        private void RefreshGrid()
        {
            dgvStudents.DataSource = _students.ToList();
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please fill all required fields");
                return;
            }

            try
            {
                var student = new Student
                {
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    Phone = txtPhone.Text
                };

                await _studentService.AddAsync(student);
                MessageBox.Show("Student added successfully");
                BtnClear_Click(null, EventArgs.Empty);
                LoadData();
                DataChangeNotifier.NotifyStudentsChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding student: {ex.Message}");
            }
        }

        private async void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to update");
                return;
            }

            try
            {
                var selectedId = (int)dgvStudents.SelectedRows[0].Cells["ID"].Value;
                var student = await _studentService.GetByIdAsync(selectedId);

                if (student != null)
                {
                    student.FirstName = txtFirstName.Text;
                    student.LastName = txtLastName.Text;
                    student.Phone = txtPhone.Text;

                    await _studentService.UpdateAsync(student);
                    MessageBox.Show("Student updated successfully");
                    BtnClear_Click(null, EventArgs.Empty);
                    LoadData();
                    DataChangeNotifier.NotifyStudentsChanged();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating student: {ex.Message}");
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to delete");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this student?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                var selectedId = (int)dgvStudents.SelectedRows[0].Cells["ID"].Value;
                await _studentService.DeleteAsync(selectedId);
                MessageBox.Show("Student deleted successfully");

                var studentToRemove = _students.FirstOrDefault(s => s.ID == selectedId);
                if (studentToRemove != null)
                {
                    _students.Remove(studentToRemove);
                }

                RefreshGrid();
                BtnClear_Click(null, EventArgs.Empty);

                DataChangeNotifier.NotifyStudentsChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting student: {ex.Message}");
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
        }

        private void DgvStudents_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvStudents.Rows[e.RowIndex];
                var id = (int)row.Cells["ID"].Value;
                var student = _students.FirstOrDefault(s => s.ID == id);

                if (student != null)
                {
                    txtFirstName.Text = student.FirstName;
                    txtLastName.Text = student.LastName;
                    txtPhone.Text = student.Phone;
                }
            }
        }

        private TextBox txtFirstName = null!;
        private TextBox txtLastName = null!;
        private TextBox txtPhone = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private DataGridView dgvStudents = null!;
    }
}
