# ApplicationDbContext - Complete Relationship Configuration

## Overview
The ApplicationDbContext is fully configured with all entity relationships, including proper cascade delete rules.

## Configuration Summary

### Delete Behavior Rules ✅

#### Many-to-Many Relationships: **OnDeleteCascade**
- ✅ CourseStudent (Course ↔ Student junction table)
  - Delete Course → Cascade delete all CourseStudent entries
  - Delete Student → Cascade delete all CourseStudent entries

#### All Other Relationships: **OnDeleteSetNull**
- ✅ Department → Manager (Instructor)
- ✅ Instructor → Department
- ✅ Course → Department
- ✅ Course → Instructor
- ✅ CourseSession → Course
- ✅ CourseSession → Instructor

#### Special Many-to-Many Attendance: **OnDeleteCascade**
- ✅ CourseSessionAttendance → CourseSession
- ✅ CourseSessionAttendance → Student

## Detailed Relationship Mapping

### 1. Department ↔ Manager (Instructor)
```csharp
Department.ManagerID → Instructor.ID
OnDelete: SetNull
Navigation: Department.Manager ↔ Instructor.ManagedDepartments
```
- A Department can have one Manager (Instructor)
- An Instructor can manage multiple Departments
- Deleting an Instructor sets Department.ManagerID to NULL

### 2. Instructor ↔ Department
```csharp
Instructor.DepartmentID → Department.DepartmentID
OnDelete: SetNull
Navigation: Instructor.Department ↔ Department.Instructors
```
- An Instructor belongs to one Department
- A Department has many Instructors
- Deleting a Department sets Instructor.DepartmentID to NULL

### 3. Course ↔ Department
```csharp
Course.DepartmentID → Department.DepartmentID
OnDelete: SetNull
Navigation: Course.Department ↔ Department.Courses
```
- A Course belongs to one Department
- A Department offers many Courses
- Deleting a Department sets Course.DepartmentID to NULL

### 4. Course ↔ Instructor
```csharp
Course.InstructorID → Instructor.ID
OnDelete: SetNull
Navigation: Course.Instructor ↔ Instructor.Courses
```
- A Course has one primary Instructor
- An Instructor can teach many Courses
- Deleting an Instructor sets Course.InstructorID to NULL

### 5. CourseSession ↔ Course
```csharp
CourseSession.CourseID → Course.ID
OnDelete: SetNull
Navigation: CourseSession.Course ↔ Course.CourseSessions
```
- A CourseSession belongs to one Course
- A Course has many Sessions
- Deleting a Course sets CourseSession.CourseID to NULL

### 6. CourseSession ↔ Instructor
```csharp
CourseSession.InstructorID → Instructor.ID
OnDelete: SetNull
Navigation: CourseSession.Instructor ↔ Instructor.CourseSessions
```
- A CourseSession has one Instructor
- An Instructor conducts many Sessions
- Deleting an Instructor sets CourseSession.InstructorID to NULL

### 7. CourseSessionAttendance ↔ CourseSession
```csharp
CourseSessionAttendance.CourseSessionId → CourseSession.Id
OnDelete: Cascade
Navigation: CourseSessionAttendance.CourseSession ↔ CourseSession.Attendances
```
- An Attendance record relates to one CourseSession
- A CourseSession has many Attendance records
- **Deleting a CourseSession CASCADES and deletes all Attendance records**

### 8. CourseSessionAttendance ↔ Student
```csharp
CourseSessionAttendance.StudentId → Student.ID
OnDelete: Cascade
Navigation: CourseSessionAttendance.Student ↔ Student.Attendances
```
- An Attendance record relates to one Student
- A Student has many Attendance records
- **Deleting a Student CASCADES and deletes all Attendance records**

### 9. Course ↔ Student (Many-to-Many)
```csharp
Junction Table: CourseStudent
  - CourseID (FK to Course, OnDelete: Cascade)
  - StudentID (FK to Student, OnDelete: Cascade)
Navigation: Course.Students ↔ Student.Courses
```
- A Course enrolls many Students
- A Student enrolls in many Courses
- **Deleting a Course CASCADES and deletes all CourseStudent entries**
- **Deleting a Student CASCADES and deletes all CourseStudent entries**

## Cascade Delete Chain

