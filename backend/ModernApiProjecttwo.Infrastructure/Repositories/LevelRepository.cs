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
    /// Repository implementation for Level entity operations
    /// </summary>
    public class LevelRepository : ILevelRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the LevelRepository class
        /// </summary>
        /// <param name="context">The application database context</param>
        public LevelRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves a level by its unique identifier
        /// </summary>
        /// <param name="id">The unique identifier of the level</param>
        /// <returns>The level entity if found, null otherwise</returns>
        public async Task<Level?> GetByIdAsync(int id)
        {
            return await _context.Levels.FindAsync(id);
        }

        /// <summary>
        /// Retrieves all levels from the database
        /// </summary>
        /// <returns>A collection of all level entities</returns>
        public async Task<IEnumerable<Level>> GetAllAsync()
        {
            return await _context.Levels
                .OrderBy(l => l.LevelName)
                .ToListAsync();
        }

        /// <summary>
        /// Adds a new level to the database
        /// </summary>
        /// <param name="level">The level entity to add</param>
        /// <returns>The added level entity with generated ID</returns>
        public async Task<Level> AddAsync(Level level)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            // Set creation date if not already set
            if (level.CreationDate == default)
            {
                level.CreationDate = DateTime.UtcNow;
            }

            await _context.Levels.AddAsync(level);
            await _context.SaveChangesAsync();
            
            return level;
        }

        /// <summary>
        /// Updates an existing level in the database
        /// </summary>
        /// <param name="level">The level entity with updated values</param>
        /// <returns>The updated level entity</returns>
        public async Task<Level> UpdateAsync(Level level)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level));
            }

            var existingLevel = await _context.Levels.FindAsync(level.Id);
            if (existingLevel == null)
            {
                throw new InvalidOperationException($"Level with ID {level.Id} not found.");
            }

            // Update properties
            existingLevel.LevelName = level.LevelName;
            // Note: CreationDate should not be updated

            _context.Levels.Update(existingLevel);
            await _context.SaveChangesAsync();
            
            return existingLevel;
        }

        /// <summary>
        /// Deletes a level from the database
        /// </summary>
        /// <param name="id">The unique identifier of the level to delete</param>
        /// <returns>True if deletion was successful, false otherwise</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            var level = await _context.Levels.FindAsync(id);
            if (level == null)
            {
                return false;
            }

            _context.Levels.Remove(level);
            await _context.SaveChangesAsync();
            
            return true;
        }
    }
}
