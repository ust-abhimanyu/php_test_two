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
    public class CourseRepositoryTests
    {
        [Fact]
        public async Task GetByIdAsync_WithValidId_ReturnsCourse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var course = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 30,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetByIdAsync(course.Id);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(course.Id, result.Id);
            Assert.Equal("CS101", result.CourseCode);
            Assert.Equal("Introduction to Computer Science", result.CourseName);
            Assert.Equal("3", result.CourseUnit);
            Assert.Equal(30, result.NoofSeats);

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

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetByIdAsync(999);

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithMultipleCourses_ReturnsAllCourses()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var course1 = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 30,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            var course2 = new Course
            {
                CourseCode = "CS102",
                CourseName = "Data Structures",
                CourseUnit = "4",
                NoofSeats = 25,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            var course3 = new Course
            {
                CourseCode = "CS103",
                CourseName = "Algorithms",
                CourseUnit = "3",
                NoofSeats = 20,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            context.Courses.AddRange(course1, course2, course3);
            await context.SaveChangesAsync();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            var courseList = result.ToList();
            Assert.Equal(3, courseList.Count);
            Assert.Contains(courseList, c => c.CourseCode == "CS101");
            Assert.Contains(courseList, c => c.CourseCode == "CS102");
            Assert.Contains(courseList, c => c.CourseCode == "CS103");

            connection.Close();
        }

        [Fact]
        public async Task GetAllAsync_WithNoCourses_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithValidCourse_AddsCourseAndReturnsWithId()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new CourseRepository(context);

            var course = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 30,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            // Act
            var result = await repository.AddAsync(course);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Id > 0);
            Assert.Equal("CS101", result.CourseCode);
            Assert.Equal("Introduction to Computer Science", result.CourseName);

            var savedCourse = await context.Courses.FindAsync(result.Id);
            Assert.NotNull(savedCourse);
            Assert.Equal("CS101", savedCourse.CourseCode);

            connection.Close();
        }

        [Fact]
        public async Task AddAsync_WithNullCourse_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new CourseRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.AddAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithValidCourse_UpdatesCourseAndReturns()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var course = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 30,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var repository = new CourseRepository(context);

            // Act
            course.CourseName = "Advanced Computer Science";
            course.NoofSeats = 40;
            course.UpdationDate = DateTime.UtcNow.ToString();

            var result = await repository.UpdateAsync(course);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Advanced Computer Science", result.CourseName);
            Assert.Equal(40, result.NoofSeats);

            var updatedCourse = await context.Courses.FindAsync(course.Id);
            Assert.NotNull(updatedCourse);
            Assert.Equal("Advanced Computer Science", updatedCourse.CourseName);
            Assert.Equal(40, updatedCourse.NoofSeats);

            connection.Close();
        }

        [Fact]
        public async Task UpdateAsync_WithNullCourse_ThrowsArgumentNullException()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new CourseRepository(context);

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() => repository.UpdateAsync(null));

            connection.Close();
        }

        [Fact]
        public async Task DeleteAsync_WithValidId_DeletesCourseAndReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var course = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 30,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.DeleteAsync(course.Id);

            // Assert
            Assert.True(result);

            var deletedCourse = await context.Courses.FindAsync(course.Id);
            Assert.Null(deletedCourse);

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

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.DeleteAsync(999);

            // Assert
            Assert.False(result);

            connection.Close();
        }

        [Fact]
        public async Task GetByCourseCodeAsync_WithValidCourseCode_ReturnsCourse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var course = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 30,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetByCourseCodeAsync("CS101");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("CS101", result.CourseCode);
            Assert.Equal("Introduction to Computer Science", result.CourseName);

            connection.Close();
        }

        [Fact]
        public async Task GetByCourseCodeAsync_WithInvalidCourseCode_ReturnsNull()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetByCourseCodeAsync("INVALID");

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetByCourseCodeAsync_WithNullCourseCode_ReturnsNull()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetByCourseCodeAsync(null);

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetByCourseCodeAsync_WithEmptyCourseCode_ReturnsNull()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetByCourseCodeAsync("");

            // Assert
            Assert.Null(result);

            connection.Close();
        }

        [Fact]
        public async Task GetCoursesWithAvailableSeatsAsync_WithCoursesHavingAvailableSeats_ReturnsCoursesWithSeats()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var course1 = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 30,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            var course2 = new Course
            {
                CourseCode = "CS102",
                CourseName = "Data Structures",
                CourseUnit = "4",
                NoofSeats = 2,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            var course3 = new Course
            {
                CourseCode = "CS103",
                CourseName = "Algorithms",
                CourseUnit = "3",
                NoofSeats = 20,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            context.Courses.AddRange(course1, course2, course3);
            await context.SaveChangesAsync();

            // Add enrollments to course2 to fill it up
            var enrollment1 = new Courseenroll
            {
                Course = course2.Id,
                StudentRegno = "REG001",
                EnrollDate = DateTime.UtcNow
            };

            var enrollment2 = new Courseenroll
            {
                Course = course2.Id,
                StudentRegno = "REG002",
                EnrollDate = DateTime.UtcNow
            };

            context.Courseenrolls.AddRange(enrollment1, enrollment2);
            await context.SaveChangesAsync();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetCoursesWithAvailableSeatsAsync();

            // Assert
            Assert.NotNull(result);
            var courseList = result.ToList();
            Assert.Equal(2, courseList.Count);
            Assert.Contains(courseList, c => c.CourseCode == "CS101");
            Assert.Contains(courseList, c => c.CourseCode == "CS103");
            Assert.DoesNotContain(courseList, c => c.CourseCode == "CS102");

            connection.Close();
        }

        [Fact]
        public async Task GetCoursesWithAvailableSeatsAsync_WithNoEnrollments_ReturnsAllCourses()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var course1 = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 30,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            var course2 = new Course
            {
                CourseCode = "CS102",
                CourseName = "Data Structures",
                CourseUnit = "4",
                NoofSeats = 25,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            context.Courses.AddRange(course1, course2);
            await context.SaveChangesAsync();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetCoursesWithAvailableSeatsAsync();

            // Assert
            Assert.NotNull(result);
            var courseList = result.ToList();
            Assert.Equal(2, courseList.Count);

            connection.Close();
        }

        [Fact]
        public async Task GetCoursesWithAvailableSeatsAsync_WithAllCoursesFull_ReturnsEmptyCollection()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var course = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 1,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var enrollment = new Courseenroll
            {
                Course = course.Id,
                StudentRegno = "REG001",
                EnrollDate = DateTime.UtcNow
            };

            context.Courseenrolls.Add(enrollment);
            await context.SaveChangesAsync();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetCoursesWithAvailableSeatsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);

            connection.Close();
        }

        [Fact]
        public async Task HasAvailableSeatsAsync_WithAvailableSeats_ReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var course = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 30,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var enrollment = new Courseenroll
            {
                Course = course.Id,
                StudentRegno = "REG001",
                EnrollDate = DateTime.UtcNow
            };

            context.Courseenrolls.Add(enrollment);
            await context.SaveChangesAsync();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.HasAvailableSeatsAsync(course.Id);

            // Assert
            Assert.True(result);

            connection.Close();
        }

        [Fact]
        public async Task HasAvailableSeatsAsync_WithNoAvailableSeats_ReturnsFalse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var course = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 1,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var enrollment = new Courseenroll
            {
                Course = course.Id,
                StudentRegno = "REG001",
                EnrollDate = DateTime.UtcNow
            };

            context.Courseenrolls.Add(enrollment);
            await context.SaveChangesAsync();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.HasAvailableSeatsAsync(course.Id);

            // Assert
            Assert.False(result);

            connection.Close();
        }

        [Fact]
        public async Task HasAvailableSeatsAsync_WithInvalidCourseId_ReturnsFalse()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.HasAvailableSeatsAsync(999);

            // Assert
            Assert.False(result);

            connection.Close();
        }

        [Fact]
        public async Task HasAvailableSeatsAsync_WithNoEnrollments_ReturnsTrue()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var course = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 30,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.HasAvailableSeatsAsync(course.Id);

            // Assert
            Assert.True(result);

            connection.Close();
        }

        [Fact]
        public async Task GetEnrollmentCountAsync_WithEnrollments_ReturnsCorrectCount()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var course = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 30,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var enrollment1 = new Courseenroll
            {
                Course = course.Id,
                StudentRegno = "REG001",
                EnrollDate = DateTime.UtcNow
            };

            var enrollment2 = new Courseenroll
            {
                Course = course.Id,
                StudentRegno = "REG002",
                EnrollDate = DateTime.UtcNow
            };

            var enrollment3 = new Courseenroll
            {
                Course = course.Id,
                StudentRegno = "REG003",
                EnrollDate = DateTime.UtcNow
            };

            context.Courseenrolls.AddRange(enrollment1, enrollment2, enrollment3);
            await context.SaveChangesAsync();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetEnrollmentCountAsync(course.Id);

            // Assert
            Assert.Equal(3, result);

            connection.Close();
        }

        [Fact]
        public async Task GetEnrollmentCountAsync_WithNoEnrollments_ReturnsZero()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var course = new Course
            {
                CourseCode = "CS101",
                CourseName = "Introduction to Computer Science",
                CourseUnit = "3",
                NoofSeats = 30,
                CreationDate = DateTime.UtcNow,
                UpdationDate = ""
            };

            context.Courses.Add(course);
            await context.SaveChangesAsync();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetEnrollmentCountAsync(course.Id);

            // Assert
            Assert.Equal(0, result);

            connection.Close();
        }

        [Fact]
        public async Task GetEnrollmentCountAsync_WithInvalidCourseId_ReturnsZero()
        {
            // Arrange
            var connection = new SqliteConnection("DataSource=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlite(connection)
                .Options;

            using var context = new ApplicationDbContext(options);
            context.Database.EnsureCreated();

            var repository = new CourseRepository(context);

            // Act
            var result = await repository.GetEnrollmentCountAsync(999);

            // Assert
            Assert.Equal(0, result);

            connection.Close();
        }

        [Fact]
        public void Constructor_WithNullContext_ThrowsArgumentNullException()
        {
            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => new CourseRepository(null));
        }
    }
}
