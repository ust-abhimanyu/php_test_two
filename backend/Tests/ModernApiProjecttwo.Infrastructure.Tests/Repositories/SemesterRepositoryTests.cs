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
    public class SemesterRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsSemester()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            context.Semesters.Add(semester);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.GetByIdAsync(semester.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(semester.Id, result.Id);
            Assert.Equal(semester.SemesterName, result.SemesterName);
            Assert.Equal(semester.CreationDate, result.CreationDate);
            Assert.Equal(semester.UpdationDate, result.UpdationDate);

            connection.Close();
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithNoSemesters_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleSemesters_ReturnsAllSemestersOrderedById()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var semester1 = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            var semester2 = new Semester
            {
                SemesterName = "Spring 2025",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            var semester3 = new Semester
            {
                SemesterName = "Summer 2025",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            context.Semesters.AddRange(semester1, semester2, semester3);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            var semesterList = result.ToList();
            Assert.Equal(3, semesterList.Count);
            Assert.Equal(semester1.Id, semesterList[0].Id);
            Assert.Equal(semester2.Id, semesterList[1].Id);
            Assert.Equal(semester3.Id, semesterList[2].Id);
            Assert.True(semesterList[0].Id < semesterList[1].Id);
            Assert.True(semesterList[1].Id < semesterList[2].Id);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithValidSemester_AddsSemesterAndReturnsWithId()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            // Act
            var result = await repository.AddAsync(semester);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal(semester.SemesterName, result.SemesterName);
            Assert.Equal(semester.CreationDate, result.CreationDate);
            Assert.Equal(semester.UpdationDate, result.UpdationDate);

            var savedSemester = await context.Semesters.FindAsync(result.Id);
            Assert.NotNull(savedSemester);
            Assert.Equal(semester.SemesterName, savedSemester.SemesterName);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithNullSemester_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithValidSemester_UpdatesSemesterAndReturnsUpdated()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            context.Semesters.Add(semester);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            var updatedSemester = new Semester
            {
                Id = semester.Id,
                SemesterName = "Spring 2025",
                CreationDate = semester.CreationDate,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            // Act
            var result = await repository.UpdateAsync(updatedSemester);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(updatedSemester.Id, result.Id);
            Assert.Equal(updatedSemester.SemesterName, result.SemesterName);
            Assert.Equal(updatedSemester.UpdationDate, result.UpdationDate);

            var savedSemester = await context.Semesters.FindAsync(semester.Id);
            Assert.NotNull(savedSemester);
            Assert.Equal("Spring 2025", savedSemester.SemesterName);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNullSemester_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentSemester_ThrowsInvalidOperationException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            var nonExistentSemester = new Semester
            {
                Id = 999,
                SemesterName = "Non-existent Semester",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => repository.UpdateAsync(nonExistentSemester));
            Assert.Contains("Semester with ID 999 not found", exception.Message);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesSemesterAndReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            context.Semesters.Add(semester);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.DeleteAsync(semester.Id);

            // Assert
            Assert.True(result);

            var deletedSemester = await context.Semesters.FindAsync(semester.Id);
            Assert.Null(deletedSemester);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithInvalidId_ReturnsFalse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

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
            Assert.Throws<ArgumentNullException>(() => new SemesterRepository(null));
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

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            context.Semesters.Add(semester);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.GetByIdAsync(semester.Id);

            // Assert
            Assert.NotNull(result);
            var trackedEntity = context.ChangeTracker.Entries<Semester>()
                .FirstOrDefault(e => e.Entity.Id == semester.Id);
            Assert.Null(trackedEntity);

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

            var semester1 = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            var semester2 = new Semester
            {
                SemesterName = "Spring 2025",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            context.Semesters.AddRange(semester1, semester2);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            var trackedEntities = context.ChangeTracker.Entries<Semester>().ToList();
            Assert.Empty(trackedEntities);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_MultipleSemesters_GeneratesUniqueIds()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new SemesterRepository(context);

            var semester1 = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            var semester2 = new Semester
            {
                SemesterName = "Spring 2025",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")
            };

            // Act
            var result1 = await repository.AddAsync(semester1);
            var result2 = await repository.AddAsync(semester2);

            // Assert
            Assert.NotEqual(result1.Id, result2.Id);
            Assert.True(result1.Id > 0);
            Assert.True(result2.Id > 0);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_UpdatesAllProperties_CorrectlyPersistsChanges()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalCreationDate = new DateTime(2024, 1, 1);
            var originalUpdationDate = "2024-01-01 10:00:00";

            var semester = new Semester
            {
                SemesterName = "Fall 2024",
                CreationDate = originalCreationDate,
                UpdationDate = originalUpdationDate
            };

            context.Semesters.Add(semester);
            await context.SaveChangesAsync();

            var repository = new SemesterRepository(context);

            var newCreationDate = new DateTime(2024, 6, 1);
            var newUpdationDate = "2024-06-01 15:30:00";

            var updatedSemester = new Semester
            {
                Id = semester.Id,
                SemesterName = "Summer 2024",
                CreationDate = newCreationDate,
                UpdationDate = newUpdationDate
            };

            // Act
            var result = await repository.UpdateAsync(updatedSemester);

            // Assert
            Assert.Equal("Summer 2024", result.SemesterName);
            Assert.Equal(newCreationDate, result.CreationDate);
            Assert.Equal(newUpdationDate, result.UpdationDate);

            var verifyContext = new ApplicationDbContext(options);
            var savedSemester = await verifyContext.Semesters.FindAsync(semester.Id);
            Assert.NotNull(savedSemester);
            Assert.Equal("Summer 2024", savedSemester.SemesterName);
            Assert.Equal(newCreationDate, savedSemester.CreationDate);
            Assert.Equal(newUpdationDate, savedSemester.UpdationDate);

            connection.Close();
        }
    }
}