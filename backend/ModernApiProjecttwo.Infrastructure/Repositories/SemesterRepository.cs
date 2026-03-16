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
    /// Repository implementation for Semester entity operations.
    /// Provides asynchronous methods for CRUD operations on semester data using Entity Framework Core.
    /// </summary>
    public class SemesterRepository : ISemesterRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the SemesterRepository class.
        /// </summary>
        /// <param name="context">The application database context.</param>
        public SemesterRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves a semester by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the semester.</param>
        /// <returns>The semester entity if found; otherwise, null.</returns>
        public async Task<Semester?> GetByIdAsync(int id)
        {
            return await _context.Semesters
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        /// <summary>
        /// Retrieves all semesters from the repository.
        /// </summary>
        /// <returns>A collection of all semester entities.</returns>
        public async Task<IEnumerable<Semester>> GetAllAsync()
        {
            return await _context.Semesters
                .AsNoTracking()
                .OrderBy(s => s.Id)
                .ToListAsync();
        }

        /// <summary>
        /// Adds a new semester to the repository.
        /// </summary>
        /// <param name="semester">The semester entity to add.</param>
        /// <returns>The added semester entity with generated identifier.</returns>
        public async Task<Semester> AddAsync(Semester semester)
        {
            if (semester == null)
            {
                throw new ArgumentNullException(nameof(semester));
            }

            await _context.Semesters.AddAsync(semester);
            await _context.SaveChangesAsync();
            
            return semester;
        }

        /// <summary>
        /// Updates an existing semester in the repository.
        /// </summary>
        /// <param name="semester">The semester entity with updated values.</param>
        /// <returns>The updated semester entity.</returns>
        public async Task<Semester> UpdateAsync(Semester semester)
        {
            if (semester == null)
            {
                throw new ArgumentNullException(nameof(semester));
            }

            var existingSemester = await _context.Semesters
                .FirstOrDefaultAsync(s => s.Id == semester.Id);

            if (existingSemester == null)
            {
                throw new InvalidOperationException($"Semester with ID {semester.Id} not found.");
            }

            existingSemester.SemesterName = semester.SemesterName;
            existingSemester.CreationDate = semester.CreationDate;
            existingSemester.UpdationDate = semester.UpdationDate;

            _context.Semesters.Update(existingSemester);
            await _context.SaveChangesAsync();
            
            return existingSemester;
        }

        /// <summary>
        /// Deletes a semester from the repository by its identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the semester to delete.</param>
        /// <returns>True if the deletion was successful; otherwise, false.</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            var semester = await _context.Semesters
                .FirstOrDefaultAsync(s => s.Id == id);

            if (semester == null)
            {
                return false;
            }

            _context.Semesters.Remove(semester);
            await _context.SaveChangesAsync();
            
            return true;
        }
    }
}
