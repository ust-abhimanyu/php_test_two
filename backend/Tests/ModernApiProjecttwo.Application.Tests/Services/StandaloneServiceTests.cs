using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using ModernApiProjecttwo.Application.Models;
using ModernApiProjecttwo.Application.Services;
using ModernApiProjecttwo.Domain.Entities;
using ModernApiProjecttwo.Infrastructure.Data;

namespace ModernApiProjecttwo.Application.Tests.Services
{
    public class StandaloneServiceTests
    {
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly Mock<ILogger<StandaloneService>> _mockLogger;
        private readonly StandaloneService _service;

        public StandaloneServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .Options;
            _mockContext = new Mock<ApplicationDbContext>(options);
            _mockLogger = new Mock<ILogger<StandaloneService>>();
            _service = new StandaloneService(_mockContext.Object, _mockLogger.Object);
        }

        #region ValidateStudentPasswordAsync Tests

        [Fact]
        public async Task ValidateStudentPasswordAsync_WithValidCredentials_ReturnsTrue()
        {
            // Arrange
            var studentRegno = "REG001";
            var password = "password123";
            var students = new List<Student>
            {
                new Student { StudentRegno = studentRegno, Password = password }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.ValidateStudentPasswordAsync(studentRegno, password);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ValidateStudentPasswordAsync_WithInvalidPassword_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var correctPassword = "password123";
            var wrongPassword = "wrongpassword";
            var students = new List<Student>
            {
                new Student { StudentRegno = studentRegno, Password = correctPassword }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.ValidateStudentPasswordAsync(studentRegno, wrongPassword);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(null, "password")]
        [InlineData("", "password")]
        [InlineData("   ", "password")]
        [InlineData("REG001", null)]
        [InlineData("REG001", "")]
        [InlineData("REG001", "   ")]
        public async Task ValidateStudentPasswordAsync_WithNullOrEmptyInput_ReturnsFalse(string regno, string password)
        {
            // Act
            var result = await _service.ValidateStudentPasswordAsync(regno, password);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task ValidateStudentPasswordAsync_WhenExceptionThrown_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var password = "password123";
            _mockContext.Setup(c => c.Students).Throws(new Exception("Database error"));

            // Act
            var result = await _service.ValidateStudentPasswordAsync(studentRegno, password);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region UpdateStudentPasswordAsync Tests

        [Fact]
        public async Task UpdateStudentPasswordAsync_WithValidData_ReturnsTrue()
        {
            // Arrange
            var studentRegno = "REG001";
            var newPassword = "newpassword123";
            var student = new Student { StudentRegno = studentRegno, Password = "oldpassword" };

            _mockContext.Setup(c => c.Students.FindAsync(studentRegno))
                .ReturnsAsync(student);
            _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _service.UpdateStudentPasswordAsync(studentRegno, newPassword);

            // Assert
            Assert.True(result);
            Assert.Equal(newPassword, student.Password);
            Assert.NotNull(student.UpdationDate);
            _mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateStudentPasswordAsync_WithNonExistentStudent_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "NONEXISTENT";
            var newPassword = "newpassword123";

            _mockContext.Setup(c => c.Students.FindAsync(studentRegno))
                .ReturnsAsync((Student)null);

            // Act
            var result = await _service.UpdateStudentPasswordAsync(studentRegno, newPassword);

            // Assert
            Assert.False(result);
            _mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Theory]
        [InlineData(null, "password")]
        [InlineData("", "password")]
        [InlineData("   ", "password")]
        [InlineData("REG001", null)]
        [InlineData("REG001", "")]
        [InlineData("REG001", "   ")]
        public async Task UpdateStudentPasswordAsync_WithNullOrEmptyInput_ReturnsFalse(string regno, string password)
        {
            // Act
            var result = await _service.UpdateStudentPasswordAsync(regno, password);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateStudentPasswordAsync_WhenExceptionThrown_ReturnsFalse()
        {
            // Arrange
            var studentRegno = "REG001";
            var newPassword = "newpassword123";
            _mockContext.Setup(c => c.Students.FindAsync(studentRegno))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _service.UpdateStudentPasswordAsync(studentRegno, newPassword);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region IsStudentEnrolledInCourseAsync Tests

        [Fact]
        public async Task IsStudentEnrolledInCourseAsync_WhenEnrolled_ReturnsTrue()
        {
            // Arrange
            var courseId = 1;
            var studentRegno = "REG001";
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Course = courseId, StudentRegno = studentRegno }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockSet.Object);

            // Act
            var result = await _service.IsStudentEnrolledInCourseAsync(courseId, studentRegno);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task IsStudentEnrolledInCourseAsync_WhenNotEnrolled_ReturnsFalse()
        {
            // Arrange
            var courseId = 1;
            var studentRegno = "REG001";
            var enrollments = new List<Courseenroll>().AsQueryable();

            var mockSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockSet.Object);

            // Act
            var result = await _service.IsStudentEnrolledInCourseAsync(courseId, studentRegno);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task IsStudentEnrolledInCourseAsync_WithNullOrEmptyRegno_ReturnsFalse(string regno)
        {
            // Act
            var result = await _service.IsStudentEnrolledInCourseAsync(1, regno);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task IsStudentEnrolledInCourseAsync_WhenExceptionThrown_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Courseenrolls).Throws(new Exception("Database error"));

            // Act
            var result = await _service.IsStudentEnrolledInCourseAsync(1, "REG001");

            // Assert
            Assert.False(result);
        }

        #endregion

        #region GetCourseEnrollmentCountAsync Tests

        [Fact]
        public async Task GetCourseEnrollmentCountAsync_ReturnsCorrectCount()
        {
            // Arrange
            var courseId = 1;
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Course = courseId },
                new Courseenroll { Course = courseId },
                new Courseenroll { Course = 2 }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockSet.Object);

            // Act
            var result = await _service.GetCourseEnrollmentCountAsync(courseId);

            // Assert
            Assert.Equal(2, result);
        }

        [Fact]
        public async Task GetCourseEnrollmentCountAsync_WithNoEnrollments_ReturnsZero()
        {
            // Arrange
            var courseId = 1;
            var enrollments = new List<Courseenroll>().AsQueryable();

            var mockSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockSet.Object);

            // Act
            var result = await _service.GetCourseEnrollmentCountAsync(courseId);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public async Task GetCourseEnrollmentCountAsync_WhenExceptionThrown_ReturnsZero()
        {
            // Arrange
            _mockContext.Setup(c => c.Courseenrolls).Throws(new Exception("Database error"));

            // Act
            var result = await _service.GetCourseEnrollmentCountAsync(1);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region GetCourseAvailableSeatsAsync Tests

        [Fact]
        public async Task GetCourseAvailableSeatsAsync_ReturnsCorrectAvailableSeats()
        {
            // Arrange
            var courseId = 1;
            var totalSeats = 50;
            var enrolledCount = 30;

            var courses = new List<Course>
            {
                new Course { Id = courseId, NoofSeats = totalSeats }
            }.AsQueryable();

            var enrollments = Enumerable.Range(1, enrolledCount)
                .Select(i => new Courseenroll { Course = courseId })
                .AsQueryable();

            var mockCourseSet = CreateMockDbSet(courses);
            var mockEnrollSet = CreateMockDbSet(enrollments);

            _mockContext.Setup(c => c.Courses).Returns(mockCourseSet.Object);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            // Act
            var result = await _service.GetCourseAvailableSeatsAsync(courseId);

            // Assert
            Assert.Equal(20, result);
        }

        [Fact]
        public async Task GetCourseAvailableSeatsAsync_WhenFullyEnrolled_ReturnsZero()
        {
            // Arrange
            var courseId = 1;
            var totalSeats = 30;

            var courses = new List<Course>
            {
                new Course { Id = courseId, NoofSeats = totalSeats }
            }.AsQueryable();

            var enrollments = Enumerable.Range(1, totalSeats)
                .Select(i => new Courseenroll { Course = courseId })
                .AsQueryable();

            var mockCourseSet = CreateMockDbSet(courses);
            var mockEnrollSet = CreateMockDbSet(enrollments);

            _mockContext.Setup(c => c.Courses).Returns(mockCourseSet.Object);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            // Act
            var result = await _service.GetCourseAvailableSeatsAsync(courseId);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public async Task GetCourseAvailableSeatsAsync_WhenOverEnrolled_ReturnsZero()
        {
            // Arrange
            var courseId = 1;
            var totalSeats = 30;

            var courses = new List<Course>
            {
                new Course { Id = courseId, NoofSeats = totalSeats }
            }.AsQueryable();

            var enrollments = Enumerable.Range(1, 35)
                .Select(i => new Courseenroll { Course = courseId })
                .AsQueryable();

            var mockCourseSet = CreateMockDbSet(courses);
            var mockEnrollSet = CreateMockDbSet(enrollments);

            _mockContext.Setup(c => c.Courses).Returns(mockCourseSet.Object);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            // Act
            var result = await _service.GetCourseAvailableSeatsAsync(courseId);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public async Task GetCourseAvailableSeatsAsync_WhenCourseNotFound_ReturnsZero()
        {
            // Arrange
            var courseId = 999;
            var courses = new List<Course>().AsQueryable();

            var mockCourseSet = CreateMockDbSet(courses);
            _mockContext.Setup(c => c.Courses).Returns(mockCourseSet.Object);

            // Act
            var result = await _service.GetCourseAvailableSeatsAsync(courseId);

            // Assert
            Assert.Equal(0, result);
        }

        [Fact]
        public async Task GetCourseAvailableSeatsAsync_WhenExceptionThrown_ReturnsZero()
        {
            // Arrange
            _mockContext.Setup(c => c.Courses).Throws(new Exception("Database error"));

            // Act
            var result = await _service.GetCourseAvailableSeatsAsync(1);

            // Assert
            Assert.Equal(0, result);
        }

        #endregion

        #region GetCourseenrollsDetailsFromEnrollHistoryAsync Tests

        [Fact]
        public async Task GetCourseenrollsDetailsFromEnrollHistoryAsync_ReturnsEnrollmentDetails()
        {
            // Arrange
            var studentRegno = "REG001";
            var enrollDate = DateTime.UtcNow;

            var enrollments = new List<Courseenroll>
            {
                new Courseenroll
                {
                    Id = 1,
                    StudentRegno = studentRegno,
                    Course = 1,
                    Session = 1,
                    Department = 1,
                    Level = 1,
                    Semester = 1,
                    Pincode = "12345",
                    EnrollDate = enrollDate
                }
            }.AsQueryable();

            var courses = new List<Course>
            {
                new Course { Id = 1, CourseName = "Math" }
            }.AsQueryable();

            var sessions = new List<Session>
            {
                new Session { Id = 1, SessionName = "2023/2024" }
            }.AsQueryable();

            var departments = new List<Department>
            {
                new Department { Id = 1, DepartmentName = "Engineering" }
            }.AsQueryable();

            var levels = new List<Level>
            {
                new Level { Id = 1, LevelName = "100" }
            }.AsQueryable();

            var semesters = new List<Semester>
            {
                new Semester { Id = 1, SemesterName = "First" }
            }.AsQueryable();

            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.Courses).Returns(CreateMockDbSet(courses).Object);
            _mockContext.Setup(c => c.Sessions).Returns(CreateMockDbSet(sessions).Object);
            _mockContext.Setup(c => c.Departments).Returns(CreateMockDbSet(departments).Object);
            _mockContext.Setup(c => c.Levels).Returns(CreateMockDbSet(levels).Object);
            _mockContext.Setup(c => c.Semesters).Returns(CreateMockDbSet(semesters).Object);

            // Act
            var result = await _service.GetCourseenrollsDetailsFromEnrollHistoryAsync(studentRegno);

            // Assert
            Assert.NotNull(result);
            var resultList = result.ToList();
            Assert.Single(resultList);
            Assert.Equal(studentRegno, resultList[0].StudentRegno);
            Assert.Equal(1, resultList[0].Course);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetCourseenrollsDetailsFromEnrollHistoryAsync_WithNullOrEmptyRegno_ReturnsEmpty(string regno)
        {
            // Act
            var result = await _service.GetCourseenrollsDetailsFromEnrollHistoryAsync(regno);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task GetCourseenrollsDetailsFromEnrollHistoryAsync_WhenExceptionThrown_ThrowsException()
        {
            // Arrange
            _mockContext.Setup(c => c.Courseenrolls).Throws(new Exception("Database error"));

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() =>
                _service.GetCourseenrollsDetailsFromEnrollHistoryAsync("REG001"));
        }

        #endregion

        #region CreateCourseenrollAsync Tests

        [Fact]
        public async Task CreateCourseenrollAsync_WithValidData_CreatesEnrollment()
        {
            // Arrange
            var model = new CourseEnrollModel
            {
                StudentRegno = "REG001",
                Pincode = "12345",
                Session = 1,
                Department = 1,
                Level = 1,
                Course = 1,
                Semester = 1
            };

            var student = new Student { StudentRegno = "REG001" };
            var course = new Course { Id = 1, NoofSeats = 50 };
            var enrollments = new List<Courseenroll>().AsQueryable();

            _mockContext.Setup(c => c.Students.FindAsync(model.StudentRegno))
                .ReturnsAsync(student);
            _mockContext.Setup(c => c.Courses.FindAsync(model.Course))
                .ReturnsAsync(course);
            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _service.CreateCourseenrollAsync(model);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(model.StudentRegno, result.StudentRegno);
            Assert.Equal(model.Course, result.Course);
            _mockContext.Verify(c => c.Courseenrolls.AddAsync(It.IsAny<Courseenroll>(), It.IsAny<CancellationToken>()), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateCourseenrollAsync_WithNullModel_ThrowsArgumentNullException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentNullException>(() =>
                _service.CreateCourseenrollAsync(null));
        }

        [Fact]
        public async Task CreateCourseenrollAsync_WithNullOrEmptyRegno_ThrowsArgumentException()
        {
            // Arrange
            var model = new CourseEnrollModel { StudentRegno = "" };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateCourseenrollAsync(model));
        }

        [Fact]
        public async Task CreateCourseenrollAsync_WhenStudentNotFound_ThrowsInvalidOperationException()
        {
            // Arrange
            var model = new CourseEnrollModel
            {
                StudentRegno = "NONEXISTENT",
                Course = 1
            };

            _mockContext.Setup(c => c.Students.FindAsync(model.StudentRegno))
                .ReturnsAsync((Student)null);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CreateCourseenrollAsync(model));
            Assert.Contains("not found", exception.Message);
        }

        [Fact]
        public async Task CreateCourseenrollAsync_WhenDuplicateEnrollment_ThrowsInvalidOperationException()
        {
            // Arrange
            var model = new CourseEnrollModel
            {
                StudentRegno = "REG001",
                Course = 1,
                Session = 1,
                Semester = 1
            };

            var student = new Student { StudentRegno = "REG001" };
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll
                {
                    StudentRegno = "REG001",
                    Course = 1,
                    Session = 1,
                    Semester = 1
                }
            }.AsQueryable();

            _mockContext.Setup(c => c.Students.FindAsync(model.StudentRegno))
                .ReturnsAsync(student);
            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CreateCourseenrollAsync(model));
            Assert.Contains("already enrolled", exception.Message);
        }

        [Fact]
        public async Task CreateCourseenrollAsync_WhenNoSeatsAvailable_ThrowsInvalidOperationException()
        {
            // Arrange
            var model = new CourseEnrollModel
            {
                StudentRegno = "REG001",
                Course = 1,
                Session = 1,
                Semester = 1
            };

            var student = new Student { StudentRegno = "REG001" };
            var course = new Course { Id = 1, NoofSeats = 2 };
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Course = 1 },
                new Courseenroll { Course = 1 }
            }.AsQueryable();