### When Deleting a Department:
1. Sets ManagerID to NULL (if Department is managed by someone)
2. Sets CourseInstructor.InstructorID to NULL for all instructors in dept
3. Sets Course.DepartmentID to NULL for all courses in dept
4. ⚠️ CourseSession records remain (if still linked via Course or Instructor)

### When Deleting an Instructor:
1. Sets ManagedDepartments.ManagerID to NULL
2. Sets Instructor.DepartmentID to NULL (if not the case)
3. Sets Course.InstructorID to NULL for courses taught
4. Sets CourseSession.InstructorID to NULL for sessions conducted

### When Deleting a Course:
1. Sets Course.DepartmentID to NULL
2. Sets Course.InstructorID to NULL
3. Sets CourseSession.CourseID to NULL for related sessions
4. **CASCADES: Deletes all CourseStudent entries (student enrollments)**

### When Deleting a CourseSession:
1. Sets CourseSession.CourseID to NULL
2. Sets CourseSession.InstructorID to NULL
3. **CASCADES: Deletes ALL CourseSessionAttendance records**

### When Deleting a Student:
1. **CASCADES: Deletes all CourseSessionAttendance records**
2. **CASCADES: Deletes all CourseStudent entries (course enrollments)**

## DbContext Features

### DbSets
```csharp
public DbSet<Instructor> Instructors { get; set; }
public DbSet<Department> Departments { get; set; }
public DbSet<Student> Students { get; set; }
public DbSet<Course> Courses { get; set; }
public DbSet<CourseSession> CourseSessions { get; set; }
public DbSet<CourseSessionAttendance> CourseSessionAttendances { get; set; }
```

### Connection String
```
Server=(localdb)\mssqllocaldb;Database=EFProjectDb;Trusted_Connection=true;
```

### Database Name
- **EFProjectDb** (auto-created on first run)

### Tables Generated
1. Instructors
2. Departments
3. Students
4. Courses
5. CourseSessions
6. CourseSessionAttendances
7. CourseStudent (junction table)

## Usage in Application

### Services Integration
All CRUD services use this context:
- InstructorService
- DepartmentService
- StudentService
- CourseService
- CourseSessionService
- CourseSessionAttendanceService

### Data Access Pattern
```csharp
using (var context = new ApplicationDbContext())
{
    // Queries automatically apply defined relationships
    var course = context.Courses
        .Include(c => c.Department)
        .Include(c => c.Instructor)
        .FirstOrDefault(c => c.ID == 1);
}
```

## Constraints Summary

| Relationship | Type | Delete Behavior | Nullable |
|---|---|---|---|
| Department.ManagerID | FK | SetNull | Yes |
| Instructor.DepartmentID | FK | SetNull | Yes |
| Course.DepartmentID | FK | SetNull | Yes |
| Course.InstructorID | FK | SetNull | Yes |
| CourseSession.CourseID | FK | SetNull | Yes |
| CourseSession.InstructorID | FK | SetNull | Yes |
| CourseSessionAttendance.CourseSessionId | FK | Cascade | No |
| CourseSessionAttendance.StudentId | FK | Cascade | No |
| CourseStudent.CourseID | FK | Cascade | No |
| CourseStudent.StudentID | FK | Cascade | No |

## Best Practices Implemented

✅ **Proper cascade rules** - Many-to-many = Cascade, others = SetNull
✅ **Navigation properties** - All relationships have bidirectional navigation
✅ **Foreign key configuration** - All explicitly configured
✅ **Lazy loading** - Virtual properties for deferred loading
✅ **Data integrity** - Constraints prevent orphaned records
✅ **Performance** - Include() enables eager loading where needed
✅ **Maintainability** - Clear, documented relationship configuration

## Testing the Configuration

### Test 1: Delete Department
```csharp
var dept = context.Departments.Find(1);
context.Departments.Remove(dept);
context.SaveChanges();
// Result: ManagerID set to NULL, courses still exist
```

### Test 2: Delete Course with Students
```csharp
var course = context.Courses.Find(1);
context.Courses.Remove(course);
context.SaveChanges();
// Result: All CourseStudent entries DELETED (cascade)
```

### Test 3: Delete CourseSession
```csharp
var session = context.CourseSessions.Find(1);
context.CourseSessions.Remove(session);
context.SaveChanges();
// Result: All CourseSessionAttendance DELETED (cascade)
```

---

**Status:** ✅ Complete and Configured
**All relationships properly configured with correct cascade rules**
