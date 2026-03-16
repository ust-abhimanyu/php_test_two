using ModernApiProjecttwo.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ModernApiProjecttwo.Application.Models;
using ModernApiProjecttwo.Application.Interfaces;
using ModernApiProjecttwo.Domain.Entities;
using ModernApiProjecttwo.Infrastructure.Data;

namespace ModernApiProjecttwo.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly IUserlogRepository _userlogRepository;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminService> _logger;

        public AdminService(ApplicationDbContext context, ILogger<AdminService> logger, IUserlogRepository userlogRepository)
        {
            _context = context;
            _logger = logger;
            _userlogRepository = userlogRepository;

        }

        public async Task<bool> ValidateAdminPasswordAsync(string password)
{
    if (string.IsNullOrWhiteSpace(password))
    {
        return false;
    }

    var admin = await _context.Admins
        .AsNoTracking()
        .FirstOrDefaultAsync(a => a.Password == password);

    return admin != null;
}

        public async Task<bool> UpdateAdminPasswordAsync(string newPassword)
{
    if (string.IsNullOrWhiteSpace(newPassword))
    {
        return false;
    }

    var admin = await _context.Admins.FirstOrDefaultAsync();
    if (admin == null)
    {
        return false;
    }

    admin.Password = newPassword;
    admin.UpdationDate = DateTime.UtcNow;

    _context.Admins.Update(admin);
    await _context.SaveChangesAsync();

    return true;
}

        public async Task<bool> CheckStudentRegnoAvailabilityAsync(string regno)
{
    if (string.IsNullOrWhiteSpace(regno))
    {
        return false;
    }

    var exists = await _context.Students
        .AsNoTracking()
        .AnyAsync(s => s.StudentRegno == regno);

    return exists;
}

        public async Task<CourseModel> CreateCourseAsync(string courseCode, string courseName, string courseUnit, int seatLimit)
{
    if (string.IsNullOrWhiteSpace(courseCode) || string.IsNullOrWhiteSpace(courseName))
    {
        throw new ArgumentException("Course code and name are required.");
    }

    var course = new Course
    {
        CourseCode = courseCode,
        CourseName = courseName,
        CourseUnit = courseUnit ?? string.Empty,
        NoofSeats = seatLimit,
        CreationDate = DateTime.UtcNow,
        UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
    };

    await _context.Courses.AddAsync(course);
    await _context.SaveChangesAsync();

    return new CourseModel
    {
        Id = course.Id,
        CourseCode = course.CourseCode,
        CourseName = course.CourseName,
        CourseUnit = course.CourseUnit,
        NoofSeats = course.NoofSeats,
        CreationDate = course.CreationDate,
        UpdationDate = course.UpdationDate
    };
}

        public async Task<bool> DeleteCourseWithDependencyCheckAsync(int courseId)
{
    var course = await _context.Courses.FindAsync(courseId);
    if (course == null)
    {
        return false;
    }

    var hasDependentEnrollments = await _context.Courseenrolls
        .AnyAsync(ce => ce.Course == courseId);

    if (hasDependentEnrollments)
    {
        _logger?.LogWarning("Cannot delete course {CourseId} because it has dependent enrollment records.", courseId);
        return false;
    }

    _context.Courses.Remove(course);
    await _context.SaveChangesAsync();

    return true;
}

        /// <summary>
/// Retrieves all courses from the system.
/// </summary>
/// <returns>A collection of all course DTOs.</returns>
public async Task<IEnumerable<CourseModel>> GetAllCoursesAsync()
{
    _logger.LogInformation("Retrieving all courses");
    
    var courses = await _context.Courses.ToListAsync();
    
    return courses.Select(c => new CourseModel
    {
        Id = c.Id,
        CourseCode = c.CourseCode,
        CourseName = c.CourseName,
        CourseUnit = c.CourseUnit,
        NoofSeats = c.NoofSeats,
        CreationDate = c.CreationDate,
        UpdationDate = c.UpdationDate
    });
}

        /// <summary>
/// Creates a new department in the system.
/// </summary>
/// <param name="departmentName">The name of the department to create.</param>
/// <returns>The created department DTO.</returns>
public async Task<DepartmentModel> CreateDepartmentAsync(string departmentName)
{
    if (string.IsNullOrWhiteSpace(departmentName))
    {
        _logger.LogWarning("Attempted to create department with null or empty name");
        throw new ArgumentException("Department name cannot be null or empty.", nameof(departmentName));
    }
    
    _logger.LogInformation("Creating new department: {DepartmentName}", departmentName);
    
    var department = new Department
    {
        DepartmentName = departmentName,
        CreationDate = DateTime.UtcNow
    };
    
    await _context.Departments.AddAsync(department);
    await _context.SaveChangesAsync();
    
    return new DepartmentModel
    {
        Id = department.Id,
        DepartmentName = department.DepartmentName,
        CreationDate = department.CreationDate
    };
}

        /// <summary>
