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
    public class NewsRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsNewsItem()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var news = new News
            {
                Newstitle = "Test News Title",
                NewsDescription = "Test News Description",
                PostingDate = DateTime.UtcNow
            };

            await context.News.AddAsync(news);
            await context.SaveChangesAsync();

            var repository = new NewsRepository(context);

            // Act
            var result = await repository.GetByIdAsync(news.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(news.Id, result.Id);
            Assert.Equal("Test News Title", result.Newstitle);
            Assert.Equal("Test News Description", result.NewsDescription);
        }

        [Fact]
        public async Task GetByIdAsync_WithInvalidId_ReturnsNull()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new NewsRepository(context);

            // Act
            var result = await repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_WithNoNews_ReturnsEmptyCollection()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new NewsRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleNews_ReturnsAllOrderedByPostingDateDescending()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var news1 = new News
            {
                Newstitle = "News 1",
                NewsDescription = "Description 1",
                PostingDate = DateTime.UtcNow.AddDays(-2)
            };

            var news2 = new News
            {
                Newstitle = "News 2",
                NewsDescription = "Description 2",
                PostingDate = DateTime.UtcNow.AddDays(-1)
            };

            var news3 = new News
            {
                Newstitle = "News 3",
                NewsDescription = "Description 3",
                PostingDate = DateTime.UtcNow
            };

            await context.News.AddRangeAsync(news1, news2, news3);
            await context.SaveChangesAsync();

            var repository = new NewsRepository(context);

            // Act
            var result = await repository.GetAllAsync();
            var resultList = result.ToList();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, resultList.Count);
            Assert.Equal("News 3", resultList[0].Newstitle);
            Assert.Equal("News 2", resultList[1].Newstitle);
            Assert.Equal("News 1", resultList[2].Newstitle);
        }

        [Fact]
        public async Task AddAsync_WithValidNews_AddsNewsAndReturnsWithId()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new NewsRepository(context);

            var news = new News
            {
                Newstitle = "New News Title",
                NewsDescription = "New News Description",
                PostingDate = DateTime.UtcNow
            };

            // Act
            var result = await repository.AddAsync(news);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("New News Title", result.Newstitle);
            Assert.Equal("New News Description", result.NewsDescription);

            var savedNews = await context.News.FindAsync(result.Id);
            Assert.NotNull(savedNews);
            Assert.Equal("New News Title", savedNews.Newstitle);
        }

        [Fact]
        public async Task AddAsync_WithNullNews_ThrowsArgumentNullException()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new NewsRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));
        }

        [Fact]
        public async Task UpdateAsync_WithValidNews_UpdatesNewsAndReturns()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var news = new News
            {
                Newstitle = "Original Title",
                NewsDescription = "Original Description",
                PostingDate = DateTime.UtcNow
            };

            await context.News.AddAsync(news);
            await context.SaveChangesAsync();

            var repository = new NewsRepository(context);

            var updatedNews = new News
            {
                Id = news.Id,
                Newstitle = "Updated Title",
                NewsDescription = "Updated Description",
                PostingDate = DateTime.UtcNow.AddDays(1)
            };

            // Act
            var result = await repository.UpdateAsync(updatedNews);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(news.Id, result.Id);
            Assert.Equal("Updated Title", result.Newstitle);
            Assert.Equal("Updated Description", result.NewsDescription);

            var savedNews = await context.News.FindAsync(news.Id);
            Assert.NotNull(savedNews);
            Assert.Equal("Updated Title", savedNews.Newstitle);
            Assert.Equal("Updated Description", savedNews.NewsDescription);
        }

        [Fact]
        public async Task UpdateAsync_WithNullNews_ThrowsArgumentNullException()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new NewsRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));
        }

        [Fact]
        public async Task UpdateAsync_WithNonExistentNews_ThrowsInvalidOperationException()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new NewsRepository(context);

            var nonExistentNews = new News
            {
                Id = 999,
                Newstitle = "Non-existent Title",
                NewsDescription = "Non-existent Description",
                PostingDate = DateTime.UtcNow
            };

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => repository.UpdateAsync(nonExistentNews));
            Assert.Contains("News item with ID 999 not found", exception.Message);
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesNewsAndReturnsTrue()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var news = new News
            {
                Newstitle = "News to Delete",
                NewsDescription = "Description to Delete",
                PostingDate = DateTime.UtcNow
            };

            await context.News.AddAsync(news);
            await context.SaveChangesAsync();

            var repository = new NewsRepository(context);

            // Act
            var result = await repository.DeleteAsync(news.Id);

            // Assert
            Assert.True(result);

            var deletedNews = await context.News.FindAsync(news.Id);
            Assert.Null(deletedNews);
        }

        [Fact]
        public async Task DeleteAsync_WithInvalidId_ReturnsFalse()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new NewsRepository(context);

            // Act
            var result = await repository.DeleteAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Constructor_WithNullContext_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new NewsRepository(null));
        }

        [Fact]
        public async Task GetAllAsync_WithSingleNews_ReturnsSingleItem()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var news = new News
            {
                Newstitle = "Single News",
                NewsDescription = "Single Description",
                PostingDate = DateTime.UtcNow
            };

            await context.News.AddAsync(news);
            await context.SaveChangesAsync();

            var repository = new NewsRepository(context);

            // Act
            var result = await repository.GetAllAsync();
            var resultList = result.ToList();

            // Assert
            Assert.NotNull(result);
            Assert.Single(resultList);
            Assert.Equal("Single News", resultList[0].Newstitle);
        }

        [Fact]
        public async Task AddAsync_MultipleTimes_AddsAllNewsItems()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new NewsRepository(context);

            var news1 = new News
            {
                Newstitle = "News 1",
                NewsDescription = "Description 1",
                PostingDate = DateTime.UtcNow
            };

            var news2 = new News
            {
                Newstitle = "News 2",
                NewsDescription = "Description 2",
                PostingDate = DateTime.UtcNow
            };

            // Act
            var result1 = await repository.AddAsync(news1);
            var result2 = await repository.AddAsync(news2);

            // Assert
            Assert.NotNull(result1);
            Assert.NotNull(result2);
            Assert.True(result1.Id > 0);
            Assert.True(result2.Id > 0);
            Assert.NotEqual(result1.Id, result2.Id);

            var allNews = await context.News.ToListAsync();
            Assert.Equal(2, allNews.Count);
        }

        [Fact]
        public async Task UpdateAsync_PartialUpdate_UpdatesOnlySpecifiedFields()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var originalDate = DateTime.UtcNow.AddDays(-5);
            var news = new News
            {
                Newstitle = "Original Title",
                NewsDescription = "Original Description",
                PostingDate = originalDate
            };

            await context.News.AddAsync(news);
            await context.SaveChangesAsync();

            var repository = new NewsRepository(context);

            var updatedNews = new News
            {
                Id = news.Id,
                Newstitle = "Updated Title Only",
                NewsDescription = "Original Description",
                PostingDate = originalDate
            };

            // Act
            var result = await repository.UpdateAsync(updatedNews);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Updated Title Only", result.Newstitle);
            Assert.Equal("Original Description", result.NewsDescription);
            Assert.Equal(originalDate, result.PostingDate);
        }

        [Fact]
        public async Task DeleteAsync_DeletedNews_CannotBeRetrieved()
        {
            // Arrange
            using var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var news = new News
            {
                Newstitle = "News to Delete",
                NewsDescription = "Description",
                PostingDate = DateTime.UtcNow
            };

            await context.News.AddAsync(news);
            await context.SaveChangesAsync();

            var newsId = news.Id;
            var repository = new NewsRepository(context);

            // Act
            var deleteResult = await repository.DeleteAsync(newsId);
            var getResult = await repository.GetByIdAsync(newsId);

            // Assert
            Assert.True(deleteResult);
            Assert.Null(getResult);
        }
    }
}
