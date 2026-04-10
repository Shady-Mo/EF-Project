using EFProject.Models;
using EFProject.Services;

namespace EFProject
{
    public partial class InstructorPanel : UserControl
    {
        private readonly InstructorService _instructorService;
        private readonly DepartmentService _departmentService;
        private List<Instructor> _instructors = new();
        private bool _isDataLoaded = false;
        private SemaphoreSlim _loadingSemaphore = new SemaphoreSlim(1, 1);

        public InstructorPanel(InstructorService instructorService, DepartmentService departmentService)
        {
            _instructorService = instructorService;
            _departmentService = departmentService;
            InitializeComponent();
            VisibleChanged += InstructorPanel_VisibleChanged;

            DataChangeNotifier.DepartmentsChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
            DataChangeNotifier.InstructorsChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
        }

        private async Task ReloadData()
        {
            if (_isDataLoaded)
            {
                await LoadData();
            }
        }

        private async void InstructorPanel_VisibleChanged(object? sender, EventArgs e)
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

            var lblFirstName = new Label { Text = "First Name:", AutoSize = true, Margin = new Padding(5) };
            var lblLastName = new Label { Text = "Last Name:", AutoSize = true, Margin = new Padding(5) };
            var lblPhone = new Label { Text = "Phone:", AutoSize = true, Margin = new Padding(5) };
            var lblDepartment = new Label { Text = "Department:", AutoSize = true, Margin = new Padding(5) };

            txtFirstName = new TextBox { Margin = new Padding(5), Dock = DockStyle.Fill };
            txtLastName = new TextBox { Margin = new Padding(5), Dock = DockStyle.Fill };
            txtPhone = new TextBox { Margin = new Padding(5), Dock = DockStyle.Fill };
            cboDepartment = new ComboBox { Margin = new Padding(5), Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };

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

            dgvInstructors = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoGenerateColumns = false,
                Margin = new Padding(5, 15, 5, 5)
            };
            dgvInstructors.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "ID", DataPropertyName = "ID", HeaderText = "ID", Width = 50 },
                new DataGridViewTextBoxColumn { Name = "FirstName", DataPropertyName = "FirstName", HeaderText = "First Name", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "LastName", DataPropertyName = "LastName", HeaderText = "Last Name", Width = 100 },
                new DataGridViewTextBoxColumn { Name = "Phone", DataPropertyName = "Phone", HeaderText = "Phone", Width = 120 },
                new DataGridViewTextBoxColumn { Name = "DepartmentName", DataPropertyName = "DepartmentName", HeaderText = "Department", Width = 150 }
            );
            dgvInstructors.CellClick += DgvInstructors_CellClick;

            panel.Controls.Add(lblFirstName, 0, 0);
            panel.Controls.Add(txtFirstName, 1, 0);
            panel.Controls.Add(lblLastName, 0, 1);
            panel.Controls.Add(txtLastName, 1, 1);
            panel.Controls.Add(lblPhone, 0, 2);
            panel.Controls.Add(txtPhone, 1, 2);
            panel.Controls.Add(lblDepartment, 0, 3);
            panel.Controls.Add(cboDepartment, 1, 3);
            panel.Controls.Add(btnPanel, 0, 4);
            panel.SetColumnSpan(btnPanel, 2);
            panel.Controls.Add(dgvInstructors, 0, 5);
            panel.SetColumnSpan(dgvInstructors, 2);

            Controls.Add(panel);
        }

        private async Task LoadData()
        {
            await _loadingSemaphore.WaitAsync();
            try
            {
                _instructors = await _instructorService.GetAllAsync();
                await LoadDepartments();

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
                cboDepartment.DataSource = new BindingSource(departments, null);
                cboDepartment.DisplayMember = "Name";
                cboDepartment.ValueMember = "DepartmentID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading departments: {ex.Message}");
            }
        }

        private void RefreshGrid()
        {
            dgvInstructors.DataSource = null;
            var displayData = _instructors.Select(i => new
            {
                i.ID,
                i.FirstName,
                i.LastName,
                i.Phone,
                DepartmentName = i.Department?.Name ?? "Unassigned"
            }).ToList();
            dgvInstructors.DataSource = displayData;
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
                var instructor = new Instructor
                {
                    FirstName = txtFirstName.Text,
                    LastName = txtLastName.Text,
                    Phone = txtPhone.Text,
                    DepartmentID = cboDepartment.SelectedValue as int?
                };

                await _instructorService.AddAsync(instructor);
                MessageBox.Show("Instructor added successfully");
                BtnClear_Click(null, EventArgs.Empty);
                await LoadData();
                DataChangeNotifier.NotifyInstructorsChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding instructor: {ex.Message}");
            }
        }

        private async void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (dgvInstructors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an instructor to update");
                return;
            }

            try
            {
                var selectedId = (int)dgvInstructors.SelectedRows[0].Cells["ID"].Value;
                var instructor = await _instructorService.GetByIdAsync(selectedId);

                if (instructor != null)
                {
                    instructor.FirstName = txtFirstName.Text;
                    instructor.LastName = txtLastName.Text;
                    instructor.Phone = txtPhone.Text;
                    instructor.DepartmentID = cboDepartment.SelectedValue as int?;

                    await _instructorService.UpdateAsync(instructor);
                    MessageBox.Show("Instructor updated successfully");
                    BtnClear_Click(null, EventArgs.Empty);
                    await LoadData();
                    DataChangeNotifier.NotifyInstructorsChanged();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating instructor: {ex.Message}");
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvInstructors.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an instructor to delete");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this instructor?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                var selectedId = (int)dgvInstructors.SelectedRows[0].Cells["ID"].Value;
                await _instructorService.DeleteAsync(selectedId);
                MessageBox.Show("Instructor deleted successfully");

                var instructorToRemove = _instructors.FirstOrDefault(i => i.ID == selectedId);
                if (instructorToRemove != null)
                {
                    _instructors.Remove(instructorToRemove);
                }

                RefreshGrid();
                BtnClear_Click(null, EventArgs.Empty);

                DataChangeNotifier.NotifyInstructorsChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting instructor: {ex.Message}");
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            cboDepartment.SelectedIndex = 0;
        }

        private void DgvInstructors_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvInstructors.Rows[e.RowIndex];
                var id = (int)row.Cells["ID"].Value;
                var instructor = _instructors.FirstOrDefault(i => i.ID == id);

                if (instructor != null)
                {
                    txtFirstName.Text = instructor.FirstName;
                    txtLastName.Text = instructor.LastName;
                    txtPhone.Text = instructor.Phone;
                    cboDepartment.SelectedValue = instructor.DepartmentID ?? -1;
                }
            }
        }

        private TextBox txtFirstName = null!;
        private TextBox txtLastName = null!;
        private TextBox txtPhone = null!;
        private ComboBox cboDepartment = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private DataGridView dgvInstructors = null!;
    }
}