/// Deletes a department from the system after checking for dependent records.
/// </summary>
/// <param name="id">The unique identifier of the department to delete.</param>
/// <returns>True if deletion was successful; false if department not found or has dependencies.</returns>
public async Task<bool> DeleteDepartmentAsync(int id)
{
    _logger.LogInformation("Attempting to delete department with ID: {DepartmentId}", id);
    
    var department = await _context.Departments.FindAsync(id);
    if (department == null)
    {
        _logger.LogWarning("Department with ID {DepartmentId} not found", id);
        return false;
    }
    
    // Check for dependent records in courseenrolls table
    var hasDependentEnrollments = await _context.Courseenrolls
        .AnyAsync(ce => ce.Department == id);
    
    if (hasDependentEnrollments)
    {
        _logger.LogWarning("Cannot delete department {DepartmentId} - dependent course enrollments exist", id);
        return false;
    }
    
    _context.Departments.Remove(department);
    await _context.SaveChangesAsync();
    
    _logger.LogInformation("Successfully deleted department with ID: {DepartmentId}", id);
    return true;
}

        /// <summary>
/// Retrieves all departments from the system.
/// </summary>
/// <returns>A collection of all department DTOs.</returns>
public async Task<IEnumerable<DepartmentModel>> GetAllDepartmentsAsync()
{
    _logger.LogInformation("Retrieving all departments");
    
    var departments = await _context.Departments
        .OrderBy(d => d.DepartmentName)
        .ToListAsync();
    
    return departments.Select(d => new DepartmentModel
    {
        Id = d.Id,
        DepartmentName = d.DepartmentName,
        CreationDate = d.CreationDate
    });
}

        /// <summary>
