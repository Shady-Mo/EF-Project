namespace EFProject
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControl = new TabControl();
            instructorTab = new TabPage();
            departmentTab = new TabPage();
            studentTab = new TabPage();
            courseTab = new TabPage();
            courseSessionTab = new TabPage();
            attendanceTab = new TabPage();

            tabControl.TabPages.AddRange(new[] { instructorTab, departmentTab, studentTab, courseTab, courseSessionTab, attendanceTab });
            tabControl.Dock = DockStyle.Fill;

            instructorTab.Text = "Instructors";
            departmentTab.Text = "Departments";
            studentTab.Text = "Students";
            courseTab.Text = "Courses";
            courseSessionTab.Text = "Course Sessions";
            attendanceTab.Text = "Attendance";

            Controls.Add(tabControl);

            ClientSize = new Size(1000, 600);
            Text = "Educational Management System";
            StartPosition = FormStartPosition.CenterScreen;
        }

        private TabControl tabControl;
        private TabPage instructorTab;
        private TabPage departmentTab;
        private TabPage studentTab;
        private TabPage courseTab;
        private TabPage courseSessionTab;
        private TabPage attendanceTab;
    }
}
