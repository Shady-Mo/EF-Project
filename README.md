# Educational Management System - Entity Framework Project

## Project Overview
This is a complete Entity Framework Core with WinForms application for managing an educational system with full CRUD operations for multiple entities.

## Database Schema

### Entities and Relationships

1. **Instructor**
   - Properties: ID, FirstName, LastName, Phone, DepartmentID
   - Relationships: 
     - One-to-Many with Department
     - One-to-Many with Course
     - One-to-Many with CourseSession
     - One-to-Many with Department (as Manager)

2. **Department**
   - Properties: DepartmentID, Name, Location, ManagerID
   - Relationships:
     - One-to-Many with Instructor (ManagerID)
     - One-to-Many with Course

3. **Student**
   - Properties: ID, FirstName, LastName, Phone
   - Relationships:
     - Many-to-Many with Course (through CourseStudent junction table)
     - One-to-Many with CourseSessionAttendance

4. **Course**
   - Properties: ID, Name, Duration, DepartmentID, InstructorID
   - Relationships:
     - Many-to-One with Department
     - Many-to-One with Instructor
     - One-to-Many with CourseSession
     - Many-to-Many with Student (through CourseStudent junction table)

5. **CourseSession**
   - Properties: Id, CourseID, InstructorID, Date, Title
   - Relationships:
     - Many-to-One with Course
     - Many-to-One with Instructor
     - One-to-Many with CourseSessionAttendance

6. **CourseSessionAttendance**
   - Properties: Id, CourseSessionId, StudentId, Grade, Notes
   - Relationships:
     - Many-to-One with CourseSession
     - Many-to-One with Student

7. **CourseStudent** (Many-to-Many Junction Table)
   - Properties: CourseID, StudentID
   - Delete Behavior: OnDeleteCascade

## Delete Cascade Rules
- **Many-to-Many relationships (CourseStudent)**: OnDeleteCascade
- **All other relationships**: OnDeleteSetNull

## Project Structure

### Folders
- **Models**: Entity classes (Student, Instructor, Department, Course, CourseSession, CourseSessionAttendance)
- **Data**: ApplicationDbContext configuration
- **Services**: CRUD service classes for each entity
- **Panels**: WinForms UserControl panels for each entity

### Key Classes

#### Data Layer
- **ApplicationDbContext**: DbContext configuration with all entity configurations and relationships

#### Service Layer (CRUD Operations)
- **InstructorService**: CRUD operations for Instructor
- **DepartmentService**: CRUD operations for Department
- **StudentService**: CRUD operations for Student
- **CourseService**: CRUD operations for Course
- **CourseSessionService**: CRUD operations for CourseSession
- **CourseSessionAttendanceService**: CRUD operations for CourseSessionAttendance

Each service provides:
- `GetAllAsync()`: Get all records
- `GetByIdAsync(id)`: Get specific record by ID
- `AddAsync(entity)`: Add new record
- `UpdateAsync(entity)`: Update existing record
- `DeleteAsync(id)`: Delete record by ID

#### UI Layer (WinForms)
- **MainForm**: Main tabbed interface with 6 tabs
- **InstructorPanel**: Manage instructors
- **DepartmentPanel**: Manage departments
- **StudentPanel**: Manage students
- **CoursePanel**: Manage courses
- **CourseSessionPanel**: Manage course sessions
- **AttendancePanel**: Manage attendance records

Each panel includes:
- Input fields for creating/editing records
- DataGridView for displaying all records
- Buttons for Add, Update, Delete, and Clear operations
- ComboBox dropdowns for foreign key relationships
- Click event handlers for grid selection

## Features

### CRUD Operations
- ✅ Create new records
- ✅ Read all records with relationships
- ✅ Update existing records
- ✅ Delete records with cascade support
- ✅ Form validation
- ✅ Error handling

### UI Features
- ✅ Tabbed interface for different entities
- ✅ Real-time data binding to DataGridView
- ✅ Foreign key selection via ComboBox
- ✅ Grid selection to load record into edit form
- ✅ Confirmation dialogs for delete operations
- ✅ Success/error messages
- ✅ Clear form functionality

## Database Setup

The application automatically creates the database on first run using `EnsureCreated()` in Program.cs.

Connection string: `Server=(localdb)\mssqllocaldb;Database=EFProjectDb;Trusted_Connection=true;`

## Running the Application

1. Build the project: `dotnet build`
2. Run the application: `dotnet run`
3. The database will be created automatically
4. The main form will appear with 6 tabs for managing different entities

## Usage Examples

### Adding an Instructor
1. Click on the "Instructors" tab
2. Fill in the form fields (First Name, Last Name, Phone)
3. Select a Department from the dropdown (optional)
4. Click "Add" button
5. The grid will refresh and show the new instructor

### Updating a Record
1. Click on a row in the grid to load the record into the form
2. Modify the fields as needed
3. Click "Update" button
4. Confirm the changes

### Deleting a Record
1. Click on a row in the grid to select it
2. Click "Delete" button
3. Confirm the deletion in the dialog
4. The record will be removed from the database

## Technologies Used
- Entity Framework Core 9.0
- .NET 10.0 Windows Forms
- SQL Server (LocalDB)
- C# 12

## Relationships Diagram

The relationships are configured as follows:

```
Department (1) ──────── (Many) Instructor
   │ (Manager)
   │
   └─ Instructor (1) ──── (Many) Course
   └─ Instructor (1) ──── (Many) CourseSession

Course (1) ──────── (Many) CourseSession
  │
  └─ (Many-to-Many) Student
       └─ CourseStudent Junction Table

CourseSession (1) ──────── (Many) CourseSessionAttendance
Student (1) ──────── (Many) CourseSessionAttendance
```

## Notes
- All datetime fields use DateTime.Now by default
- Phone fields are optional
- Departments and Instructors can be optional for courses and sessions
- The many-to-many relationship between Course and Student is managed through a junction table
- All async operations ensure responsive UI
