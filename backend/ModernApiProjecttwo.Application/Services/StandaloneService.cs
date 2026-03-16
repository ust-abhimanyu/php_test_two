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
    public class StandaloneService : IStandaloneService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<StandaloneService> _logger;

        public StandaloneService(ApplicationDbContext context, ILogger<StandaloneService> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
/// Validates if the provided password matches the student's current password.
/// </summary>
/// <param name="studentRegno">The student registration number.</param>
/// <param name="password">The password to validate.</param>
/// <returns>True if password matches; otherwise, false.</returns>
public async Task<bool> ValidateStudentPasswordAsync(string studentRegno, string password)
{
    if (string.IsNullOrWhiteSpace(studentRegno) || string.IsNullOrWhiteSpace(password))
    {
        return false;
    }

    try
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno && s.Password == password);

        return student != null;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error validating student password for registration number: {StudentRegno}", studentRegno);
        return false;
    }
}

        /// <summary>
/// Updates the student's password.
/// </summary>
/// <param name="studentRegno">The student registration number.</param>
/// <param name="newPassword">The new password to set.</param>
/// <returns>True if password was updated successfully; otherwise, false.</returns>
public async Task<bool> UpdateStudentPasswordAsync(string studentRegno, string newPassword)
{
    if (string.IsNullOrWhiteSpace(studentRegno) || string.IsNullOrWhiteSpace(newPassword))
    {
        return false;
    }

    try
    {
        var student = await _context.Students.FindAsync(studentRegno);
        if (student == null)
        {
            _logger.LogWarning("Student not found for registration number: {StudentRegno}", studentRegno);
            return false;
        }

        student.Password = newPassword;
        student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        _context.Students.Update(student);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Password updated successfully for student: {StudentRegno}", studentRegno);
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error updating password for student: {StudentRegno}", studentRegno);
        return false;
    }
}

        /// <summary>
/// Checks if a student is already enrolled in a specific course.
/// </summary>
/// <param name="courseId">The course identifier.</param>
/// <param name="studentRegno">The student registration number.</param>
/// <returns>True if student is enrolled in the course; otherwise, false.</returns>
public async Task<bool> IsStudentEnrolledInCourseAsync(int courseId, string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        return false;
    }

    try
    {
        var enrollment = await _context.Courseenrolls
            .AsNoTracking()
            .FirstOrDefaultAsync(ce => ce.Course == courseId && ce.StudentRegno == studentRegno);

        return enrollment != null;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error checking enrollment for course {CourseId} and student {StudentRegno}", courseId, studentRegno);
        return false;
    }
}

        /// <summary>
/// Gets the total number of students enrolled in a specific course.
/// </summary>
/// <param name="courseId">The course identifier.</param>
/// <returns>The count of enrolled students.</returns>
public async Task<int> GetCourseEnrollmentCountAsync(int courseId)
{
    try
    {
        var count = await _context.Courseenrolls
            .AsNoTracking()
            .CountAsync(ce => ce.Course == courseId);

        return count;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error getting enrollment count for course: {CourseId}", courseId);
        return 0;
    }
}

        /// <summary>
/// Gets the number of available seats for a specific course.
/// </summary>
/// <param name="courseId">The course identifier.</param>
/// <returns>The number of available seats, or 0 if course not found or no seats available.</returns>
public async Task<int> GetCourseAvailableSeatsAsync(int courseId)
{
    try
    {
        var course = await _context.Courses
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == courseId);

        if (course == null)
        {
            _logger.LogWarning("Course not found: {CourseId}", courseId);
            return 0;
        }

        var enrollmentCount = await _context.Courseenrolls
            .AsNoTracking()
            .CountAsync(ce => ce.Course == courseId);

        var availableSeats = course.NoofSeats - enrollmentCount;
        return availableSeats > 0 ? availableSeats : 0;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error getting available seats for course: {CourseId}", courseId);
        return 0;
    }
}

        /// <summary>
/// Retrieves detailed course enrollment history for a specific student.
/// Joins courseenrolls with course, session, department, level, and semester tables.
/// </summary>
/// <param name="studentRegno">The student registration number.</param>
/// <returns>A collection of course enrollment details with related entity information.</returns>
public async Task<IEnumerable<CourseenrollModel>> GetCourseenrollsDetailsFromEnrollHistoryAsync(string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        _logger.LogWarning("GetCourseenrollsDetailsFromEnrollHistoryAsync called with null or empty studentRegno");
        return Enumerable.Empty<CourseenrollModel>();
    }

    try
    {
        var enrollmentDetails = await (from ce in _context.Courseenrolls
                                       join c in _context.Courses on ce.Course equals c.Id
                                       join sess in _context.Sessions on ce.Session equals sess.Id
                                       join dept in _context.Departments on ce.Department equals dept.Id
                                       join lvl in _context.Levels on ce.Level equals lvl.Id
                                       join sem in _context.Semesters on ce.Semester equals sem.Id
                                       where ce.StudentRegno == studentRegno
                                       select new CourseenrollModel
                                       {
                                           Id = ce.Id,
                                           StudentRegno = ce.StudentRegno,
                                           Pincode = ce.Pincode,
                                           Session = ce.Session,
                                           Department = ce.Department,
                                           Level = ce.Level,
                                           Semester = ce.Semester,
                                           Course = ce.Course,
                                           EnrollDate = ce.EnrollDate
                                       }).ToListAsync();

        return enrollmentDetails;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving enrollment history for student {StudentRegno}", studentRegno);
        throw;
    }
}

        /// <summary>
