# Quick Start Guide

## 🚀 Running the Application

### Prerequisites
- .NET 10.0 SDK installed
- SQL Server LocalDB installed (comes with Visual Studio)
- Visual Studio Community 2026 or any .NET IDE

### Steps to Run

1. **Open Terminal** in the project directory
   ```powershell
   cd D:\Shady\ITI\ITI_projects\entity_framework\EFProject\
   ```

2. **Restore NuGet Packages**
   ```powershell
   dotnet restore
   ```

3. **Build the Project**
   ```powershell
   dotnet build
   ```

4. **Run the Application**
   ```powershell
   dotnet run
   ```

The application will:
- Automatically create the database on first run
- Open the main window with 6 tabs
- Be ready to use immediately

## 📋 Basic Workflow

### Adding Data in Order

**1. First, create Departments** (Departments tab)
   - Click Add
   - Enter department name and location
   - Skip manager for now
   - Save

**2. Then, add Instructors** (Instructors tab)
   - Click Add
   - Enter name and phone
   - Select department
   - Save

**3. Optionally, set Department Manager** (Departments tab)
   - Click on a department row
   - Select an instructor as manager
   - Click Update

**4. Create Courses** (Courses tab)
   - Click Add
   - Enter course name and duration
   - Select department
   - Select instructor
   - Save

**5. Add Students** (Students tab)
   - Click Add
   - Enter name and phone
   - Save

**6. Schedule Course Sessions** (Course Sessions tab)
   - Click Add
   - Enter session title and date
   - Select course
   - Select instructor
   - Save

**7. Record Attendance** (Attendance tab)
   - Click Add
   - Select course session
   - Select student
   - Enter grade and notes
   - Save

## 🎮 Tab-by-Tab Quick Reference

### Instructors Tab
- Manage instructor profiles
- Assign to departments
- Used for course instruction and session management

### Departments Tab
- Create academic departments
- Assign a manager (instructor) to each
- Organize courses and instructors

### Students Tab
- Create student profiles
- Store contact information
- Track attendance (via Attendance tab)

### Courses Tab
- Create courses
- Assign to departments and instructors
- Define course duration

### Course Sessions Tab
- Schedule individual class sessions
- Assign course and instructor
- Set date and time
- Track attendance per session

### Attendance Tab
- Record student attendance
- Assign grades
- Add notes about performance
- Manage student enrollment indirectly

## ⚡ Quick Commands

```powershell
# Build and run in one command
dotnet build && dotnet run

# Only build
dotnet build

# Only run (if already built)
dotnet run

# Clean build
dotnet clean && dotnet build

# Check for build errors without running
dotnet build --no-incremental
```

## 🔍 Troubleshooting

### Application won't start
**Error:** Database connection failed
- Ensure SQL Server LocalDB is running
- Check LocalDB is installed

**Solution:**
```powershell
sqllocaldb start mssqllocaldb
```

### Can't enter data
**Error:** Foreign key constraint violation
- Make sure referenced data exists first
- Check dropdowns are populated

**Solution:**
- Create departments before adding instructors
- Create instructors before creating courses
- Create courses before creating sessions
- Create students before recording attendance

### Application crashes
**Error:** Out of memory or UI freeze
- Using too large dataset
- Database connection issue

**Solution:**
- Restart the application
- Check database connection
- Review error message

## 📚 File Structure You Need to Know

```
EFProject/
├── Models/              ← Entity definitions
├── Data/                ← Database context
│   └── ApplicationDbContext.cs
├── Services/            ← Business logic
│   └── CrudServices.cs
├── Panels/              ← UI forms
│   ├── InstructorPanel.cs
│   ├── DepartmentPanel.cs
│   └── ... (4 more)
├── MainForm.cs          ← Main window
├── Program.cs           ← Entry point
└── EFProject.csproj     ← Project settings
```

## 🎯 Your First 5 Minutes

1. **Run the app** - `dotnet run`
2. **Add a Department** - Go to Departments tab, click Add, enter "Computer Science", click Add
3. **Add an Instructor** - Go to Instructors tab, enter "John Doe", select "Computer Science", click Add
4. **Create a Course** - Go to Courses tab, enter "C# Programming", duration "40", select dept and instructor, click Add
5. **Add a Student** - Go to Students tab, enter "Jane Smith", click Add

**Congratulations!** You now have a complete data model set up.

## 💡 Pro Tips

- **Quickly reload grid:** Click on any row in the grid to refresh your form with that record's data
- **Clear form fast:** Use the Clear button instead of manually clearing each field
- **Avoid errors:** Always create parent records before child records
- **Verify data:** The grid always shows current database state
- **Edit by selecting:** Click a grid row, modify fields, click Update

## 🔐 Remember

- Delete operations can't be undone (by design, no undo button)
- Deleting a department removes all associated courses
- Deleting a course session cascades to attendance records
- Many-to-many relationships are auto-managed
- All phone fields are optional

## 📞 Common Issues & Quick Fixes

| Issue | Cause | Fix |
|-------|-------|-----|
| "Connection refused" | LocalDB not running | `sqllocaldb start mssqllocaldb` |
| Empty dropdowns | No parent records exist | Create parent records first |
| Can't delete record | Foreign key constraint | Delete child records first |
| Form field empty | Database not populated | Refresh the grid |
| Grid shows old data | Stale cache | Close and reopen the tab |

## 🎓 Learning Path

1. Understand the data model (see README.md)
2. Try adding records in the UI
3. Explore the Services code (CRUD operations)
4. Examine the Panels code (UI implementation)
5. Review the DbContext (relationships)
6. Extend with your own features

Enjoy your educational management system! 🎉
