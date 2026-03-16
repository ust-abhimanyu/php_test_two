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
    public class LevelRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsLevel()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var level = new Level
            {
                LevelName = "100 Level",
                CreationDate = DateTime.UtcNow
            };

            context.Levels.Add(level);
            await context.SaveChangesAsync();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.GetByIdAsync(level.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(level.Id, result.Id);
            Assert.Equal("100 Level", result.LevelName);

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

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleLevels_ReturnsAllLevelsOrderedByName()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var levels = new List<Level>
            {
                new Level { LevelName = "300 Level", CreationDate = DateTime.UtcNow },
                new Level { LevelName = "100 Level", CreationDate = DateTime.UtcNow },
                new Level { LevelName = "200 Level", CreationDate = DateTime.UtcNow }
            };

            context.Levels.AddRange(levels);
            await context.SaveChangesAsync();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            var resultList = result.ToList();
            Assert.Equal(3, resultList.Count);
            Assert.Equal("100 Level", resultList[0].LevelName);
            Assert.Equal("200 Level", resultList[1].LevelName);
            Assert.Equal("300 Level", resultList[2].LevelName);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithNoLevels_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithValidLevel_AddsLevelAndReturnsWithId()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            var level = new Level
            {
                LevelName = "400 Level",
                CreationDate = DateTime.UtcNow
            };

            // Act
            var result = await repository.AddAsync(level);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("400 Level", result.LevelName);

            var savedLevel = await context.Levels.FindAsync(result.Id);
            Assert.NotNull(savedLevel);
            Assert.Equal("400 Level", savedLevel.LevelName);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithoutCreationDate_SetsCreationDateToUtcNow()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            var level = new Level
            {
                LevelName = "500 Level"
            };

            var beforeAdd = DateTime.UtcNow;

            // Act
            var result = await repository.AddAsync(level);

            var afterAdd = DateTime.UtcNow;

            // Assert
            Assert.NotNull(result);
            Assert.True(result.CreationDate >= beforeAdd);
            Assert.True(result.CreationDate <= afterAdd);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithNullLevel_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithValidLevel_UpdatesLevelAndReturns()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalCreationDate = DateTime.UtcNow.AddDays(-10);
            var level = new Level
            {
                LevelName = "100 Level",
                CreationDate = originalCreationDate
            };

            context.Levels.Add(level);
            await context.SaveChangesAsync();

            var repository = new LevelRepository(context);

            level.LevelName = "100 Level Updated";

            // Act
            var result = await repository.UpdateAsync(level);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(level.Id, result.Id);
            Assert.Equal("100 Level Updated", result.LevelName);
            Assert.Equal(originalCreationDate, result.CreationDate);

            var updatedLevel = await context.Levels.FindAsync(level.Id);
            Assert.NotNull(updatedLevel);
            Assert.Equal("100 Level Updated", updatedLevel.LevelName);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentLevel_ThrowsInvalidOperationException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            var level = new Level
            {
                Id = 999,
                LevelName = "Non-existent Level",
                CreationDate = DateTime.UtcNow
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => repository.UpdateAsync(level));
            Assert.Contains("Level with ID 999 not found", exception.Message);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNullLevel_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new LevelRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesLevelAndReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var level = new Level
            {
                LevelName = "200 Level",
                CreationDate = DateTime.UtcNow
            };

            context.Levels.Add(level);
            await context.SaveChangesAsync();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.DeleteAsync(level.Id);

            // Assert
            Assert.True(result);

            var deletedLevel = await context.Levels.FindAsync(level.Id);
            Assert.Null(deletedLevel);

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

            var repository = new LevelRepository(context);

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
            Assert.Throws<ArgumentNullException>(() => new LevelRepository(null));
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

            var repository = new LevelRepository(context);

            var specificDate = new DateTime(2023, 1, 15, 10, 30, 0, DateTimeKind.Utc);
            var level = new Level
            {
                LevelName = "600 Level",
                CreationDate = specificDate
            };

            // Act
            var result = await repository.AddAsync(level);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(specificDate, result.CreationDate);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithSingleLevel_ReturnsSingleLevel()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var level = new Level
            {
                LevelName = "700 Level",
                CreationDate = DateTime.UtcNow
            };

            context.Levels.Add(level);
            await context.SaveChangesAsync();

            var repository = new LevelRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            var resultList = result.ToList();
            Assert.Single(resultList);
            Assert.Equal("700 Level", resultList[0].LevelName);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_DoesNotChangeCreationDate()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalDate = new DateTime(2022, 5, 10, 8, 0, 0, DateTimeKind.Utc);
            var level = new Level
            {
                LevelName = "Original Name",
                CreationDate = originalDate
            };

            context.Levels.Add(level);
            await context.SaveChangesAsync();

            var repository = new LevelRepository(context);

            level.LevelName = "Updated Name";
            level.CreationDate = DateTime.UtcNow;

            // Act
            var result = await repository.UpdateAsync(level);

            // Assert
            Assert.Equal(originalDate, result.CreationDate);

            var verifyLevel = await context.Levels.FindAsync(level.Id);
            Assert.Equal(originalDate, verifyLevel.CreationDate);

            connection.Close();
        }
    }
}