/// Creates a new course enrollment record for a student.
/// Validates student existence and prevents duplicate enrollments.
/// </summary>
/// <param name="model">The course enrollment model containing enrollment details.</param>
/// <returns>The created course enrollment DTO.</returns>
public async Task<CourseenrollModel> CreateCourseenrollAsync(CourseEnrollModel model)
{
    if (model == null)
    {
        throw new ArgumentNullException(nameof(model));
    }

    if (string.IsNullOrWhiteSpace(model.StudentRegno))
    {
        throw new ArgumentException("Student registration number is required.", nameof(model));
    }

    try
    {
        // Verify student exists
        var student = await _context.Students.FindAsync(model.StudentRegno);
        if (student == null)
        {
            throw new InvalidOperationException($"Student with registration number {model.StudentRegno} not found.");
        }

        // Check for duplicate enrollment
        var existingEnrollment = await _context.Courseenrolls
            .AnyAsync(ce => ce.StudentRegno == model.StudentRegno
                && ce.Course == model.Course
                && ce.Session == model.Session
                && ce.Semester == model.Semester);

        if (existingEnrollment)
        {
            throw new InvalidOperationException("Student is already enrolled in this course for the specified session and semester.");
        }

        // Check course seat availability
        var course = await _context.Courses.FindAsync(model.Course);
        if (course != null)
        {
            var enrollmentCount = await _context.Courseenrolls.CountAsync(ce => ce.Course == model.Course);
            if (enrollmentCount >= course.NoofSeats)
            {
                throw new InvalidOperationException("No available seats for this course.");
            }
        }

        var courseenroll = new Courseenroll
        {
            StudentRegno = model.StudentRegno,
            Pincode = model.Pincode ?? string.Empty,
            Session = model.Session ?? 0,
            Department = model.Department ?? 0,
            Level = model.Level ?? 0,
            Course = model.Course ?? 0,
            Semester = model.Semester ?? 0,
            EnrollDate = DateTime.UtcNow
        };

        await _context.Courseenrolls.AddAsync(courseenroll);
        await _context.SaveChangesAsync();

        return new CourseenrollModel
        {
            Id = courseenroll.Id,
            StudentRegno = courseenroll.StudentRegno,
            Pincode = courseenroll.Pincode,
            Session = courseenroll.Session,
            Department = courseenroll.Department,
            Level = courseenroll.Level,
            Semester = courseenroll.Semester,
            Course = courseenroll.Course,
            EnrollDate = courseenroll.EnrollDate
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error creating course enrollment for student {StudentRegno}", model.StudentRegno);
        throw;
    }
}

        /// <summary>
/// Retrieves a student by their registration number.
/// </summary>
/// <param name="studentRegno">The student registration number.</param>
/// <returns>The student DTO if found; otherwise, null.</returns>
public async Task<StudentModel?> GetStudentByRegnoAsync(string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        _logger.LogWarning("GetStudentByRegnoAsync called with null or empty studentRegno");
        return null;
    }

    try
    {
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
        _logger.LogError(ex, "Error retrieving student with registration number {StudentRegno}", studentRegno);
        throw;
    }
}

        /// <summary>
/// Retrieves all academic sessions from the system.
/// </summary>
/// <returns>A collection of all session DTOs.</returns>
public async Task<IEnumerable<SessionModel>> GetAllSessionsAsync()
{
    try
    {
        var sessions = await _context.Sessions
            .AsNoTracking()
            .OrderBy(s => s.SessionName)
            .Select(s => new SessionModel
            {
                Id = s.Id,
                SessionName = s.SessionName,
                CreationDate = s.CreationDate
            })
            .ToListAsync();

        return sessions;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving all sessions");
        throw;
    }
}

        /// <summary>
/// Retrieves all departments from the system.
/// </summary>
/// <returns>A collection of all department DTOs.</returns>
public async Task<IEnumerable<DepartmentModel>> GetAllDepartmentsAsync()
{
    try
    {
        var departments = await _context.Departments
            .AsNoTracking()
            .OrderBy(d => d.DepartmentName)
            .Select(d => new DepartmentModel
            {
                Id = d.Id,
                DepartmentName = d.DepartmentName,
                CreationDate = d.CreationDate
            })
            .ToListAsync();

        return departments;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error retrieving all departments");
        throw;
    }
}

        /// <summary>
