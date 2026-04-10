# Usage Examples

## Application Workflow

### Starting the Application
1. Run the application: `dotnet run`
2. The database will be created automatically if it doesn't exist
3. The MainForm will open with 6 tabs

## Tab-by-Tab Usage

### 1. Instructors Tab

**Adding an Instructor:**
```
First Name: John
Last Name: Doe
Phone: 123-456-7890
Department: Computer Science (select from dropdown)
Click: Add
```

**Editing an Instructor:**
1. Click on a row in the grid to populate the form
2. Modify any field
3. Click "Update"

**Deleting an Instructor:**
1. Click on a row in the grid
2. Click "Delete"
3. Confirm in the dialog

### 2. Departments Tab

**Adding a Department:**
```
Name: Computer Science
Location: Building A
Manager: Dr. Smith (select from dropdown, optional)
Click: Add
```

**Features:**
- Can set an Instructor as Manager
- Manager field is optional
- All courses and instructors in this department will show in listings

### 3. Students Tab

**Adding a Student:**
```
First Name: Alice
Last Name: Johnson
Phone: 098-765-4321
Click: Add
```

**Notes:**
- Students can be enrolled in multiple courses
- Their attendance is tracked separately
- Phone field is optional

### 4. Courses Tab

**Adding a Course:**
```
Course Name: Data Structures
Duration (hours): 40
Department: Computer Science (optional)
Instructor: John Doe (optional)
Click: Add
```

**Important:**
- Duration is in hours (integer)
- Department and Instructor are optional
- Students are enrolled through the Attendance tab
- One course can have multiple sessions

### 5. Course Sessions Tab

**Adding a Course Session:**
```
Title: Week 1 - Introduction
Date: 2025-01-15 (select from date picker)
Course: Data Structures (optional)
Instructor: John Doe (optional)
Click: Add
```

**Features:**
- Each session represents a single class meeting
- Sessions are linked to courses and instructors
- Attendance is recorded per session

### 6. Attendance Tab

**Recording Attendance:**
```
Course Session: Week 1 - Introduction
Student: Alice Johnson
Grade: A (text field - enter grade)
Notes: Excellent participation
Click: Add
```

**Workflow:**
1. Select a course session (must exist first)
2. Select a student (must exist first)
3. Enter grade (e.g., A, B, C, Pass, Fail, etc.)
4. Add optional notes
5. Click "Add" to record attendance

## Common Tasks

### Enroll a Student in a Course

**Note:** The many-to-many relationship is managed automatically through Entity Framework.

**Steps:**
1. Make sure the Course exists (Courses tab)
2. Make sure the Student exists (Students tab)
3. Create a CourseSession for that course (Course Sessions tab)
4. Record the student's attendance in that session (Attendance tab)

### Track Student Performance

1. Go to Attendance tab
2. View all attendance records
3. Filter by student or course session
4. Check grades and notes
5. Update grades as needed

### Manage Course Instructors

1. Go to Instructors tab - verify all instructors are created
2. Go to Courses tab - assign instructors to courses
3. Go to Course Sessions tab - assign instructors to specific sessions
4. Go to Departments tab - set instructor as department manager

## Data Relationships in Action

### Example: Complete Workflow

**Scenario:** Creating a course with sessions and student attendance

**Step 1: Create Department**
- Name: Engineering
- Location: Building B
- Manager: Dr. Smith (Instructor)

**Step 2: Create Instructor**
- First Name: Dr.
- Last Name: Smith
- Phone: 111-222-3333
- Department: Engineering

**Step 3: Create Course**
- Name: Software Engineering
- Duration: 60
- Department: Engineering
- Instructor: Dr. Smith

**Step 4: Create Students**
- Student 1: John
- Student 2: Jane
- Student 3: Bob

**Step 5: Create Course Sessions**
- Session 1: January 15, 2025 - "Introduction to Software Engineering"
- Session 2: January 22, 2025 - "Design Patterns"
- Session 3: January 29, 2025 - "Testing & QA"

**Step 6: Record Attendance**
- John: Session 1 - Grade A, Session 2 - Grade B, Session 3 - Grade A
- Jane: Session 1 - Grade A, Session 2 - Grade A, Session 3 - Grade A
- Bob: Session 1 - Grade B, Session 2 - Absent, Session 3 - Grade B

## Form Validation

All forms include validation:
- Required fields must be filled
- Duration must be a valid integer
- Dropdowns prevent invalid selections
- Confirmation dialogs for deletions

## Error Handling

The application handles:
- Database connection errors
- Validation errors
- Concurrent modification errors
- Invalid data types
- Null reference exceptions

All errors are displayed in message boxes for user notification.

## Tips & Tricks

### Performance
- The grid shows all records; for large datasets, use filtering
- Relationships are lazy-loaded where possible
- Consider implementing pagination for large datasets

### Data Entry
- Use Tab key to navigate between fields
- Click grid rows to populate the form automatically
- Use "Clear" button to reset form for new entry

### Database
- Database is created automatically on first run
- All tables have primary keys and constraints
- Foreign key relationships are enforced
- Cascade delete rules are applied for many-to-many relationships

### Best Practices
- Delete departments only after reassigning their courses
- Delete instructors only after reassigning their courses/sessions
- Record attendance for each session to track participation
- Use clear, descriptive names for departments and courses