/// Updates an existing course in the system.
/// </summary>
/// <param name="id">The unique identifier of the course to update.</param>
/// <param name="courseCode">The updated course code.</param>
/// <param name="courseName">The updated course name.</param>
/// <param name="courseUnit">The updated course unit.</param>
/// <param name="seatLimit">The updated seat limit.</param>
/// <returns>The updated course DTO.</returns>
public async Task<CourseModel> UpdateCourseAsync(int id, string courseCode, string courseName, string courseUnit, int seatLimit)
{
    _logger.LogInformation("Updating course with ID: {CourseId}", id);
    
    var course = await _context.Courses.FindAsync(id);
    if (course == null)
    {
        _logger.LogWarning("Course with ID {CourseId} not found", id);
        throw new InvalidOperationException($"Course with ID {id} not found.");
    }
    
    course.CourseCode = courseCode;
    course.CourseName = courseName;
    course.CourseUnit = courseUnit;
    course.NoofSeats = seatLimit;
    course.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
    
    _context.Courses.Update(course);
    await _context.SaveChangesAsync();
    
    _logger.LogInformation("Successfully updated course with ID: {CourseId}", id);
    
    return new CourseModel
    {
        Id = course.Id,
        CourseCode = course.CourseCode,
        CourseName = course.CourseName,
        CourseUnit = course.CourseUnit,
        NoofSeats = course.NoofSeats,
        CreationDate = course.CreationDate,
        UpdationDate = course.UpdationDate
    };
}

        public async Task<CourseModel?> GetCourseByIdForEditAsync(int id)
{
    try
    {
        var course = await _context.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (course == null)
        {
            return null;
        }

        return new CourseModel
        {
            Id = course.Id,
            CourseCode = course.CourseCode,
            CourseName = course.CourseName,
            CourseUnit = course.CourseUnit,
            NoofSeats = course.NoofSeats,
            CreationDate = course.CreationDate,
            UpdationDate = course.UpdationDate
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving course with ID {CourseId} for edit", id);
        throw;
    }
}

        public async Task<bool> UpdateStudentProfileAsync(string studentRegno, string studentName, string studentPhoto, decimal cgpa)
{
    try
    {
        if (string.IsNullOrWhiteSpace(studentRegno))
        {
            throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
        }

        var student = await _context.Students.FindAsync(studentRegno);
        if (student == null)
        {
            _logger.LogWarning("Student with registration number {StudentRegno} not found for profile update", studentRegno);
            return false;
        }

        student.StudentName = studentName;
        student.StudentPhoto = studentPhoto;
        student.Cgpa = cgpa;
        student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        _context.Students.Update(student);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Successfully updated profile for student {StudentRegno}", studentRegno);
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error updating student profile for {StudentRegno}", studentRegno);
        throw;
    }
}

        public async Task<StudentModel?> GetStudentByRegnoForEditAsync(string studentRegno)
{
    try
    {
        if (string.IsNullOrWhiteSpace(studentRegno))
        {
            return null;
        }

        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

        if (student == null)
        {
            return null;
        }

        return new StudentModel
        {
            StudentRegno = student.StudentRegno,
            StudentPhoto = student.StudentPhoto,
            Password = student.Password,
            StudentName = student.StudentName,
            Pincode = student.Pincode,
            Session = student.Session,
            Department = student.Department,
            Semester = student.Semester,
            Cgpa = student.Cgpa,
            Creationdate = student.Creationdate,
            UpdationDate = student.UpdationDate
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving student with registration number {StudentRegno} for edit", studentRegno);
        throw;
    }
}

        public async Task<IEnumerable<EnrollmentHistoryModel>> GetEnrollmentHistoryAsync()
{
    try
    {
        var enrollmentHistory = await _context.Courseenrolls
            .Join(_context.Courses,
                ce => ce.Course,
                c => c.Id,
                (ce, c) => new { ce, c })
            .Join(_context.Sessions,
                x => x.ce.Session,
                s => s.Id,
                (x, s) => new { x.ce, x.c, s })
            .Join(_context.Departments,
                x => x.ce.Department,
                d => d.Id,
                (x, d) => new { x.ce, x.c, x.s, d })
            .Join(_context.Semesters,
                x => x.ce.Semester,
                sem => sem.Id,
                (x, sem) => new { x.ce, x.c, x.s, x.d, sem })
            .Join(_context.Students,
                x => x.ce.StudentRegno,
                st => st.StudentRegno,
                (x, st) => new EnrollmentHistoryModel
                {
                    CourseId = x.ce.Course,
                    CourseName = x.c.CourseName,
                    SessionName = x.s.SessionName,
                    DepartmentName = x.d.DepartmentName,
                    EnrollDate = x.ce.EnrollDate,
                    SemesterName = x.sem.SemesterName,
                    StudentName = st.StudentName,
                    StudentRegno = st.StudentRegno
                })
            .AsNoTracking()
            .ToListAsync();

        return enrollmentHistory;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving enrollment history");
        throw;
    }
}

        public async Task<AdminModel?> AuthenticateAdminAsync(string username, string password)
{
    try
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            _logger.LogWarning("Admin authentication attempted with empty username or password");
            return null;
        }

        var admin = await _context.Admins
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Username == username && a.Password == password);

        if (admin == null)
        {
            _logger.LogWarning("Failed admin authentication attempt for username: {Username}", username);
            return null;
        }

        _logger.LogInformation("Admin {Username} authenticated successfully", username);

        return new AdminModel
        {
            Id = admin.Id,
            Username = admin.Username,
            Password = admin.Password,
            CreationDate = admin.CreationDate,
            UpdationDate = admin.UpdationDate
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error during admin authentication for username: {Username}", username);
        throw;
    }
}

        public async Task<LevelModel> CreateLevelAsync(string levelName)
{
    if (string.IsNullOrWhiteSpace(levelName))
    {
        throw new ArgumentException("Level name cannot be null or empty.", nameof(levelName));
    }

    var level = new Level
    {
        LevelName = levelName,
        CreationDate = DateTime.UtcNow
    };

    await _context.Levels.AddAsync(level);
    await _context.SaveChangesAsync();

    return new LevelModel
    {
        Id = level.Id,
        LevelName = level.LevelName,
        CreationDate = level.CreationDate
    };
}

        public async Task<bool> DeleteLevelAsync(int id)
{
    // Check for dependent records in courseenrolls table
    var hasDependentEnrollments = await _context.Courseenrolls
        .AnyAsync(ce => ce.Level == id);

    if (hasDependentEnrollments)
    {
        _logger.LogWarning("Cannot delete level with ID {LevelId} because it has dependent course enrollments.", id);
        return false;
    }

    var level = await _context.Levels.FindAsync(id);
    if (level == null)
    {
        return false;
    }

    _context.Levels.Remove(level);
    await _context.SaveChangesAsync();

    return true;
}

        public async Task<IEnumerable<LevelModel>> GetAllLevelsAsync()
{
    var levels = await _context.Levels
        .OrderBy(l => l.LevelName)
        .ToListAsync();

    return levels.Select(l => new LevelModel
    {
        Id = l.Id,
        LevelName = l.LevelName,
        CreationDate = l.CreationDate
    });
}

        public async Task<bool> LogoutAdminAsync()
{
    // In a stateless API context, logout is typically handled by the client
    // discarding the authentication token. This method can be used for logging purposes.
    _logger.LogInformation("Admin logout requested at {LogoutTime}", DateTime.UtcNow);
    
    // Return true to indicate successful logout acknowledgment
    return await Task.FromResult(true);
}

        public async Task<bool> DeleteStudentAsync(string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
    }

    // Check for dependent records in courseenrolls table
    var hasDependentEnrollments = await _context.Courseenrolls
        .AnyAsync(ce => ce.StudentRegno == studentRegno);

    if (hasDependentEnrollments)
    {
        _logger.LogWarning("Cannot delete student with registration number {StudentRegno} because they have course enrollments.", studentRegno);
        return false;
    }

    // Check for dependent records in userlog table
    var hasDependentLogs = await _context.Userlogs
        .AnyAsync(ul => ul.StudentRegno == studentRegno);

    if (hasDependentLogs)
    {
        _logger.LogWarning("Cannot delete student with registration number {StudentRegno} because they have user log entries.", studentRegno);
        return false;
    }

    var student = await _context.Students.FindAsync(studentRegno);
    if (student == null)
    {
        return false;
    }

    _context.Students.Remove(student);
    await _context.SaveChangesAsync();

    return true;
}

        public async Task<bool> UpdateStudentPasswordAsync(string studentRegno, string newPassword)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        _logger.LogWarning("UpdateStudentPasswordAsync called with null or empty studentRegno");
        return false;
    }

    if (string.IsNullOrWhiteSpace(newPassword))
    {
        _logger.LogWarning("UpdateStudentPasswordAsync called with null or empty newPassword");
        return false;
    }

    try
    {
        var student = await _context.Students.FindAsync(studentRegno);
        if (student == null)
        {
            _logger.LogWarning($"Student with registration number {studentRegno} not found");
            return false;
        }

        student.Password = newPassword;
        student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        _context.Students.Update(student);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Password updated successfully for student {studentRegno}");
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error updating password for student {studentRegno}");
        return false;
    }
}

        public async Task<IEnumerable<StudentModel>> GetAllStudentsAsync()
{
    try
    {
        var students = await _context.Students
            .OrderBy(s => s.StudentRegno)
            .ToListAsync();

        var studentDtos = students.Select(s => new StudentModel
        {
            StudentRegno = s.StudentRegno,
            StudentPhoto = s.StudentPhoto,
            Password = s.Password,
            StudentName = s.StudentName,
            Pincode = s.Pincode,
            Session = s.Session,
            Department = s.Department,
            Semester = s.Semester,
            Cgpa = s.Cgpa,
            Creationdate = s.Creationdate,
            UpdationDate = s.UpdationDate
        }).ToList();

        return studentDtos;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving all students");
        throw;
    }
}

        public async Task<IEnumerable<CourseEnrollmentPrintModel>> GetPrintableCourseEnrollmentDetailsAsync(int courseId)
{
    try
    {
        var enrollmentDetails = await (from ce in _context.Courseenrolls
                                       join c in _context.Courses on ce.Course equals c.Id
                                       join sess in _context.Sessions on ce.Session equals sess.Id
                                       join dept in _context.Departments on ce.Department equals dept.Id
                                       join lvl in _context.Levels on ce.Level equals lvl.Id
                                       join s in _context.Students on ce.StudentRegno equals s.StudentRegno
                                       join sem in _context.Semesters on ce.Semester equals sem.Id
                                       where ce.Course == courseId
                                       select new CourseEnrollmentPrintModel
                                       {
                                           CourseName = c.CourseName,
                                           CourseCode = c.CourseCode,
                                           CourseUnit = c.CourseUnit,
                                           SessionName = sess.SessionName,
                                           DepartmentName = dept.DepartmentName,
                                           LevelName = lvl.LevelName,
                                           EnrollDate = ce.EnrollDate,
                                           SemesterName = sem.SemesterName,
                                           StudentName = s.StudentName,
                                           StudentPhoto = s.StudentPhoto,
                                           StudentCgpa = s.Cgpa,
                                           StudentRegno = s.StudentRegno,
                                           StudentRegistrationDate = s.Creationdate
                                       }).ToListAsync();

        return enrollmentDetails;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error retrieving printable course enrollment details for course {courseId}");
        throw;
    }
}

        public async Task<SemesterModel> CreateSemesterAsync(string semesterName)
{
    if (string.IsNullOrWhiteSpace(semesterName))
    {
        _logger.LogWarning("CreateSemesterAsync called with null or empty semesterName");
        throw new ArgumentException("Semester name cannot be null or empty", nameof(semesterName));
    }

    try
    {
        var semester = new Semester
        {
            SemesterName = semesterName,
            CreationDate = DateTime.UtcNow,
            UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
        };

        await _context.Semesters.AddAsync(semester);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Semester '{semesterName}' created successfully with ID {semester.Id}");

        return new SemesterModel
        {
            Id = semester.Id,
            SemesterName = semester.SemesterName,
            CreationDate = semester.CreationDate,
            UpdationDate = semester.UpdationDate
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error creating semester '{semesterName}'");
        throw;
    }
}

        public async Task<bool> DeleteSemesterAsync(int semesterId)
{
    try
    {
        var semester = await _context.Semesters.FindAsync(semesterId);
        if (semester == null)
        {
            _logger.LogWarning($"Semester with ID {semesterId} not found");
            return false;
        }

        var hasDependentEnrollments = await _context.Courseenrolls
            .AnyAsync(ce => ce.Semester == semesterId);

        if (hasDependentEnrollments)
        {
            _logger.LogWarning($"Cannot delete semester {semesterId} because it has dependent course enrollments");
            return false;
        }

        _context.Semesters.Remove(semester);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Semester {semesterId} deleted successfully");
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error deleting semester {semesterId}");
        return false;
    }
}

        /// <summary>
/// Retrieves all semesters from the system.
/// </summary>
/// <returns>A collection of all semester DTOs.</returns>
public async Task<IEnumerable<SemesterModel>> GetAllSemestersAsync()
{
    try
    {
        _logger.LogInformation("Retrieving all semesters");
        
        var semesters = await _context.Semesters
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync();
        
        var semesterDtos = semesters.Select(s => new SemesterModel
        {
            Id = s.Id,
            SemesterName = s.SemesterName,
            CreationDate = s.CreationDate,
            UpdationDate = s.UpdationDate
        }).ToList();
        
        _logger.LogInformation("Retrieved {Count} semesters", semesterDtos.Count);
        return semesterDtos;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving all semesters");
        throw;
    }
}

        /// <summary>
/// Creates a new session in the system.
/// </summary>
/// <param name="sessionName">The name of the session to create.</param>
/// <returns>The created session DTO.</returns>
public async Task<SessionModel> CreateSessionAsync(string sessionName)
{
    try
    {
        if (string.IsNullOrWhiteSpace(sessionName))
        {
            throw new ArgumentException("Session name cannot be null or empty.", nameof(sessionName));
        }
        
        _logger.LogInformation("Creating new session with name: {SessionName}", sessionName);
        
        var session = new Session
        {
            SessionName = sessionName,
            CreationDate = DateTime.UtcNow
        };
        
        await _context.Sessions.AddAsync(session);
        await _context.SaveChangesAsync();
        
        var sessionModel = new SessionModel
        {
            Id = session.Id,
            SessionName = session.SessionName,
            CreationDate = session.CreationDate
        };
        
        _logger.LogInformation("Successfully created session with ID: {SessionId}", session.Id);
        return sessionModel;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error creating session with name: {SessionName}", sessionName);
        throw;
    }
}

        /// <summary>
/// Deletes a session from the system after checking for dependent records.
/// </summary>
/// <param name="id">The unique identifier of the session to delete.</param>
/// <returns>True if deletion was successful; false if dependencies exist or session not found.</returns>
public async Task<bool> DeleteSessionAsync(int id)
{
    try
    {
        _logger.LogInformation("Attempting to delete session with ID: {SessionId}", id);
        
        var session = await _context.Sessions.FindAsync(id);
        if (session == null)
        {
            _logger.LogWarning("Session with ID {SessionId} not found", id);
            return false;
        }
        
        // Check for dependent records in courseenrolls table
        var hasDependentEnrollments = await _context.Courseenrolls
            .AnyAsync(ce => ce.Session == id);
        
        if (hasDependentEnrollments)
        {
            _logger.LogWarning("Cannot delete session with ID {SessionId} - dependent course enrollments exist", id);
            return false;
        }
        
        _context.Sessions.Remove(session);
        await _context.SaveChangesAsync();
        
        _logger.LogInformation("Successfully deleted session with ID: {SessionId}", id);
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error deleting session with ID: {SessionId}", id);
        throw;
    }
}

        /// <summary>
/// Retrieves all sessions from the system.
/// </summary>
/// <returns>A collection of all session DTOs.</returns>
public async Task<IEnumerable<SessionModel>> GetAllSessionsAsync()
{
    try
    {
        _logger.LogInformation("Retrieving all sessions");
        
        var sessions = await _context.Sessions
            .AsNoTracking()
            .OrderBy(s => s.SessionName)
            .ToListAsync();
        
        var sessionDtos = sessions.Select(s => new SessionModel
        {
            Id = s.Id,
            SessionName = s.SessionName,
            CreationDate = s.CreationDate
        }).ToList();
        
        _logger.LogInformation("Retrieved {Count} sessions", sessionDtos.Count);
        return sessionDtos;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving all sessions");
        throw;
    }
}

        /// <summary>
/// Creates a new student in the system with basic registration information.
/// </summary>
/// <param name="studentName">The name of the student.</param>
/// <param name="studentRegno">The unique registration number of the student.</param>
/// <param name="password">The password for the student account.</param>
/// <param name="pincode">The PIN code for the student.</param>
/// <returns>The created student DTO.</returns>
public async Task<StudentModel> CreateStudentAsync(string studentName, string studentRegno, string password, string pincode)
{
    try
    {
        if (string.IsNullOrWhiteSpace(studentName))
        {
            throw new ArgumentException("Student name cannot be null or empty.", nameof(studentName));
        }
        if (string.IsNullOrWhiteSpace(studentRegno))
        {
            throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
        }
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ArgumentException("Password cannot be null or empty.", nameof(password));
        }
        if (string.IsNullOrWhiteSpace(pincode))
        {
            throw new ArgumentException("Pincode cannot be null or empty.", nameof(pincode));
        }
        
        _logger.LogInformation("Creating new student with registration number: {StudentRegno}", studentRegno);
        
        // Check if student already exists
        var existingStudent = await _context.Students.FindAsync(studentRegno);
        if (existingStudent != null)
        {
            throw new InvalidOperationException($"Student with registration number {studentRegno} already exists.");
        }
        
        var student = new Student
        {
            StudentRegno = studentRegno,
            StudentName = studentName,
            Password = password,
            Pincode = pincode,
            Creationdate = DateTime.UtcNow,
            StudentPhoto = string.Empty,
            Session = string.Empty,
            Department = string.Empty,
            Semester = string.Empty,
            Cgpa = 0.0m,
            UpdationDate = string.Empty
        };
        
        await _context.Students.AddAsync(student);
        await _context.SaveChangesAsync();
        
        var studentModel = new StudentModel
        {
            StudentRegno = student.StudentRegno,
            StudentName = student.StudentName,
            Password = student.Password,
            Pincode = student.Pincode,
            Creationdate = student.Creationdate,
            StudentPhoto = student.StudentPhoto,
            Session = student.Session,
            Department = student.Department,
            Semester = student.Semester,
            Cgpa = student.Cgpa,
            UpdationDate = student.UpdationDate
        };
        
        _logger.LogInformation("Successfully created student with registration number: {StudentRegno}", studentRegno);
        return studentModel;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error creating student with registration number: {StudentRegno}", studentRegno);
        throw;
    }
}

        /// <summary>
/// Retrieves all user log entries from the system.
/// </summary>
/// <returns>A collection of all user log DTOs ordered by login time descending.</returns>
public async Task<IEnumerable<UserlogModel>> GetAllUserlogsAsync()
{
    _logger.LogInformation("Retrieving all user logs");
    
    try
    {
        var userlogs = await _userlogRepository.GetAllAsync();
        
        var userlogDtos = userlogs.Select(ul => new UserlogModel
        {
            Id = ul.Id,
            StudentRegno = ul.StudentRegno,
            Userip = ul.Userip,
            LoginTime = ul.LoginTime,
            Logout = ul.Logout,
            Status = ul.Status
        }).ToList();
        
        _logger.LogInformation("Successfully retrieved {Count} user log entries", userlogDtos.Count);
        
        return userlogDtos;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error occurred while retrieving all user logs");
        throw;
    }
}
    }
}