/// Retrieves all levels available for course enrollment.
/// </summary>
/// <returns>A collection of all level DTOs.</returns>
public async Task<IEnumerable<LevelModel>> GetAllLevelsForEnrollmentAsync()
{
    _logger.LogInformation("Retrieving all levels for enrollment");
    
    var levels = await _context.Levels
        .AsNoTracking()
        .OrderBy(l => l.LevelName)
        .ToListAsync();
    
    var levelDtos = levels.Select(l => new LevelModel
    {
        Id = l.Id,
        LevelName = l.LevelName,
        CreationDate = l.CreationDate
    }).ToList();
    
    _logger.LogInformation("Retrieved {Count} levels for enrollment", levelDtos.Count);
    return levelDtos;
}

        /// <summary>
/// Retrieves all semesters available for course enrollment.
/// </summary>
/// <returns>A collection of all semester DTOs.</returns>
public async Task<IEnumerable<SemesterModel>> GetAllSemestersForEnrollmentAsync()
{
    _logger.LogInformation("Retrieving all semesters for enrollment");
    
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
    
    _logger.LogInformation("Retrieved {Count} semesters for enrollment", semesterDtos.Count);
    return semesterDtos;
}

        /// <summary>
/// Retrieves all courses available for enrollment.
/// </summary>
/// <returns>A collection of all course DTOs.</returns>
public async Task<IEnumerable<CourseModel>> GetAllCoursesForEnrollmentAsync()
{
    _logger.LogInformation("Retrieving all courses for enrollment");
    
    var courses = await _context.Courses
        .AsNoTracking()
        .OrderBy(c => c.CourseName)
        .ToListAsync();
    
    var courseDtos = courses.Select(c => new CourseModel
    {
        Id = c.Id,
        CourseCode = c.CourseCode,
        CourseName = c.CourseName,
        CourseUnit = c.CourseUnit,
        NoofSeats = c.NoofSeats,
        CreationDate = c.CreationDate,
        UpdationDate = c.UpdationDate
    }).ToList();
    
    _logger.LogInformation("Retrieved {Count} courses for enrollment", courseDtos.Count);
    return courseDtos;
}

        /// <summary>
/// Authenticates a student using registration number and password.
/// </summary>
/// <param name="regno">The student registration number.</param>
/// <param name="password">The student password.</param>
/// <returns>The authenticated student DTO if credentials are valid; otherwise, null.</returns>
public async Task<StudentModel?> AuthenticateStudentAsync(string regno, string password)
{
    if (string.IsNullOrWhiteSpace(regno) || string.IsNullOrWhiteSpace(password))
    {
        _logger.LogWarning("Authentication attempt with empty credentials");
        return null;
    }
    
    _logger.LogInformation("Authenticating student with regno: {Regno}", regno);
    
    var student = await _context.Students
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.StudentRegno == regno && s.Password == password);
    
    if (student == null)
    {
        _logger.LogWarning("Authentication failed for student regno: {Regno}", regno);
        return null;
    }
    
    var studentModel = new StudentModel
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
    
    _logger.LogInformation("Student authenticated successfully: {Regno}", regno);
    return studentModel;
}

        /// <summary>
/// Creates a user login log entry for tracking student authentication.
/// </summary>
/// <param name="studentRegno">The student registration number.</param>
/// <param name="userIp">The user's IP address as byte array.</param>
/// <param name="status">The login status (e.g., 1 for success, 0 for failure).</param>
/// <returns>The created user log DTO.</returns>
public async Task<UserlogModel> CreateUserLoginLogAsync(string studentRegno, byte[] userIp, int status)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
    }
    
    _logger.LogInformation("Creating login log for student: {Regno}, Status: {Status}", studentRegno, status);
    
    var userlog = new Userlog
    {
        StudentRegno = studentRegno,
        Userip = userIp ?? new byte[0],
        LoginTime = DateTime.UtcNow,
        Logout = null,
        Status = status
    };
    
    await _context.Userlogs.AddAsync(userlog);
    await _context.SaveChangesAsync();
    
    var userlogModel = new UserlogModel
    {
        Id = userlog.Id,
        StudentRegno = userlog.StudentRegno,
        Userip = userlog.Userip,
        LoginTime = userlog.LoginTime,
        Logout = userlog.Logout,
        Status = userlog.Status
    };
    
    _logger.LogInformation("Login log created with ID: {Id} for student: {Regno}", userlogModel.Id, studentRegno);
    return userlogModel;
}

        /// <summary>
