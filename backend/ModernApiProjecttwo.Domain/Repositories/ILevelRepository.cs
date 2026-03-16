using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProjecttwo.Domain.Entities;

namespace ModernApiProjecttwo.Domain.Repositories
{
    /// <summary>
    /// Repository interface for Level entity operations
    /// </summary>
    public interface ILevelRepository
    {
        /// <summary>
        /// Retrieves a level by its unique identifier
        /// </summary>
        /// <param name="id">The unique identifier of the level</param>
        /// <returns>The level entity if found, null otherwise</returns>
        Task<Level?> GetByIdAsync(int id);

        /// <summary>
        /// Retrieves all levels from the database
        /// </summary>
        /// <returns>A collection of all level entities</returns>
        Task<IEnumerable<Level>> GetAllAsync();

        /// <summary>
        /// Adds a new level to the database
        /// </summary>
        /// <param name="level">The level entity to add</param>
        /// <returns>The added level entity with generated ID</returns>
        Task<Level> AddAsync(Level level);

        /// <summary>
        /// Updates an existing level in the database
        /// </summary>
        /// <param name="level">The level entity with updated values</param>
        /// <returns>The updated level entity</returns>
        Task<Level> UpdateAsync(Level level);

        /// <summary>
        /// Deletes a level from the database
        /// </summary>
        /// <param name="id">The unique identifier of the level to delete</param>
        /// <returns>True if deletion was successful, false otherwise</returns>
        Task<bool> DeleteAsync(int id);
    }
}
