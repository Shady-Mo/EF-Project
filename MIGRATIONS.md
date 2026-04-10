# Database Migrations Guide

## Creating Database

The application automatically creates the database on first run. If you need to recreate it:

### Using Package Manager Console
```
PM> Add-Migration InitialCreate
PM> Update-Database
```

### Using .NET CLI
```
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Database Tables

The following tables will be created:

1. **Instructors**
   - ID (int, Primary Key)
   - FirstName (nvarchar(max))
   - LastName (nvarchar(max))
   - Phone (nvarchar(max))
   - DepartmentID (int, Foreign Key, Nullable)

2. **Departments**
   - DepartmentID (int, Primary Key)
   - Name (nvarchar(max))
   - Location (nvarchar(max))
   - ManagerID (int, Foreign Key, Nullable)

3. **Students**
   - ID (int, Primary Key)
   - FirstName (nvarchar(max))
   - LastName (nvarchar(max))
   - Phone (nvarchar(max))

4. **Courses**
   - ID (int, Primary Key)
   - Name (nvarchar(max))
   - Duration (int)
   - DepartmentID (int, Foreign Key, Nullable)
   - InstructorID (int, Foreign Key, Nullable)

5. **CourseSessions**
   - Id (int, Primary Key)
   - Title (nvarchar(max))
   - Date (datetime2)
   - CourseID (int, Foreign Key, Nullable)
   - InstructorID (int, Foreign Key, Nullable)

6. **CourseSessionAttendances**
   - Id (int, Primary Key)
   - Grade (nvarchar(max))
   - Notes (nvarchar(max))
   - CourseSessionId (int, Foreign Key, NOT NULL, OnDelete: Cascade)
   - StudentId (int, Foreign Key, NOT NULL, OnDelete: Cascade)

7. **CourseStudent** (Junction Table)
   - CourseID (int, Foreign Key, Primary Key)
   - StudentID (int, Foreign Key, Primary Key)
   - OnDelete: Cascade for both foreign keys

## Connection String

Default connection string:
```
Server=(localdb)\mssqllocaldb;Database=EFProjectDb;Trusted_Connection=true;
```

To change the connection string, modify it in `ApplicationDbContext.cs`:
```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.UseSqlServer(@"Your_Connection_String_Here");
}
```

## Data Seeding (Optional)

To add sample data on database creation, modify `ApplicationDbContext.OnModelCreating()`:

```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);
    
    // Add seed data here
    modelBuilder.Entity<Department>().HasData(
        new Department { DepartmentID = 1, Name = "Computer Science", Location = "Building A" }
    );
}
```

## Backup and Restore

### Backup Database
```
sqlcmd -S (localdb)\mssqllocaldb -Q "BACKUP DATABASE EFProjectDb TO DISK='C:\backup\EFProjectDb.bak'"
```

### Restore Database
```
sqlcmd -S (localdb)\mssqllocaldb -Q "RESTORE DATABASE EFProjectDb FROM DISK='C:\backup\EFProjectDb.bak'"
```

## Viewing Database

### Using SQL Server Management Studio
1. Connect to `(localdb)\mssqllocaldb`
2. Navigate to Databases → EFProjectDb
3. View tables under Tables

### Using Azure Data Studio
1. Connect to `(localdb)\mssqllocaldb`
2. Navigate to the EFProjectDb database
3. Explore the schema and data

## Troubleshooting

### Database not created
- Check if LocalDB is installed: `sqllocaldb info`
- Create LocalDB instance: `sqllocaldb create mssqllocaldb`
- Start LocalDB instance: `sqllocaldb start mssqllocaldb`

### Connection refused
- Verify LocalDB is running
- Check connection string in ApplicationDbContext.cs
- Ensure SQL Server is installed

### Migration issues
- Delete existing migrations and database
- Run: `Add-Migration InitialCreate`
- Run: `Update-Database`