/// Updates the logout timestamp for a student's user log entry.
/// </summary>
/// <param name="studentRegno">The student registration number.</param>
/// <param name="logoutDate">The logout date and time.</param>
/// <returns>True if the update was successful; otherwise, false.</returns>
public async Task<bool> UpdateUserlogLogoutAsync(string studentRegno, DateTime logoutDate)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        _logger.LogWarning("UpdateUserlogLogoutAsync called with null or empty studentRegno");
        return false;
    }

    try
    {
        var userlog = await _context.Userlogs
            .Where(u => u.StudentRegno == studentRegno && string.IsNullOrEmpty(u.Logout))
            .OrderByDescending(u => u.LoginTime)
            .FirstOrDefaultAsync();

        if (userlog == null)
        {
            _logger.LogWarning($"No active user log found for student {studentRegno}");
            return false;
        }

        userlog.Logout = logoutDate.ToString("yyyy-MM-dd HH:mm:ss");
        _context.Userlogs.Update(userlog);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Successfully updated logout time for student {studentRegno}");
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error updating logout time for student {studentRegno}");
        return false;
    }
}

        /// <summary>
/// Updates a student's profile information including name, photo, and CGPA.
/// </summary>
/// <param name="studentRegno">The student registration number.</param>
/// <param name="studentName">The updated student name.</param>
/// <param name="studentPhoto">The updated student photo path.</param>
/// <param name="cgpa">The updated CGPA.</param>
/// <returns>True if the update was successful; otherwise, false.</returns>
public async Task<bool> UpdateStudentProfileAsync(string studentRegno, string studentName, string studentPhoto, decimal cgpa)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        _logger.LogWarning("UpdateStudentProfileAsync called with null or empty studentRegno");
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

        student.StudentName = studentName;
        student.StudentPhoto = studentPhoto;
        student.Cgpa = cgpa;
        student.UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");

        _context.Students.Update(student);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Successfully updated profile for student {studentRegno}");
        return true;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error updating profile for student {studentRegno}");
        return false;
    }
}

        /// <summary>
/// Retrieves a student by their registration number.
/// </summary>
/// <param name="studentRegno">The student registration number.</param>
/// <returns>The student model if found; otherwise, null.</returns>
public async Task<StudentModel?> GetStudentByRegnoAsync(string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        _logger.LogWarning("GetStudentByRegnoAsync called with null or empty studentRegno");
        return null;
    }

    try
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.StudentRegno == studentRegno);

        if (student == null)
        {
            _logger.LogInformation($"Student with registration number {studentRegno} not found");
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
        _logger.LogError(ex, $"Error retrieving student {studentRegno}");
        return null;
    }
}

        /// <summary>
/// Retrieves a student by their pincode for verification purposes.
/// </summary>
/// <param name="pincode">The student's pincode.</param>
/// <returns>The student model if found; otherwise, null.</returns>
public async Task<StudentModel?> GetStudentByPincodeAsync(string pincode)
{
    if (string.IsNullOrWhiteSpace(pincode))
    {
        _logger.LogWarning("GetStudentByPincodeAsync called with null or empty pincode");
        return null;
    }

    try
    {
        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Pincode == pincode);

        if (student == null)
        {
            _logger.LogInformation($"Student with pincode {pincode} not found");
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
        _logger.LogError(ex, $"Error retrieving student by pincode");
        return null;
    }
}

        /// <summary>
/// Retrieves detailed course enrollment information for printing purposes.
/// </summary>
/// <param name="studentRegno">The student registration number.</param>
/// <returns>A DTO containing all enrollment details for printing; otherwise, null.</returns>
public async Task<CourseEnrollmentPrintModel?> GetPrintableCourseEnrollmentDetailsAsync(string studentRegno)
{
    if (string.IsNullOrWhiteSpace(studentRegno))
    {
        _logger.LogWarning("GetPrintableCourseEnrollmentDetailsAsync called with null or empty studentRegno");
        return null;
    }

    try
    {
        var enrollmentDetails = await (from ce in _context.Courseenrolls
                                       join c in _context.Courses on ce.Course equals c.Id
                                       join sess in _context.Sessions on ce.Session equals sess.Id
                                       join dept in _context.Departments on ce.Department equals dept.Id
                                       join lvl in _context.Levels on ce.Level equals lvl.Id
                                       join s in _context.Students on ce.StudentRegno equals s.StudentRegno
                                       join sem in _context.Semesters on ce.Semester equals sem.Id
                                       where ce.StudentRegno == studentRegno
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
                                           Cgpa = s.Cgpa,
                                           StudentRegistrationDate = s.Creationdate
                                       })
                                       .FirstOrDefaultAsync();

        if (enrollmentDetails == null)
        {
            _logger.LogInformation($"No enrollment details found for student {studentRegno}");
        }

        return enrollmentDetails;
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, $"Error retrieving printable enrollment details for student {studentRegno}");
        return null;
    }
}

    }
}