            _mockContext.Setup(c => c.Students.FindAsync(model.StudentRegno))
                .ReturnsAsync(student);
            _mockContext.Setup(c => c.Courses.FindAsync(model.Course))
                .ReturnsAsync(course);
            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.CreateCourseenrollAsync(model));
            Assert.Contains("No available seats", exception.Message);
        }

        #endregion

        #region GetStudentByRegnoAsync (StudentModel) Tests

        [Fact]
        public async Task GetStudentByRegnoAsync_StudentDto_ReturnsStudent()
        {
            // Arrange
            var studentRegno = "REG001";
            var students = new List<Student>
            {
                new Student
                {
                    StudentRegno = studentRegno,
                    StudentName = "John Doe",
                    Password = "password",
                    Cgpa = 3.5m
                }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.GetStudentByRegnoAsync(studentRegno);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(studentRegno, result.StudentRegno);
            Assert.Equal("John Doe", result.StudentName);
        }

        [Fact]
        public async Task GetStudentByRegnoAsync_StudentDto_WhenNotFound_ReturnsNull()
        {
            // Arrange
            var students = new List<Student>().AsQueryable();
            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.GetStudentByRegnoAsync("NONEXISTENT");

            // Assert
            Assert.Null(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetStudentByRegnoAsync_StudentDto_WithNullOrEmptyRegno_ReturnsNull(string regno)
        {
            // Act
            var result = await _service.GetStudentByRegnoAsync(regno);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetAllSessionsAsync Tests

        [Fact]
        public async Task GetAllSessionsAsync_ReturnsSessions()
        {
            // Arrange
            var sessions = new List<Session>
            {
                new Session { Id = 1, SessionName = "2023/2024", CreationDate = DateTime.UtcNow },
                new Session { Id = 2, SessionName = "2024/2025", CreationDate = DateTime.UtcNow }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(sessions);
            _mockContext.Setup(c => c.Sessions).Returns(mockSet.Object);

            // Act
            var result = await _service.GetAllSessionsAsync();

            // Assert
            Assert.NotNull(result);
            var resultList = result.ToList();
            Assert.Equal(2, resultList.Count);
        }

        [Fact]
        public async Task GetAllSessionsAsync_WhenExceptionThrown_ThrowsException()
        {
            // Arrange
            _mockContext.Setup(c => c.Sessions).Throws(new Exception("Database error"));

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.GetAllSessionsAsync());
        }

        #endregion

        #region GetAllDepartmentsAsync Tests

        [Fact]
        public async Task GetAllDepartmentsAsync_ReturnsDepartments()
        {
            // Arrange
            var departments = new List<Department>
            {
                new Department { Id = 1, DepartmentName = "Engineering", CreationDate = DateTime.UtcNow },
                new Department { Id = 2, DepartmentName = "Science", CreationDate = DateTime.UtcNow }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(departments);
            _mockContext.Setup(c => c.Departments).Returns(mockSet.Object);

            // Act
            var result = await _service.GetAllDepartmentsAsync();

            // Assert
            Assert.NotNull(result);
            var resultList = result.ToList();
            Assert.Equal(2, resultList.Count);
        }

        [Fact]
        public async Task GetAllDepartmentsAsync_WhenExceptionThrown_ThrowsException()
        {
            // Arrange
            _mockContext.Setup(c => c.Departments).Throws(new Exception("Database error"));

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.GetAllDepartmentsAsync());
        }

        #endregion

        #region GetAllLevelsForEnrollmentAsync Tests

        [Fact]
        public async Task GetAllLevelsForEnrollmentAsync_ReturnsLevels()
        {
            // Arrange
            var levels = new List<Level>
            {
                new Level { Id = 1, LevelName = "100", CreationDate = DateTime.UtcNow },
                new Level { Id = 2, LevelName = "200", CreationDate = DateTime.UtcNow }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(levels);
            _mockContext.Setup(c => c.Levels).Returns(mockSet.Object);

            // Act
            var result = await _service.GetAllLevelsForEnrollmentAsync();

            // Assert
            Assert.NotNull(result);
            var resultList = result.ToList();
            Assert.Equal(2, resultList.Count);
        }

        #endregion

        #region GetAllSemestersForEnrollmentAsync Tests

        [Fact]
        public async Task GetAllSemestersForEnrollmentAsync_ReturnsSemesters()
        {
            // Arrange
            var semesters = new List<Semester>
            {
                new Semester { Id = 1, SemesterName = "First", CreationDate = DateTime.UtcNow },
                new Semester { Id = 2, SemesterName = "Second", CreationDate = DateTime.UtcNow }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(semesters);
            _mockContext.Setup(c => c.Semesters).Returns(mockSet.Object);

            // Act
            var result = await _service.GetAllSemestersForEnrollmentAsync();

            // Assert
            Assert.NotNull(result);
            var resultList = result.ToList();
            Assert.Equal(2, resultList.Count);
        }

        #endregion

        #region GetAllCoursesForEnrollmentAsync Tests

        [Fact]
        public async Task GetAllCoursesForEnrollmentAsync_ReturnsCourses()
        {
            // Arrange
            var courses = new List<Course>
            {
                new Course { Id = 1, CourseName = "Math", CourseCode = "MTH101", CourseUnit = "3", NoofSeats = 50 },
                new Course { Id = 2, CourseName = "Physics", CourseCode = "PHY101", CourseUnit = "4", NoofSeats = 40 }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(courses);
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);

            // Act
            var result = await _service.GetAllCoursesForEnrollmentAsync();

            // Assert
            Assert.NotNull(result);
            var resultList = result.ToList();
            Assert.Equal(2, resultList.Count);
        }

        #endregion

        #region AuthenticateStudentAsync Tests

        [Fact]
        public async Task AuthenticateStudentAsync_WithValidCredentials_ReturnsStudent()
        {
            // Arrange
            var regno = "REG001";
            var password = "password123";
            var students = new List<Student>
            {
                new Student
                {
                    StudentRegno = regno,
                    Password = password,
                    StudentName = "John Doe"
                }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.AuthenticateStudentAsync(regno, password);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(regno, result.StudentRegno);
        }

        [Fact]
        public async Task AuthenticateStudentAsync_WithInvalidCredentials_ReturnsNull()
        {
            // Arrange
            var students = new List<Student>().AsQueryable();
            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.AuthenticateStudentAsync("REG001", "wrongpassword");

            // Assert
            Assert.Null(result);
        }

        [Theory]
        [InlineData(null, "password")]
        [InlineData("", "password")]
        [InlineData("   ", "password")]
        [InlineData("REG001", null)]
        [InlineData("REG001", "")]
        [InlineData("REG001", "   ")]
        public async Task AuthenticateStudentAsync_WithNullOrEmptyInput_ReturnsNull(string regno, string password)
        {
            // Act
            var result = await _service.AuthenticateStudentAsync(regno, password);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region CreateUserLoginLogAsync Tests

        [Fact]
        public async Task CreateUserLoginLogAsync_CreatesLog()
        {
            // Arrange
            var studentRegno = "REG001";
            var userIp = new byte[] { 192, 168, 1, 1 };
            var status = 1;

            _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _service.CreateUserLoginLogAsync(studentRegno, userIp, status);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(studentRegno, result.StudentRegno);
            Assert.Equal(status, result.Status);
            _mockContext.Verify(c => c.Userlogs.AddAsync(It.IsAny<Userlog>(), It.IsAny<CancellationToken>()), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task CreateUserLoginLogAsync_WithNullOrEmptyRegno_ThrowsArgumentException(string regno)
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _service.CreateUserLoginLogAsync(regno, new byte[0], 1));
        }

        [Fact]
        public async Task CreateUserLoginLogAsync_WithNullIp_UsesEmptyArray()
        {
            // Arrange
            var studentRegno = "REG001";
            _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _service.CreateUserLoginLogAsync(studentRegno, null, 1);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Userip);
            Assert.Empty(result.Userip);
        }

        #endregion

        #region UpdateUserlogLogoutAsync Tests

        [Fact]
        public async Task UpdateUserlogLogoutAsync_UpdatesLogout()
        {
            // Arrange
            var studentRegno = "REG001";
            var logoutDate = DateTime.UtcNow;
            var userlogs = new List<Userlog>
            {
                new Userlog
                {
                    Id = 1,
                    StudentRegno = studentRegno,
                    LoginTime = DateTime.UtcNow.AddHours(-1),
                    Logout = null
                }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(userlogs);
            _mockContext.Setup(c => c.Userlogs).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _service.UpdateUserlogLogoutAsync(studentRegno, logoutDate);

            // Assert
            Assert.True(result);
            _mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateUserlogLogoutAsync_WhenNoActiveLog_ReturnsFalse()
        {
            // Arrange
            var userlogs = new List<Userlog>().AsQueryable();
            var mockSet = CreateMockDbSet(userlogs);
            _mockContext.Setup(c => c.Userlogs).Returns(mockSet.Object);

            // Act
            var result = await _service.UpdateUserlogLogoutAsync("REG001", DateTime.UtcNow);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task UpdateUserlogLogoutAsync_WithNullOrEmptyRegno_ReturnsFalse(string regno)
        {
            // Act
            var result = await _service.UpdateUserlogLogoutAsync(regno, DateTime.UtcNow);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateUserlogLogoutAsync_WhenExceptionThrown_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Userlogs).Throws(new Exception("Database error"));

            // Act
            var result = await _service.UpdateUserlogLogoutAsync("REG001", DateTime.UtcNow);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region UpdateStudentProfileAsync Tests

        [Fact]
        public async Task UpdateStudentProfileAsync_UpdatesProfile()
        {
            // Arrange
            var studentRegno = "REG001";
            var studentName = "Jane Doe";
            var studentPhoto = "photo.jpg";
            var cgpa = 3.8m;

            var student = new Student
            {
                StudentRegno = studentRegno,
                StudentName = "John Doe",
                StudentPhoto = "old.jpg",
                Cgpa = 3.5m
            };

            _mockContext.Setup(c => c.Students.FindAsync(studentRegno))
                .ReturnsAsync(student);
            _mockContext.Setup(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(1);

            // Act
            var result = await _service.UpdateStudentProfileAsync(studentRegno, studentName, studentPhoto, cgpa);

            // Assert
            Assert.True(result);
            Assert.Equal(studentName, student.StudentName);
            Assert.Equal(studentPhoto, student.StudentPhoto);
            Assert.Equal(cgpa, student.Cgpa);
            Assert.NotNull(student.UpdationDate);
            _mockContext.Verify(c => c.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task UpdateStudentProfileAsync_WhenStudentNotFound_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Students.FindAsync("NONEXISTENT"))
                .ReturnsAsync((Student)null);

            // Act
            var result = await _service.UpdateStudentProfileAsync("NONEXISTENT", "Name", "photo.jpg", 3.5m);

            // Assert
            Assert.False(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task UpdateStudentProfileAsync_WithNullOrEmptyRegno_ReturnsFalse(string regno)
        {
            // Act
            var result = await _service.UpdateStudentProfileAsync(regno, "Name", "photo.jpg", 3.5m);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateStudentProfileAsync_WhenExceptionThrown_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Students.FindAsync("REG001"))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _service.UpdateStudentProfileAsync("REG001", "Name", "photo.jpg", 3.5m);

            // Assert
            Assert.False(result);
        }

        #endregion

        #region GetStudentByRegnoAsync (StudentModel) Tests

        [Fact]
        public async Task GetStudentByRegnoAsync_StudentModel_ReturnsStudent()
        {
            // Arrange
            var studentRegno = "REG001";
            var students = new List<Student>
            {
                new Student
                {
                    StudentRegno = studentRegno,
                    StudentName = "John Doe",
                    Password = "password",
                    Cgpa = 3.5m
                }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.GetStudentByRegnoAsync(studentRegno);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(studentRegno, result.StudentRegno);
            Assert.Equal("John Doe", result.StudentName);
        }

        [Fact]
        public async Task GetStudentByRegnoAsync_StudentModel_WhenNotFound_ReturnsNull()
        {
            // Arrange
            var students = new List<Student>().AsQueryable();
            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.GetStudentByRegnoAsync("NONEXISTENT");

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetStudentByPincodeAsync Tests

        [Fact]
        public async Task GetStudentByPincodeAsync_ReturnsStudent()
        {
            // Arrange
            var pincode = "12345";
            var students = new List<Student>
            {
                new Student
                {
                    StudentRegno = "REG001",
                    Pincode = pincode,
                    StudentName = "John Doe"
                }
            }.AsQueryable();

            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.GetStudentByPincodeAsync(pincode);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(pincode, result.Pincode);
        }

        [Fact]
        public async Task GetStudentByPincodeAsync_WhenNotFound_ReturnsNull()
        {
            // Arrange
            var students = new List<Student>().AsQueryable();
            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _service.GetStudentByPincodeAsync("99999");

            // Assert
            Assert.Null(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetStudentByPincodeAsync_WithNullOrEmptyPincode_ReturnsNull(string pincode)
        {
            // Act
            var result = await _service.GetStudentByPincodeAsync(pincode);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetStudentByPincodeAsync_WhenExceptionThrown_ReturnsNull()
        {
            // Arrange
            _mockContext.Setup(c => c.Students).Throws(new Exception("Database error"));

            // Act
            var result = await _service.GetStudentByPincodeAsync("12345");

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetPrintableCourseEnrollmentDetailsAsync Tests

        [Fact]
        public async Task GetPrintableCourseEnrollmentDetailsAsync_ReturnsDetails()
        {
            // Arrange
            var studentRegno = "REG001";
            var enrollDate = DateTime.UtcNow;

            var enrollments = new List<Courseenroll>
            {
                new Courseenroll
                {
                    StudentRegno = studentRegno,
                    Course = 1,
                    Session = 1,
                    Department = 1,
                    Level = 1,
                    Semester = 1,
                    EnrollDate = enrollDate
                }
            }.AsQueryable();

            var courses = new List<Course>
            {
                new Course { Id = 1, CourseName = "Math", CourseCode = "MTH101", CourseUnit = "3" }
            }.AsQueryable();

            var sessions = new List<Session>
            {
                new Session { Id = 1, SessionName = "2023/2024" }
            }.AsQueryable();

            var departments = new List<Department>
            {
                new Department { Id = 1, DepartmentName = "Engineering" }
            }.AsQueryable();

            var levels = new List<Level>
            {
                new Level { Id = 1, LevelName = "100" }
            }.AsQueryable();

            var students = new List<Student>
            {
                new Student
                {
                    StudentRegno = studentRegno,
                    StudentName = "John Doe",
                    StudentPhoto = "photo.jpg",
                    Cgpa = 3.5m,
                    Creationdate = DateTime.UtcNow
                }
            }.AsQueryable();

            var semesters = new List<Semester>
            {
                new Semester { Id = 1, SemesterName = "First" }
            }.AsQueryable();

            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);
            _mockContext.Setup(c => c.Courses).Returns(CreateMockDbSet(courses).Object);
            _mockContext.Setup(c => c.Sessions).Returns(CreateMockDbSet(sessions).Object);
            _mockContext.Setup(c => c.Departments).Returns(CreateMockDbSet(departments).Object);
            _mockContext.Setup(c => c.Levels).Returns(CreateMockDbSet(levels).Object);
            _mockContext.Setup(c => c.Students).Returns(CreateMockDbSet(students).Object);
            _mockContext.Setup(c => c.Semesters).Returns(CreateMockDbSet(semesters).Object);

            // Act
            var result = await _service.GetPrintableCourseEnrollmentDetailsAsync(studentRegno);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Math", result.CourseName);
            Assert.Equal("John Doe", result.StudentName);
        }

        [Fact]
        public async Task GetPrintableCourseEnrollmentDetailsAsync_WhenNotFound_ReturnsNull()
        {
            // Arrange
            var enrollments = new List<Courseenroll>().AsQueryable();
            _mockContext.Setup(c => c.Courseenrolls).Returns(CreateMockDbSet(enrollments).Object);

            // Act
            var result = await _service.GetPrintableCourseEnrollmentDetailsAsync("NONEXISTENT");

            // Assert
            Assert.Null(result);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetPrintableCourseEnrollmentDetailsAsync_WithNullOrEmptyRegno_ReturnsNull(string regno)
        {
            // Act
            var result = await _service.GetPrintableCourseEnrollmentDetailsAsync(regno);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetPrintableCourseEnrollmentDetailsAsync_WhenExceptionThrown_ReturnsNull()
        {
            // Arrange
            _mockContext.Setup(c => c.Courseenrolls).Throws(new Exception("Database error"));

            // Act
            var result = await _service.GetPrintableCourseEnrollmentDetailsAsync("REG001");

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region Helper Methods

        private Mock<DbSet<T>> CreateMockDbSet<T>(IQueryable<T> data) where T : class
        {
            var mockSet = new Mock<DbSet<T>>();
            mockSet.As<IAsyncEnumerable<T>>()
                .Setup(m => m.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
                .Returns(new TestAsyncEnumerator<T>(data.GetEnumerator()));
            mockSet.As<IQueryable<T>>()
                .Setup(m => m.Provider)
                .Returns(new TestAsyncQueryProvider<T>(data.Provider));
            mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(data.Expression);
            mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(data.ElementType);
            mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(data.GetEnumerator());
            return mockSet;
        }

        #endregion
    }

    #region Test Async Helpers

    internal class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
    {
        private readonly IQueryProvider _inner;

        internal TestAsyncQueryProvider(IQueryProvider inner)
        {
            _inner = inner;
        }

        public IQueryable CreateQuery(System.Linq.Expressions.Expression expression)
        {
            return new TestAsyncEnumerable<TEntity>(expression);
        }

        public IQueryable<TElement> CreateQuery<TElement>(System.Linq.Expressions.Expression expression)
        {
            return new TestAsyncEnumerable<TElement>(expression);
        }

        public object Execute(System.Linq.Expressions.Expression expression)
        {
            return _inner.Execute(expression);
        }

        public TResult Execute<TResult>(System.Linq.Expressions.Expression expression)
        {
            return _inner.Execute<TResult>(expression);
        }

        public TResult ExecuteAsync<TResult>(System.Linq.Expressions.Expression expression, CancellationToken cancellationToken = default)
        {
            var resultType = typeof(TResult).GetGenericArguments()[0];
            var executionResult = typeof(IQueryProvider)
                .GetMethod(
                    name: nameof(IQueryProvider.Execute),
                    genericParameterCount: 1,
                    types: new[] { typeof(System.Linq.Expressions.Expression) })
                .MakeGenericMethod(resultType)
                .Invoke(this, new[] { expression });

            return (TResult)typeof(Task).GetMethod(nameof(Task.FromResult))
                .MakeGenericMethod(resultType)
                .Invoke(null, new[] { executionResult });
        }
    }

    internal class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
    {
        public TestAsyncEnumerable(IEnumerable<T> enumerable)
            : base(enumerable)
        { }

        public TestAsyncEnumerable(System.Linq.Expressions.Expression expression)
            : base(expression)
        { }

        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            return new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
        }

        IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);
    }

    internal class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
    {
        private readonly IEnumerator<T> _inner;

        public TestAsyncEnumerator(IEnumerator<T> inner)
        {
            _inner = inner;
        }

        public T Current => _inner.Current;

        public ValueTask<bool> MoveNextAsync()
        {
            return new ValueTask<bool>(_inner.MoveNext());
        }

        public ValueTask DisposeAsync()
        {
            _inner.Dispose();
            return new ValueTask();
        }
    }

    #endregion
}
