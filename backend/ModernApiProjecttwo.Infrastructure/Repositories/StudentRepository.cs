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
    /// Repository implementation for Student entity operations
    /// </summary>
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Retrieves a student by their registration number
        /// </summary>
        public async Task<Student?> GetByIdAsync(string studentRegno)
        {
            if (string.IsNullOrWhiteSpace(studentRegno))
                return null;

            return await _context.Students.FindAsync(studentRegno);
        }

        /// <summary>
        /// Retrieves all students from the database
        /// </summary>
        public async Task<IEnumerable<Student>> GetAllAsync()
        {
            return await _context.Students.ToListAsync();
        }

        /// <summary>
        /// Adds a new student to the database
        /// </summary>
        public async Task<Student> AddAsync(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return student;
        }

        /// <summary>
        /// Updates an existing student in the database
        /// </summary>
        public async Task<Student> UpdateAsync(Student student)
        {
            if (student == null)
                throw new ArgumentNullException(nameof(student));

            _context.Students.Update(student);
            await _context.SaveChangesAsync();
            return student;
        }

        /// <summary>
        /// Deletes a student from the database by their registration number
        /// </summary>
        public async Task<bool> DeleteAsync(string studentRegno)
        {
            if (string.IsNullOrWhiteSpace(studentRegno))
                return false;

            var student = await _context.Students.FindAsync(studentRegno);
            if (student == null)
                return false;

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}