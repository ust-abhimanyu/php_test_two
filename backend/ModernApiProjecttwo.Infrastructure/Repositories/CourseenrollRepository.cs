using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ModernApiProjecttwo.Domain.Entities;
using ModernApiProjecttwo.Domain.Repositories;
using ModernApiProjecttwo.Infrastructure.Data;

namespace ModernApiProjecttwo.Infrastructure.Repositories
{
    /// <summary>
    /// Repository implementation for managing Course Enrollment entities.
    /// Provides asynchronous CRUD operations and specialized queries for course enrollment records.
    /// </summary>
    public class CourseenrollRepository : ICourseenrollRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the CourseenrollRepository class.
        /// </summary>
        /// <param name="context">The application database context.</param>
        public CourseenrollRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves a course enrollment by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the course enrollment.</param>
        /// <returns>The course enrollment entity if found; otherwise, null.</returns>
        public async Task<Courseenroll?> GetByIdAsync(int id)
        {
            return await _context.Set<Courseenroll>().FindAsync(id);
        }

        /// <summary>
        /// Retrieves all course enrollments from the system.
        /// </summary>
        /// <returns>A collection of all course enrollment entities.</returns>
        public async Task<IEnumerable<Courseenroll>> GetAllAsync()
        {
            return await _context.Set<Courseenroll>().ToListAsync();
        }

        /// <summary>
        /// Adds a new course enrollment to the system.
        /// </summary>
        /// <param name="courseenroll">The course enrollment entity to add.</param>
        /// <returns>The added course enrollment entity with generated identifier.</returns>
        public async Task<Courseenroll> AddAsync(Courseenroll courseenroll)
        {
            if (courseenroll == null)
            {
                throw new ArgumentNullException(nameof(courseenroll));
            }

            await _context.Set<Courseenroll>().AddAsync(courseenroll);
            await _context.SaveChangesAsync();
            return courseenroll;
        }

        /// <summary>
        /// Updates an existing course enrollment in the system.
        /// </summary>
        /// <param name="courseenroll">The course enrollment entity with updated information.</param>
        /// <returns>The updated course enrollment entity.</returns>
        public async Task<Courseenroll> UpdateAsync(Courseenroll courseenroll)
        {
            if (courseenroll == null)
            {
                throw new ArgumentNullException(nameof(courseenroll));
            }

            _context.Set<Courseenroll>().Update(courseenroll);
            await _context.SaveChangesAsync();
            return courseenroll;
        }

        /// <summary>
        /// Deletes a course enrollment from the system by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the course enrollment to delete.</param>
        /// <returns>True if the deletion was successful; otherwise, false.</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            var courseenroll = await _context.Set<Courseenroll>().FindAsync(id);
            if (courseenroll == null)
            {
                return false;
            }

            _context.Set<Courseenroll>().Remove(courseenroll);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Retrieves all course enrollments for a specific student.
        /// </summary>
        /// <param name="studentRegno">The student registration number.</param>
        /// <returns>A collection of course enrollment entities for the specified student.</returns>
        public async Task<IEnumerable<Courseenroll>> GetByStudentRegnoAsync(string studentRegno)
        {
            if (string.IsNullOrWhiteSpace(studentRegno))
            {
                throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
            }

            return await _context.Set<Courseenroll>()
                .Where(ce => ce.StudentRegno == studentRegno)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves all course enrollments for a specific course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>A collection of course enrollment entities for the specified course.</returns>
        public async Task<IEnumerable<Courseenroll>> GetByCourseIdAsync(int courseId)
        {
            return await _context.Set<Courseenroll>()
                .Where(ce => ce.Course == courseId)
                .ToListAsync();
        }

        /// <summary>
        /// Checks if a student is already enrolled in a specific course for a given session and semester.
        /// </summary>
        /// <param name="studentRegno">The student registration number.</param>
        /// <param name="courseId">The course identifier.</param>
        /// <param name="sessionId">The session identifier.</param>
        /// <param name="semesterId">The semester identifier.</param>
        /// <returns>True if the student is already enrolled; otherwise, false.</returns>
        public async Task<bool> IsStudentEnrolledAsync(string studentRegno, int courseId, int sessionId, int semesterId)
        {
            if (string.IsNullOrWhiteSpace(studentRegno))
            {
                throw new ArgumentException("Student registration number cannot be null or empty.", nameof(studentRegno));
            }

            return await _context.Set<Courseenroll>()
                .AnyAsync(ce => ce.StudentRegno == studentRegno 
                    && ce.Course == courseId 
                    && ce.Session == sessionId 
                    && ce.Semester == semesterId);
        }

        /// <summary>
        /// Gets the count of enrollments for a specific course.
        /// </summary>
        /// <param name="courseId">The course identifier.</param>
        /// <returns>The number of students enrolled in the course.</returns>
        public async Task<int> GetEnrollmentCountByCourseAsync(int courseId)
        {
            return await _context.Set<Courseenroll>()
                .CountAsync(ce => ce.Course == courseId);
        }

        /// <summary>
        /// Retrieves course enrollments filtered by session, department, level, and semester.
        /// </summary>
        /// <param name="sessionId">The session identifier.</param>
        /// <param name="departmentId">The department identifier.</param>
        /// <param name="levelId">The level identifier.</param>
        /// <param name="semesterId">The semester identifier.</param>
        /// <returns>A collection of filtered course enrollment entities.</returns>
        public async Task<IEnumerable<Courseenroll>> GetByAcademicContextAsync(int sessionId, int departmentId, int levelId, int semesterId)
        {
            return await _context.Set<Courseenroll>()
                .Where(ce => ce.Session == sessionId 
                    && ce.Department == departmentId 
                    && ce.Level == levelId 
                    && ce.Semester == semesterId)
                .ToListAsync();
        }
    }
}
