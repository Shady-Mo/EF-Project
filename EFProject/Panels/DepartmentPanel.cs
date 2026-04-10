using EFProject.Models;
using EFProject.Services;

namespace EFProject
{
    public partial class DepartmentPanel : UserControl
    {
        private readonly DepartmentService _departmentService;
        private readonly InstructorService _instructorService;
        private List<Department> _departments = new();
        private bool _isDataLoaded = false;
        private SemaphoreSlim _loadingSemaphore = new SemaphoreSlim(1, 1);

        public DepartmentPanel(DepartmentService departmentService, InstructorService instructorService)
        {
            _departmentService = departmentService;
            _instructorService = instructorService;
            InitializeComponent();
            VisibleChanged += DepartmentPanel_VisibleChanged;

            DataChangeNotifier.InstructorsChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
            DataChangeNotifier.DepartmentsChanged += async (s, e) => { if (_isDataLoaded) await ReloadData(); };
        }

        private async Task ReloadData()
        {
            if (_isDataLoaded)
            {
                await LoadData();
            }
        }

        private async void DepartmentPanel_VisibleChanged(object? sender, EventArgs e)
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
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var lblName = new Label { Text = "Name:", AutoSize = true, Margin = new Padding(5) };
            var lblLocation = new Label { Text = "Location:", AutoSize = true, Margin = new Padding(5) };
            var lblManager = new Label { Text = "Manager:", AutoSize = true, Margin = new Padding(5) };

            txtName = new TextBox { Margin = new Padding(5), Dock = DockStyle.Fill };
            txtLocation = new TextBox { Margin = new Padding(5), Dock = DockStyle.Fill };
            cboManager = new ComboBox { Margin = new Padding(5), Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };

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

            dgvDepartments = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoGenerateColumns = false,
                Margin = new Padding(5, 12, 5, 5)
            };
            dgvDepartments.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "DepartmentID", DataPropertyName = "DepartmentID", HeaderText = "ID", Width = 50 },
                new DataGridViewTextBoxColumn { Name = "Name", DataPropertyName = "Name", HeaderText = "Name", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Location", DataPropertyName = "Location", HeaderText = "Location", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "ManagerName", DataPropertyName = "ManagerName", HeaderText = "Manager", Width = 150 }
            );
            dgvDepartments.CellClick += DgvDepartments_CellClick;

            panel.Controls.Add(lblName, 0, 0);
            panel.Controls.Add(txtName, 1, 0);
            panel.Controls.Add(lblLocation, 0, 1);
            panel.Controls.Add(txtLocation, 1, 1);
            panel.Controls.Add(lblManager, 0, 2);
            panel.Controls.Add(cboManager, 1, 2);
            panel.Controls.Add(btnPanel, 0, 3);
            panel.SetColumnSpan(btnPanel, 2);
            panel.Controls.Add(dgvDepartments, 0, 4);
            panel.SetColumnSpan(dgvDepartments, 2);

            Controls.Add(panel);
        }

        private async Task LoadData()
        {
            await _loadingSemaphore.WaitAsync();
            try
            {
                _departments = await _departmentService.GetAllAsync();
                await LoadManagers();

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

        private async Task LoadManagers()
        {
            try
            {
                var instructors = await _instructorService.GetAllAsync();
                var managerList = new List<Instructor> { new() { ID = 0, FirstName = "None", LastName = "" } }
                    .Concat(instructors).ToList();
                cboManager.DataSource = new BindingSource(managerList, null);
                cboManager.DisplayMember = "FirstName";
                cboManager.ValueMember = "ID";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading managers: {ex.Message}");
            }
        }

        private void RefreshGrid()
        {
            dgvDepartments.DataSource = null;
            var displayData = _departments.Select(d => new
            {
                d.DepartmentID,
                d.Name,
                d.Location,
                ManagerName = d.Manager != null ? $"{d.Manager.FirstName} {d.Manager.LastName}" : "Unassigned"
            }).ToList();
            dgvDepartments.DataSource = displayData;
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please fill all required fields");
                return;
            }

            try
            {
                var managerID = cboManager.SelectedValue as int?;
                var department = new Department
                {
                    Name = txtName.Text,
                    Location = txtLocation.Text,
                    ManagerID = managerID == 0 ? null : managerID
                };

                await _departmentService.AddAsync(department);
                MessageBox.Show("Department added successfully");
                BtnClear_Click(null, EventArgs.Empty);
                await LoadData();
                DataChangeNotifier.NotifyDepartmentsChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding department: {ex.Message}");
            }
        }

        private async void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (dgvDepartments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a department to update");
                return;
            }

            try
            {
                var selectedId = (int)dgvDepartments.SelectedRows[0].Cells["DepartmentID"].Value;
                var department = await _departmentService.GetByIdAsync(selectedId);

                if (department != null)
                {
                    department.Name = txtName.Text;
                    department.Location = txtLocation.Text;
                    var managerID = cboManager.SelectedValue as int?;
                    department.ManagerID = managerID == 0 ? null : managerID;

                    await _departmentService.UpdateAsync(department);
                    MessageBox.Show("Department updated successfully");
                    BtnClear_Click(null, EventArgs.Empty);
                    await LoadData();
                    DataChangeNotifier.NotifyDepartmentsChanged();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating department: {ex.Message}");
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (dgvDepartments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a department to delete");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this department?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            try
            {
                var selectedId = (int)dgvDepartments.SelectedRows[0].Cells["DepartmentID"].Value;
                await _departmentService.DeleteAsync(selectedId);
                MessageBox.Show("Department deleted successfully");

                var departmentToRemove = _departments.FirstOrDefault(d => d.DepartmentID == selectedId);
                if (departmentToRemove != null)
                {
                    _departments.Remove(departmentToRemove);
                }

                RefreshGrid();
                BtnClear_Click(null, EventArgs.Empty);

                DataChangeNotifier.NotifyDepartmentsChanged();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting department: {ex.Message}");
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            txtName.Clear();
            txtLocation.Clear();
            cboManager.SelectedIndex = 0;
        }

        private void DgvDepartments_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvDepartments.Rows[e.RowIndex];
                var id = (int)row.Cells["DepartmentID"].Value;
                var department = _departments.FirstOrDefault(d => d.DepartmentID == id);

                if (department != null)
                {
                    txtName.Text = department.Name;
                    txtLocation.Text = department.Location;
                    cboManager.SelectedValue = department.ManagerID ?? 0;
                }
            }
        }

        private TextBox txtName = null!;
        private TextBox txtLocation = null!;
        private ComboBox cboManager = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private DataGridView dgvDepartments = null!;
    }
}
