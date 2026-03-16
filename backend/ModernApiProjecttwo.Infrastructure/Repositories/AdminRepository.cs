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
    /// Repository implementation for Admin entity operations.
    /// Provides data access methods for managing administrator accounts.
    /// </summary>
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the AdminRepository class.
        /// </summary>
        /// <param name="context">The database context for data access.</param>
        public AdminRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves an admin by their unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the admin.</param>
        /// <returns>The admin entity if found; otherwise, null.</returns>
        public async Task<Admin?> GetByIdAsync(int id)
        {
            return await _context.Admins.FindAsync(id);
        }

        /// <summary>
        /// Retrieves all admins from the database.
        /// </summary>
        /// <returns>A collection of all admin entities.</returns>
        public async Task<IEnumerable<Admin>> GetAllAsync()
        {
            return await _context.Admins
                .OrderBy(a => a.Username)
                .ToListAsync();
        }

        /// <summary>
        /// Adds a new admin to the database.
        /// </summary>
        /// <param name="admin">The admin entity to add.</param>
        /// <returns>The added admin entity with generated identifier.</returns>
        public async Task<Admin> AddAsync(Admin admin)
        {
            if (admin == null)
            {
                throw new ArgumentNullException(nameof(admin));
            }

            // Set creation and updation dates
            admin.CreationDate = DateTime.UtcNow;
            admin.UpdationDate = DateTime.UtcNow;

            await _context.Admins.AddAsync(admin);
            await _context.SaveChangesAsync();

            return admin;
        }

        /// <summary>
        /// Updates an existing admin in the database.
        /// </summary>
        /// <param name="admin">The admin entity with updated values.</param>
        /// <returns>The updated admin entity.</returns>
        public async Task<Admin> UpdateAsync(Admin admin)
        {
            if (admin == null)
            {
                throw new ArgumentNullException(nameof(admin));
            }

            var existingAdmin = await _context.Admins.FindAsync(admin.Id);
            if (existingAdmin == null)
            {
                throw new InvalidOperationException($"Admin with ID {admin.Id} not found.");
            }

            // Update properties
            existingAdmin.Username = admin.Username;
            existingAdmin.Password = admin.Password;
            existingAdmin.UpdationDate = DateTime.UtcNow;

            _context.Admins.Update(existingAdmin);
            await _context.SaveChangesAsync();

            return existingAdmin;
        }

        /// <summary>
        /// Deletes an admin from the database by their identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the admin to delete.</param>
        /// <returns>True if the deletion was successful; otherwise, false.</returns>
        public async Task<bool> DeleteAsync(int id)
        {
            var admin = await _context.Admins.FindAsync(id);
            if (admin == null)
            {
                return false;
            }

            _context.Admins.Remove(admin);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}