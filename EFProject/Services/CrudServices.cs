using Microsoft.EntityFrameworkCore;
using EFProject.Models;
using EFProject.Data;

namespace EFProject.Services
{
    public class InstructorService
    {
        private readonly ApplicationDbContext _context;

        public InstructorService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Instructor>> GetAllAsync()
        {
            return await _context.Instructors.AsNoTracking().Include(i => i.Department).ToListAsync();
        }

        public async Task<Instructor?> GetByIdAsync(int id)
        {
            return await _context.Instructors.Include(i => i.Department).FirstOrDefaultAsync(i => i.ID == id);
        }

        public async Task<int> AddAsync(Instructor instructor)
        {
            _context.Instructors.Add(instructor);
            await _context.SaveChangesAsync();
            return instructor.ID;
        }

        public async Task UpdateAsync(Instructor instructor)
        {
            _context.Instructors.Update(instructor);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var instructor = await _context.Instructors.FindAsync(id);
            if (instructor != null)
            {
                _context.Instructors.Remove(instructor);
                await _context.SaveChangesAsync();
            }
        }
    }

    public class DepartmentService
    {
        private readonly ApplicationDbContext _context;

        public DepartmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Department>> GetAllAsync()
        {
            return await _context.Departments.AsNoTracking().Include(d => d.Manager).Include(d => d.Instructors).ToListAsync();
        }

        public async Task<Department?> GetByIdAsync(int id)
        {
            return await _context.Departments.Include(d => d.Manager).Include(d => d.Instructors).FirstOrDefaultAsync(d => d.DepartmentID == id);
        }

        public async Task<int> AddAsync(Department department)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync();
            return department.DepartmentID;
        }

        public async Task UpdateAsync(Department department)
        {
            _context.Departments.Update(department);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var department = await _context.Departments.FindAsync(id);
            if (department != null)
            {
                _context.Departments.Remove(department);
                await _context.SaveChangesAsync();
            }
        }
    }

    public class StudentService
    {
        private readonly ApplicationDbContext _context;

        public StudentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student?> GetByIdAsync(int id)
        {
            return await _context.Students.FirstOrDefaultAsync(s => s.ID == id);
        }

        public async Task<int> AddAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student.ID;
        }

        public async Task UpdateAsync(Student student)
        {
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
        }
    }

    public class CourseService
    {
        private readonly ApplicationDbContext _context;

        public CourseService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetAllAsync()
        {
            return await _context.Courses.Include(c => c.Department).Include(c => c.Instructor).ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _context.Courses.Include(c => c.Department).Include(c => c.Instructor).FirstOrDefaultAsync(c => c.ID == id);
        }

        public async Task<int> AddAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course.ID;
        }

        public async Task UpdateAsync(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
        }
    }

    public class CourseSessionService
    {
        private readonly ApplicationDbContext _context;

        public CourseSessionService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CourseSession>> GetAllAsync()
        {
            return await _context.CourseSessions.AsNoTracking().Include(cs => cs.Course).Include(cs => cs.Instructor).ToListAsync();
        }

        public async Task<CourseSession?> GetByIdAsync(int id)
        {
            return await _context.CourseSessions.Include(cs => cs.Course).Include(cs => cs.Instructor).FirstOrDefaultAsync(cs => cs.Id == id);
        }

        public async Task<int> AddAsync(CourseSession courseSession)
        {
            _context.CourseSessions.Add(courseSession);
            await _context.SaveChangesAsync();
            return courseSession.Id;
        }

        public async Task UpdateAsync(CourseSession courseSession)
        {
            _context.CourseSessions.Update(courseSession);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var courseSession = await _context.CourseSessions.FindAsync(id);
            if (courseSession != null)
            {
                _context.CourseSessions.Remove(courseSession);
                await _context.SaveChangesAsync();
            }
        }
    }

    public class CourseSessionAttendanceService
    {
        private readonly ApplicationDbContext _context;

        public CourseSessionAttendanceService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CourseSessionAttendance>> GetAllAsync()
        {
            return await _context.CourseSessionAttendances.AsNoTracking().Include(csa => csa.CourseSession).Include(csa => csa.Student).ToListAsync();
        }

        public async Task<CourseSessionAttendance?> GetByIdAsync(int id)
        {
            return await _context.CourseSessionAttendances.Include(csa => csa.CourseSession).Include(csa => csa.Student).FirstOrDefaultAsync(csa => csa.Id == id);
        }

        public async Task<int> AddAsync(CourseSessionAttendance attendance)
        {
            _context.CourseSessionAttendances.Add(attendance);
            await _context.SaveChangesAsync();
            return attendance.Id;
        }

        public async Task UpdateAsync(CourseSessionAttendance attendance)
        {
            _context.CourseSessionAttendances.Update(attendance);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var attendance = await _context.CourseSessionAttendances.FindAsync(id);
            if (attendance != null)
            {
                _context.CourseSessionAttendances.Remove(attendance);
                await _context.SaveChangesAsync();
            }
        }
    }
}
