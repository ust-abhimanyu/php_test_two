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
    /// Repository implementation for Course entity operations
    /// </summary>
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves a course by its unique identifier
        /// </summary>
        /// <param name="id">The course identifier</param>
        /// <returns>The course entity if found, null otherwise</returns>
        public async Task<Course?> GetByIdAsync(int id)
        {
            return await _context.Courses.FindAsync(id);
        }

        /// <summary>
        /// Retrieves all courses from the system
        /// </summary>
        /// <returns>A collection of all courses</returns>
        public async Task<IEnumerable<Course>> GetAllAsync()
        {
            return await _context.Courses.ToListAsync();
        }

        /// <summary>
        /// Adds a new course to the system
        /// </summary>
        /// <param name="course">The course entity to add</param>
        /// <returns>The added course entity with generated identifier</returns>
        public async Task<Course> AddAsync(Course course)
        {
            if (course == null)
                throw new ArgumentNullException(nameof(course));

            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
            return course;
        }

        /// <summary>
        /// Updates an existing course in the system
        /// </summary>
        /// <param name="course">The course entity with updated values</param>
        /// <returns>The updated course entity</returns>
        public async Task<Course> UpdateAsync(Course course)
        {
            if (course == null)
                throw new ArgumentNullException(nameof(course));

            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
            return course;
        }

        /// <summary>
        /// Deletes a course from the system
        /// </summary>
        /// <param name="id">The identifier of the course to delete</param>
        /// <returns>True if deletion was successful, false otherwise</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return false;

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Retrieves a course by its course code
        /// </summary>
        /// <param name="courseCode">The unique course code</param>
        /// <returns>The course entity if found, null otherwise</returns>
        public async Task<Course?> GetByCourseCodeAsync(string courseCode)
        {
            if (string.IsNullOrWhiteSpace(courseCode))
                return null;

            return await _context.Courses
                .FirstOrDefaultAsync(c => c.CourseCode == courseCode);
        }

        /// <summary>
        /// Retrieves courses with available seats
        /// </summary>
        /// <returns>A collection of courses that have available enrollment seats</returns>
        public async Task<IEnumerable<Course>> GetCoursesWithAvailableSeatsAsync()
        {
            var coursesWithEnrollmentCounts = await _context.Courses
                .Select(c => new
                {
                    Course = c,
                    EnrollmentCount = _context.Courseenrolls.Count(ce => ce.Course == c.Id)
                })
                .Where(x => x.EnrollmentCount < x.Course.NoofSeats)
                .Select(x => x.Course)
                .ToListAsync();

            return coursesWithEnrollmentCounts;
        }

        /// <summary>
        /// Checks if a course has available seats for enrollment
        /// </summary>
        /// <param name="id">The course identifier</param>
        /// <returns>True if seats are available, false otherwise</returns>
        public async Task<bool> HasAvailableSeatsAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
                return false;

            var enrollmentCount = await _context.Courseenrolls
                .CountAsync(ce => ce.Course == id);

            return enrollmentCount < course.NoofSeats;
        }

        /// <summary>
        /// Gets the current enrollment count for a course
        /// </summary>
        /// <param name="id">The course identifier</param>
        /// <returns>The number of students currently enrolled in the course</returns>
        public async Task<int> GetEnrollmentCountAsync(int id)
        {
            return await _context.Courseenrolls
                .CountAsync(ce => ce.Course == id);
        }
    }
}
