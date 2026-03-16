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
    public class AdminRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsAdmin()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var admin = new Admin
            {
                Username = "testadmin",
                Password = "password123",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow
            };

            context.Admins.Add(admin);
            await context.SaveChangesAsync();

            var repository = new AdminRepository(context);

            // Act
            var result = await repository.GetByIdAsync(admin.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(admin.Id, result.Id);
            Assert.Equal("testadmin", result.Username);
            Assert.Equal("password123", result.Password);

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

            var repository = new AdminRepository(context);

            // Act
            var result = await repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithNoAdmins_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new AdminRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleAdmins_ReturnsAllAdminsOrderedByUsername()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var admin1 = new Admin
            {
                Username = "charlie",
                Password = "pass1",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow
            };

            var admin2 = new Admin
            {
                Username = "alice",
                Password = "pass2",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow
            };

            var admin3 = new Admin
            {
                Username = "bob",
                Password = "pass3",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow
            };

            context.Admins.AddRange(admin1, admin2, admin3);
            await context.SaveChangesAsync();

            var repository = new AdminRepository(context);

            // Act
            var result = await repository.GetAllAsync();
            var resultList = result.ToList();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, resultList.Count);
            Assert.Equal("alice", resultList[0].Username);
            Assert.Equal("bob", resultList[1].Username);
            Assert.Equal("charlie", resultList[2].Username);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithValidAdmin_AddsAdminAndSetsTimestamps()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new AdminRepository(context);

            var admin = new Admin
            {
                Username = "newadmin",
                Password = "newpassword"
            };

            var beforeAdd = DateTime.UtcNow;

            // Act
            var result = await repository.AddAsync(admin);

            var afterAdd = DateTime.UtcNow;

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("newadmin", result.Username);
            Assert.Equal("newpassword", result.Password);
            Assert.True(result.CreationDate >= beforeAdd && result.CreationDate <= afterAdd);
            Assert.True(result.UpdationDate >= beforeAdd && result.UpdationDate <= afterAdd);
            Assert.Equal(result.CreationDate, result.UpdationDate);

            var savedAdmin = await context.Admins.FindAsync(result.Id);
            Assert.NotNull(savedAdmin);
            Assert.Equal("newadmin", savedAdmin.Username);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithNullAdmin_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new AdminRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithValidAdmin_UpdatesAdminAndUpdatesTimestamp()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalCreationDate = DateTime.UtcNow.AddDays(-1);
            var originalUpdationDate = DateTime.UtcNow.AddDays(-1);

            var admin = new Admin
            {
                Username = "originaluser",
                Password = "originalpass",
                CreationDate = originalCreationDate,
                UpdationDate = originalUpdationDate
            };

            context.Admins.Add(admin);
            await context.SaveChangesAsync();

            var repository = new AdminRepository(context);

            var updatedAdmin = new Admin
            {
                Id = admin.Id,
                Username = "updateduser",
                Password = "updatedpass"
            };

            var beforeUpdate = DateTime.UtcNow;

            // Act
            var result = await repository.UpdateAsync(updatedAdmin);

            var afterUpdate = DateTime.UtcNow;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(admin.Id, result.Id);
            Assert.Equal("updateduser", result.Username);
            Assert.Equal("updatedpass", result.Password);
            Assert.Equal(originalCreationDate, result.CreationDate);
            Assert.True(result.UpdationDate >= beforeUpdate && result.UpdationDate <= afterUpdate);
            Assert.NotEqual(originalUpdationDate, result.UpdationDate);

            var savedAdmin = await context.Admins.FindAsync(admin.Id);
            Assert.NotNull(savedAdmin);
            Assert.Equal("updateduser", savedAdmin.Username);
            Assert.Equal("updatedpass", savedAdmin.Password);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNullAdmin_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new AdminRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentAdmin_ThrowsInvalidOperationException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new AdminRepository(context);

            var nonExistentAdmin = new Admin
            {
                Id = 999,
                Username = "nonexistent",
                Password = "password"
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => repository.UpdateAsync(nonExistentAdmin));
            Assert.Contains("Admin with ID 999 not found", exception.Message);

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesAdminAndReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var admin = new Admin
            {
                Username = "todelete",
                Password = "password",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow
            };

            context.Admins.Add(admin);
            await context.SaveChangesAsync();

            var repository = new AdminRepository(context);

            // Act
            var result = await repository.DeleteAsync(admin.Id);

            // Assert
            Assert.True(result);

            var deletedAdmin = await context.Admins.FindAsync(admin.Id);
            Assert.Null(deletedAdmin);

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

            var repository = new AdminRepository(context);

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
            Assert.Throws<ArgumentNullException>(() => new AdminRepository(null));
        }

        [Fact]
        public async Task AddAsync_WithMultipleAdmins_AddsAllSuccessfully()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new AdminRepository(context);

            var admin1 = new Admin { Username = "admin1", Password = "pass1" };
            var admin2 = new Admin { Username = "admin2", Password = "pass2" };
            var admin3 = new Admin { Username = "admin3", Password = "pass3" };

            // Act
            await repository.AddAsync(admin1);
            await repository.AddAsync(admin2);
            await repository.AddAsync(admin3);

            // Assert
            var allAdmins = await repository.GetAllAsync();
            var adminList = allAdmins.ToList();

            Assert.Equal(3, adminList.Count);
            Assert.Contains(adminList, a => a.Username == "admin1");
            Assert.Contains(adminList, a => a.Username == "admin2");
            Assert.Contains(adminList, a => a.Username == "admin3");

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_PreservesCreationDate()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var creationDate = DateTime.UtcNow.AddDays(-10);
            var admin = new Admin
            {
                Username = "testuser",
                Password = "testpass",
                CreationDate = creationDate,
                UpdationDate = creationDate
            };

            context.Admins.Add(admin);
            await context.SaveChangesAsync();

            var repository = new AdminRepository(context);

            var updatedAdmin = new Admin
            {
                Id = admin.Id,
                Username = "updateduser",
                Password = "updatedpass"
            };

            // Act
            var result = await repository.UpdateAsync(updatedAdmin);

            // Assert
            Assert.Equal(creationDate, result.CreationDate);
            Assert.NotEqual(creationDate, result.UpdationDate);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithSingleAdmin_ReturnsSingleAdmin()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var admin = new Admin
            {
                Username = "singleadmin",
                Password = "password",
                CreationDate = DateTime.UtcNow,
                UpdationDate = DateTime.UtcNow
            };

            context.Admins.Add(admin);
            await context.SaveChangesAsync();

            var repository = new AdminRepository(context);

            // Act
            var result = await repository.GetAllAsync();
            var resultList = result.ToList();

            // Assert
            Assert.Single(resultList);
            Assert.Equal("singleadmin", resultList[0].Username);

            connection.Close();
        }
    }
}