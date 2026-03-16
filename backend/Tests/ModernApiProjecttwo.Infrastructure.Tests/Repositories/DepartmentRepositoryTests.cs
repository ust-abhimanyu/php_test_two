using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ModernApiProjecttwo.Domain.Entities;
using ModernApiProjecttwo.Infrastructure.Data;
using ModernApiProjecttwo.Infrastructure.Repositories;
using Xunit;

namespace ModernApiProjecttwo.Infrastructure.Tests.Repositories
{
    public class DepartmentRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WhenDepartmentExists_ReturnsDepartment()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var department = new Department
            {
                DepartmentName = "Computer Science",
                CreationDate = DateTime.UtcNow
            };

            context.Departments.Add(department);
            await context.SaveChangesAsync();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.GetByIdAsync(department.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(department.Id, result.Id);
            Assert.Equal("Computer Science", result.DepartmentName);
            Assert.Equal(department.CreationDate, result.CreationDate);

            connection.Close();
        }

        [Fact]
        public async Task GetByIdAsync_WhenDepartmentDoesNotExist_ReturnsNull()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WhenDepartmentsExist_ReturnsAllDepartmentsOrderedByName()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var departments = new List<Department>
            {
                new Department { DepartmentName = "Mathematics", CreationDate = DateTime.UtcNow },
                new Department { DepartmentName = "Computer Science", CreationDate = DateTime.UtcNow },
                new Department { DepartmentName = "Physics", CreationDate = DateTime.UtcNow }
            };

            context.Departments.AddRange(departments);
            await context.SaveChangesAsync();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            var resultList = result.ToList();
            Assert.Equal(3, resultList.Count);
            Assert.Equal("Computer Science", resultList[0].DepartmentName);
            Assert.Equal("Mathematics", resultList[1].DepartmentName);
            Assert.Equal("Physics", resultList[2].DepartmentName);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WhenNoDepartmentsExist_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithValidDepartment_AddsDepartmentAndReturnsIt()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);
            var department = new Department
            {
                DepartmentName = "Engineering",
                CreationDate = DateTime.UtcNow
            };

            // Act
            var result = await repository.AddAsync(department);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("Engineering", result.DepartmentName);

            var savedDepartment = await context.Departments.FindAsync(result.Id);
            Assert.NotNull(savedDepartment);
            Assert.Equal("Engineering", savedDepartment.DepartmentName);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithDefaultCreationDate_SetsCreationDateToUtcNow()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);
            var beforeAdd = DateTime.UtcNow;
            var department = new Department
            {
                DepartmentName = "Biology"
            };

            // Act
            var result = await repository.AddAsync(department);
            var afterAdd = DateTime.UtcNow;

            // Assert
            Assert.NotNull(result);
            Assert.True(result.CreationDate >= beforeAdd);
            Assert.True(result.CreationDate <= afterAdd);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithNullDepartment_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithValidDepartment_UpdatesDepartmentAndReturnsIt()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalDate = DateTime.UtcNow.AddDays(-1);
            var department = new Department
            {
                DepartmentName = "Chemistry",
                CreationDate = originalDate
            };

            context.Departments.Add(department);
            await context.SaveChangesAsync();

            var repository = new DepartmentRepository(context);
            var updatedDepartment = new Department
            {
                Id = department.Id,
                DepartmentName = "Advanced Chemistry",
                CreationDate = DateTime.UtcNow
            };

            // Act
            var result = await repository.UpdateAsync(updatedDepartment);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(department.Id, result.Id);
            Assert.Equal("Advanced Chemistry", result.DepartmentName);
            Assert.Equal(originalDate, result.CreationDate);

            var savedDepartment = await context.Departments.FindAsync(department.Id);
            Assert.NotNull(savedDepartment);
            Assert.Equal("Advanced Chemistry", savedDepartment.DepartmentName);
            Assert.Equal(originalDate, savedDepartment.CreationDate);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNullDepartment_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentDepartment_ThrowsInvalidOperationException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);
            var department = new Department
            {
                Id = 999,
                DepartmentName = "Non-existent Department",
                CreationDate = DateTime.UtcNow
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => repository.UpdateAsync(department));
            Assert.Contains("Department with ID 999 not found", exception.Message);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WhenDepartmentExists_DeletesDepartmentAndReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var department = new Department
            {
                DepartmentName = "History",
                CreationDate = DateTime.UtcNow
            };

            context.Departments.Add(department);
            await context.SaveChangesAsync();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.DeleteAsync(department.Id);

            // Assert
            Assert.True(result);

            var deletedDepartment = await context.Departments.FindAsync(department.Id);
            Assert.Null(deletedDepartment);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WhenDepartmentDoesNotExist_ReturnsFalse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.DeleteAsync(999);

            // Assert
            Assert.False(result);

            connection.Close();
        }

        [Fact]
        public void Constructor_WithNullContext_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new DepartmentRepository(null));
        }

        [Fact]
        public async Task GetByIdAsync_UsesAsNoTracking_DoesNotTrackEntity()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var department = new Department
            {
                DepartmentName = "Geography",
                CreationDate = DateTime.UtcNow
            };

            context.Departments.Add(department);
            await context.SaveChangesAsync();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.GetByIdAsync(department.Id);

            // Assert
            Assert.NotNull(result);
            var trackedEntities = context.ChangeTracker.Entries<Department>().ToList();
            Assert.DoesNotContain(trackedEntities, e => e.Entity.Id == result.Id && e.State != EntityState.Detached);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_UsesAsNoTracking_DoesNotTrackEntities()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var departments = new List<Department>
            {
                new Department { DepartmentName = "Art", CreationDate = DateTime.UtcNow },
                new Department { DepartmentName = "Music", CreationDate = DateTime.UtcNow }
            };

            context.Departments.AddRange(departments);
            await context.SaveChangesAsync();

            context.ChangeTracker.Clear();

            var repository = new DepartmentRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            var trackedEntities = context.ChangeTracker.Entries<Department>().Where(e => e.State != EntityState.Detached).ToList();
            Assert.Empty(trackedEntities);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithExistingCreationDate_PreservesCreationDate()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new DepartmentRepository(context);
            var specificDate = new DateTime(2023, 1, 15, 10, 30, 0, DateTimeKind.Utc);
            var department = new Department
            {
                DepartmentName = "Economics",
                CreationDate = specificDate
            };

            // Act
            var result = await repository.AddAsync(department);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(specificDate, result.CreationDate);

            connection.Close();
        }
    }
}
