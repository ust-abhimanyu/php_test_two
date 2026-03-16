using System;
using System.Collections.Generic;
using System.Linq;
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
    public class AdminServiceTests
    {
        private readonly Mock<ApplicationDbContext> _mockContext;
        private readonly Mock<ILogger<AdminService>> _mockLogger;
        private readonly AdminService _adminService;

        public AdminServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .Options;
            _mockContext = new Mock<ApplicationDbContext>(options);
            _mockLogger = new Mock<ILogger<AdminService>>();
            _adminService = new AdminService(_mockContext.Object, _mockLogger.Object);
        }

        private Mock<DbSet<T>> CreateMockDbSet<T>(List<T> data) where T : class
        {
            var queryable = data.AsQueryable();
            var mockSet = new Mock<DbSet<T>>();

            mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(queryable.Provider);
            mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
            mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
            mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());

            return mockSet;
        }

        #region ValidateAdminPasswordAsync Tests

        [Fact]
        public async Task ValidateAdminPasswordAsync_WithNullPassword_ReturnsFalse()
        {
            // Act
            var result = await _adminService.ValidateAdminPasswordAsync(null);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task ValidateAdminPasswordAsync_WithEmptyPassword_ReturnsFalse()
        {
            // Act
            var result = await _adminService.ValidateAdminPasswordAsync(string.Empty);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task ValidateAdminPasswordAsync_WithWhitespacePassword_ReturnsFalse()
        {
            // Act
            var result = await _adminService.ValidateAdminPasswordAsync("   ");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task ValidateAdminPasswordAsync_WithValidPassword_ReturnsTrue()
        {
            // Arrange
            var admins = new List<Admin>
            {
                new Admin { Id = 1, Username = "admin", Password = "validPassword" }
            };
            var mockSet = CreateMockDbSet(admins);
            _mockContext.Setup(c => c.Admins).Returns(mockSet.Object);

            // Act
            var result = await _adminService.ValidateAdminPasswordAsync("validPassword");

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task ValidateAdminPasswordAsync_WithInvalidPassword_ReturnsFalse()
        {
            // Arrange
            var admins = new List<Admin>
            {
                new Admin { Id = 1, Username = "admin", Password = "validPassword" }
            };
            var mockSet = CreateMockDbSet(admins);
            _mockContext.Setup(c => c.Admins).Returns(mockSet.Object);

            // Act
            var result = await _adminService.ValidateAdminPasswordAsync("wrongPassword");

            // Assert
            Assert.False(result);
        }

        #endregion

        #region UpdateAdminPasswordAsync Tests

        [Fact]
        public async Task UpdateAdminPasswordAsync_WithNullPassword_ReturnsFalse()
        {
            // Act
            var result = await _adminService.UpdateAdminPasswordAsync(null);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAdminPasswordAsync_WithEmptyPassword_ReturnsFalse()
        {
            // Act
            var result = await _adminService.UpdateAdminPasswordAsync(string.Empty);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAdminPasswordAsync_WhenNoAdminExists_ReturnsFalse()
        {
            // Arrange
            var admins = new List<Admin>();
            var mockSet = CreateMockDbSet(admins);
            _mockContext.Setup(c => c.Admins).Returns(mockSet.Object);

            // Act
            var result = await _adminService.UpdateAdminPasswordAsync("newPassword");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateAdminPasswordAsync_WithValidPassword_UpdatesPasswordAndReturnsTrue()
        {
            // Arrange
            var admin = new Admin { Id = 1, Username = "admin", Password = "oldPassword" };
            var admins = new List<Admin> { admin };
            var mockSet = CreateMockDbSet(admins);
            _mockContext.Setup(c => c.Admins).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.UpdateAdminPasswordAsync("newPassword");

            // Assert
            Assert.True(result);
            Assert.Equal("newPassword", admin.Password);
            Assert.NotNull(admin.UpdationDate);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region CheckStudentRegnoAvailabilityAsync Tests

        [Fact]
        public async Task CheckStudentRegnoAvailabilityAsync_WithNullRegno_ReturnsFalse()
        {
            // Act
            var result = await _adminService.CheckStudentRegnoAvailabilityAsync(null);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task CheckStudentRegnoAvailabilityAsync_WithEmptyRegno_ReturnsFalse()
        {
            // Act
            var result = await _adminService.CheckStudentRegnoAvailabilityAsync(string.Empty);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task CheckStudentRegnoAvailabilityAsync_WhenStudentExists_ReturnsTrue()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student { StudentRegno = "REG001", StudentName = "John Doe" }
            };
            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _adminService.CheckStudentRegnoAvailabilityAsync("REG001");

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task CheckStudentRegnoAvailabilityAsync_WhenStudentDoesNotExist_ReturnsFalse()
        {
            // Arrange
            var students = new List<Student>();
            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _adminService.CheckStudentRegnoAvailabilityAsync("REG999");

            // Assert
            Assert.False(result);
        }

        #endregion

        #region CreateCourseAsync Tests

        [Fact]
        public async Task CreateCourseAsync_WithNullCourseCode_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateCourseAsync(null, "Course Name", "3", 30));
        }

        [Fact]
        public async Task CreateCourseAsync_WithEmptyCourseName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateCourseAsync("CS101", string.Empty, "3", 30));
        }

        [Fact]
        public async Task CreateCourseAsync_WithValidData_CreatesCourseAndReturnsModel()
        {
            // Arrange
            var mockSet = new Mock<DbSet<Course>>();
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.CreateCourseAsync("CS101", "Introduction to CS", "3", 30);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("CS101", result.CourseCode);
            Assert.Equal("Introduction to CS", result.CourseName);
            Assert.Equal("3", result.CourseUnit);
            Assert.Equal(30, result.NoofSeats);
            mockSet.Verify(m => m.AddAsync(It.IsAny<Course>(), default), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        [Fact]
        public async Task CreateCourseAsync_WithNullCourseUnit_UsesEmptyString()
        {
            // Arrange
            var mockSet = new Mock<DbSet<Course>>();
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.CreateCourseAsync("CS101", "Introduction to CS", null, 30);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(string.Empty, result.CourseUnit);
        }

        #endregion

        #region DeleteCourseWithDependencyCheckAsync Tests

        [Fact]
        public async Task DeleteCourseWithDependencyCheckAsync_WhenCourseNotFound_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Courses.FindAsync(It.IsAny<int>())).ReturnsAsync((Course)null);

            // Act
            var result = await _adminService.DeleteCourseWithDependencyCheckAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteCourseWithDependencyCheckAsync_WhenDependentEnrollmentsExist_ReturnsFalse()
        {
            // Arrange
            var course = new Course { Id = 1, CourseCode = "CS101" };
            _mockContext.Setup(c => c.Courses.FindAsync(1)).ReturnsAsync(course);

            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Id = 1, Course = 1 }
            };
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            // Act
            var result = await _adminService.DeleteCourseWithDependencyCheckAsync(1);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteCourseWithDependencyCheckAsync_WhenNoDependencies_DeletesAndReturnsTrue()
        {
            // Arrange
            var course = new Course { Id = 1, CourseCode = "CS101" };
            _mockContext.Setup(c => c.Courses.FindAsync(1)).ReturnsAsync(course);

            var enrollments = new List<Courseenroll>();
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            var mockCourseSet = new Mock<DbSet<Course>>();
            _mockContext.Setup(c => c.Courses).Returns(mockCourseSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.DeleteCourseWithDependencyCheckAsync(1);

            // Assert
            Assert.True(result);
            mockCourseSet.Verify(m => m.Remove(course), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetAllCoursesAsync Tests

        [Fact]
        public async Task GetAllCoursesAsync_ReturnsAllCourses()
        {
            // Arrange
            var courses = new List<Course>
            {
                new Course { Id = 1, CourseCode = "CS101", CourseName = "Intro to CS", CourseUnit = "3", NoofSeats = 30 },
                new Course { Id = 2, CourseCode = "CS102", CourseName = "Data Structures", CourseUnit = "4", NoofSeats = 25 }
            };
            var mockSet = CreateMockDbSet(courses);
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllCoursesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            Assert.Contains(result, c => c.CourseCode == "CS101");
            Assert.Contains(result, c => c.CourseCode == "CS102");
        }

        [Fact]
        public async Task GetAllCoursesAsync_WhenNoCoursesExist_ReturnsEmptyCollection()
        {
            // Arrange
            var courses = new List<Course>();
            var mockSet = CreateMockDbSet(courses);
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllCoursesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region CreateDepartmentAsync Tests

        [Fact]
        public async Task CreateDepartmentAsync_WithNullName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateDepartmentAsync(null));
        }

        [Fact]
        public async Task CreateDepartmentAsync_WithEmptyName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateDepartmentAsync(string.Empty));
        }

        [Fact]
        public async Task CreateDepartmentAsync_WithValidName_CreatesDepartmentAndReturnsModel()
        {
            // Arrange
            var mockSet = new Mock<DbSet<Department>>();
            _mockContext.Setup(c => c.Departments).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.CreateDepartmentAsync("Computer Science");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Computer Science", result.DepartmentName);
            mockSet.Verify(m => m.AddAsync(It.IsAny<Department>(), default), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region DeleteDepartmentAsync Tests

        [Fact]
        public async Task DeleteDepartmentAsync_WhenDepartmentNotFound_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Departments.FindAsync(It.IsAny<int>())).ReturnsAsync((Department)null);

            // Act
            var result = await _adminService.DeleteDepartmentAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteDepartmentAsync_WhenDependentEnrollmentsExist_ReturnsFalse()
        {
            // Arrange
            var department = new Department { Id = 1, DepartmentName = "CS" };
            _mockContext.Setup(c => c.Departments.FindAsync(1)).ReturnsAsync(department);

            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Id = 1, Department = 1 }
            };
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            // Act
            var result = await _adminService.DeleteDepartmentAsync(1);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteDepartmentAsync_WhenNoDependencies_DeletesAndReturnsTrue()
        {
            // Arrange
            var department = new Department { Id = 1, DepartmentName = "CS" };
            _mockContext.Setup(c => c.Departments.FindAsync(1)).ReturnsAsync(department);

            var enrollments = new List<Courseenroll>();
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            var mockDeptSet = new Mock<DbSet<Department>>();
            _mockContext.Setup(c => c.Departments).Returns(mockDeptSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.DeleteDepartmentAsync(1);

            // Assert
            Assert.True(result);
            mockDeptSet.Verify(m => m.Remove(department), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetAllDepartmentsAsync Tests

        [Fact]
        public async Task GetAllDepartmentsAsync_ReturnsAllDepartments()
        {
            // Arrange
            var departments = new List<Department>
            {
                new Department { Id = 1, DepartmentName = "Computer Science" },
                new Department { Id = 2, DepartmentName = "Mathematics" }
            };
            var mockSet = CreateMockDbSet(departments);
            _mockContext.Setup(c => c.Departments).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllDepartmentsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region UpdateCourseAsync Tests

        [Fact]
        public async Task UpdateCourseAsync_WhenCourseNotFound_ThrowsInvalidOperationException()
        {
            // Arrange
            _mockContext.Setup(c => c.Courses.FindAsync(It.IsAny<int>())).ReturnsAsync((Course)null);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _adminService.UpdateCourseAsync(999, "CS101", "Updated Course", "3", 30));
        }

        [Fact]
        public async Task UpdateCourseAsync_WithValidData_UpdatesCourseAndReturnsModel()
        {
            // Arrange
            var course = new Course { Id = 1, CourseCode = "CS101", CourseName = "Old Name" };
            _mockContext.Setup(c => c.Courses.FindAsync(1)).ReturnsAsync(course);

            var mockSet = new Mock<DbSet<Course>>();
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.UpdateCourseAsync(1, "CS102", "New Name", "4", 40);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("CS102", result.CourseCode);
            Assert.Equal("New Name", result.CourseName);
            Assert.Equal("4", result.CourseUnit);
            Assert.Equal(40, result.NoofSeats);
            mockSet.Verify(m => m.Update(course), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetCourseByIdForEditAsync Tests

        [Fact]
        public async Task GetCourseByIdForEditAsync_WhenCourseNotFound_ReturnsNull()
        {
            // Arrange
            var courses = new List<Course>();
            var mockSet = CreateMockDbSet(courses);
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetCourseByIdForEditAsync(999);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetCourseByIdForEditAsync_WhenCourseExists_ReturnsModel()
        {
            // Arrange
            var courses = new List<Course>
            {
                new Course { Id = 1, CourseCode = "CS101", CourseName = "Intro to CS" }
            };
            var mockSet = CreateMockDbSet(courses);
            _mockContext.Setup(c => c.Courses).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetCourseByIdForEditAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("CS101", result.CourseCode);
        }

        #endregion

        #region UpdateStudentProfileAsync Tests

        [Fact]
        public async Task UpdateStudentProfileAsync_WithNullRegno_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.UpdateStudentProfileAsync(null, "Name", "photo.jpg", 3.5m));
        }

        [Fact]
        public async Task UpdateStudentProfileAsync_WhenStudentNotFound_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Students.FindAsync(It.IsAny<string>())).ReturnsAsync((Student)null);

            // Act
            var result = await _adminService.UpdateStudentProfileAsync("REG999", "Name", "photo.jpg", 3.5m);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateStudentProfileAsync_WithValidData_UpdatesStudentAndReturnsTrue()
        {
            // Arrange
            var student = new Student { StudentRegno = "REG001", StudentName = "Old Name" };
            _mockContext.Setup(c => c.Students.FindAsync("REG001")).ReturnsAsync(student);

            var mockSet = new Mock<DbSet<Student>>();
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.UpdateStudentProfileAsync("REG001", "New Name", "newphoto.jpg", 3.8m);

            // Assert
            Assert.True(result);
            Assert.Equal("New Name", student.StudentName);
            Assert.Equal("newphoto.jpg", student.StudentPhoto);
            Assert.Equal(3.8m, student.Cgpa);
            mockSet.Verify(m => m.Update(student), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetStudentByRegnoForEditAsync Tests

        [Fact]
        public async Task GetStudentByRegnoForEditAsync_WithNullRegno_ReturnsNull()
        {
            // Act
            var result = await _adminService.GetStudentByRegnoForEditAsync(null);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetStudentByRegnoForEditAsync_WhenStudentNotFound_ReturnsNull()
        {
            // Arrange
            var students = new List<Student>();
            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetStudentByRegnoForEditAsync("REG999");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task GetStudentByRegnoForEditAsync_WhenStudentExists_ReturnsModel()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student { StudentRegno = "REG001", StudentName = "John Doe" }
            };
            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetStudentByRegnoForEditAsync("REG001");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("REG001", result.StudentRegno);
            Assert.Equal("John Doe", result.StudentName);
        }

        #endregion

        #region AuthenticateAdminAsync Tests

        [Fact]
        public async Task AuthenticateAdminAsync_WithNullUsername_ReturnsNull()
        {
            // Act
            var result = await _adminService.AuthenticateAdminAsync(null, "password");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AuthenticateAdminAsync_WithNullPassword_ReturnsNull()
        {
            // Act
            var result = await _adminService.AuthenticateAdminAsync("admin", null);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AuthenticateAdminAsync_WithInvalidCredentials_ReturnsNull()
        {
            // Arrange
            var admins = new List<Admin>
            {
                new Admin { Id = 1, Username = "admin", Password = "correctPassword" }
            };
            var mockSet = CreateMockDbSet(admins);
            _mockContext.Setup(c => c.Admins).Returns(mockSet.Object);

            // Act
            var result = await _adminService.AuthenticateAdminAsync("admin", "wrongPassword");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task AuthenticateAdminAsync_WithValidCredentials_ReturnsAdminModel()
        {
            // Arrange
            var admins = new List<Admin>
            {
                new Admin { Id = 1, Username = "admin", Password = "correctPassword" }
            };
            var mockSet = CreateMockDbSet(admins);
            _mockContext.Setup(c => c.Admins).Returns(mockSet.Object);

            // Act
            var result = await _adminService.AuthenticateAdminAsync("admin", "correctPassword");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
            Assert.Equal("admin", result.Username);
        }

        #endregion

        #region CreateLevelAsync Tests

        [Fact]
        public async Task CreateLevelAsync_WithNullName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateLevelAsync(null));
        }

        [Fact]
        public async Task CreateLevelAsync_WithValidName_CreatesLevelAndReturnsModel()
        {
            // Arrange
            var mockSet = new Mock<DbSet<Level>>();
            _mockContext.Setup(c => c.Levels).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.CreateLevelAsync("100 Level");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("100 Level", result.LevelName);
            mockSet.Verify(m => m.AddAsync(It.IsAny<Level>(), default), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region DeleteLevelAsync Tests

        [Fact]
        public async Task DeleteLevelAsync_WhenLevelNotFound_ReturnsFalse()
        {
            // Arrange
            var enrollments = new List<Courseenroll>();
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);
            _mockContext.Setup(c => c.Levels.FindAsync(It.IsAny<int>())).ReturnsAsync((Level)null);

            // Act
            var result = await _adminService.DeleteLevelAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteLevelAsync_WhenDependentEnrollmentsExist_ReturnsFalse()
        {
            // Arrange
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Id = 1, Level = 1 }
            };
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            // Act
            var result = await _adminService.DeleteLevelAsync(1);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteLevelAsync_WhenNoDependencies_DeletesAndReturnsTrue()
        {
            // Arrange
            var level = new Level { Id = 1, LevelName = "100 Level" };
            var enrollments = new List<Courseenroll>();
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);
            _mockContext.Setup(c => c.Levels.FindAsync(1)).ReturnsAsync(level);

            var mockLevelSet = new Mock<DbSet<Level>>();
            _mockContext.Setup(c => c.Levels).Returns(mockLevelSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.DeleteLevelAsync(1);

            // Assert
            Assert.True(result);
            mockLevelSet.Verify(m => m.Remove(level), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetAllLevelsAsync Tests

        [Fact]
        public async Task GetAllLevelsAsync_ReturnsAllLevels()
        {
            // Arrange
            var levels = new List<Level>
            {
                new Level { Id = 1, LevelName = "100 Level" },
                new Level { Id = 2, LevelName = "200 Level" }
            };
            var mockSet = CreateMockDbSet(levels);
            _mockContext.Setup(c => c.Levels).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllLevelsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region LogoutAdminAsync Tests

        [Fact]
        public async Task LogoutAdminAsync_ReturnsTrue()
        {
            // Act
            var result = await _adminService.LogoutAdminAsync();

            // Assert
            Assert.True(result);
        }

        #endregion

        #region DeleteStudentAsync Tests

        [Fact]
        public async Task DeleteStudentAsync_WithNullRegno_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.DeleteStudentAsync(null));
        }

        [Fact]
        public async Task DeleteStudentAsync_WhenStudentHasEnrollments_ReturnsFalse()
        {
            // Arrange
            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Id = 1, StudentRegno = "REG001" }
            };
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            // Act
            var result = await _adminService.DeleteStudentAsync("REG001");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteStudentAsync_WhenStudentHasUserLogs_ReturnsFalse()
        {
            // Arrange
            var enrollments = new List<Courseenroll>();
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            var userlogs = new List<Userlog>
            {
                new Userlog { Id = 1, StudentRegno = "REG001" }
            };
            var mockUserlogSet = CreateMockDbSet(userlogs);
            _mockContext.Setup(c => c.Userlogs).Returns(mockUserlogSet.Object);

            // Act
            var result = await _adminService.DeleteStudentAsync("REG001");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteStudentAsync_WhenStudentNotFound_ReturnsFalse()
        {
            // Arrange
            var enrollments = new List<Courseenroll>();
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            var userlogs = new List<Userlog>();
            var mockUserlogSet = CreateMockDbSet(userlogs);
            _mockContext.Setup(c => c.Userlogs).Returns(mockUserlogSet.Object);

            _mockContext.Setup(c => c.Students.FindAsync(It.IsAny<string>())).ReturnsAsync((Student)null);

            // Act
            var result = await _adminService.DeleteStudentAsync("REG999");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteStudentAsync_WhenNoDependencies_DeletesAndReturnsTrue()
        {
            // Arrange
            var student = new Student { StudentRegno = "REG001" };
            var enrollments = new List<Courseenroll>();
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            var userlogs = new List<Userlog>();
            var mockUserlogSet = CreateMockDbSet(userlogs);
            _mockContext.Setup(c => c.Userlogs).Returns(mockUserlogSet.Object);

            _mockContext.Setup(c => c.Students.FindAsync("REG001")).ReturnsAsync(student);

            var mockStudentSet = new Mock<DbSet<Student>>();
            _mockContext.Setup(c => c.Students).Returns(mockStudentSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.DeleteStudentAsync("REG001");

            // Assert
            Assert.True(result);
            mockStudentSet.Verify(m => m.Remove(student), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region UpdateStudentPasswordAsync Tests

        [Fact]
        public async Task UpdateStudentPasswordAsync_WithNullRegno_ReturnsFalse()
        {
            // Act
            var result = await _adminService.UpdateStudentPasswordAsync(null, "newPassword");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateStudentPasswordAsync_WithNullPassword_ReturnsFalse()
        {
            // Act
            var result = await _adminService.UpdateStudentPasswordAsync("REG001", null);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateStudentPasswordAsync_WhenStudentNotFound_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Students.FindAsync(It.IsAny<string>())).ReturnsAsync((Student)null);

            // Act
            var result = await _adminService.UpdateStudentPasswordAsync("REG999", "newPassword");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task UpdateStudentPasswordAsync_WithValidData_UpdatesPasswordAndReturnsTrue()
        {
            // Arrange
            var student = new Student { StudentRegno = "REG001", Password = "oldPassword" };
            _mockContext.Setup(c => c.Students.FindAsync("REG001")).ReturnsAsync(student);

            var mockSet = new Mock<DbSet<Student>>();
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.UpdateStudentPasswordAsync("REG001", "newPassword");

            // Assert
            Assert.True(result);
            Assert.Equal("newPassword", student.Password);
            mockSet.Verify(m => m.Update(student), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetAllStudentsAsync Tests

        [Fact]
        public async Task GetAllStudentsAsync_ReturnsAllStudents()
        {
            // Arrange
            var students = new List<Student>
            {
                new Student { StudentRegno = "REG001", StudentName = "John Doe" },
                new Student { StudentRegno = "REG002", StudentName = "Jane Smith" }
            };
            var mockSet = CreateMockDbSet(students);
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllStudentsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region CreateSemesterAsync Tests

        [Fact]
        public async Task CreateSemesterAsync_WithNullName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateSemesterAsync(null));
        }

        [Fact]
        public async Task CreateSemesterAsync_WithValidName_CreatesSemesterAndReturnsModel()
        {
            // Arrange
            var mockSet = new Mock<DbSet<Semester>>();
            _mockContext.Setup(c => c.Semesters).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.CreateSemesterAsync("First Semester");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("First Semester", result.SemesterName);
            mockSet.Verify(m => m.AddAsync(It.IsAny<Semester>(), default), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region DeleteSemesterAsync Tests

        [Fact]
        public async Task DeleteSemesterAsync_WhenSemesterNotFound_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Semesters.FindAsync(It.IsAny<int>())).ReturnsAsync((Semester)null);

            // Act
            var result = await _adminService.DeleteSemesterAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteSemesterAsync_WhenDependentEnrollmentsExist_ReturnsFalse()
        {
            // Arrange
            var semester = new Semester { Id = 1, SemesterName = "First" };
            _mockContext.Setup(c => c.Semesters.FindAsync(1)).ReturnsAsync(semester);

            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Id = 1, Semester = 1 }
            };
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            // Act
            var result = await _adminService.DeleteSemesterAsync(1);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteSemesterAsync_WhenNoDependencies_DeletesAndReturnsTrue()
        {
            // Arrange
            var semester = new Semester { Id = 1, SemesterName = "First" };
            _mockContext.Setup(c => c.Semesters.FindAsync(1)).ReturnsAsync(semester);

            var enrollments = new List<Courseenroll>();
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            var mockSemesterSet = new Mock<DbSet<Semester>>();
            _mockContext.Setup(c => c.Semesters).Returns(mockSemesterSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.DeleteSemesterAsync(1);

            // Assert
            Assert.True(result);
            mockSemesterSet.Verify(m => m.Remove(semester), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetAllSemestersAsync Tests

        [Fact]
        public async Task GetAllSemestersAsync_ReturnsAllSemesters()
        {
            // Arrange
            var semesters = new List<Semester>
            {
                new Semester { Id = 1, SemesterName = "First Semester" },
                new Semester { Id = 2, SemesterName = "Second Semester" }
            };
            var mockSet = CreateMockDbSet(semesters);
            _mockContext.Setup(c => c.Semesters).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllSemestersAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region CreateSessionAsync Tests

        [Fact]
        public async Task CreateSessionAsync_WithNullName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateSessionAsync(null));
        }

        [Fact]
        public async Task CreateSessionAsync_WithValidName_CreatesSessionAndReturnsModel()
        {
            // Arrange
            var mockSet = new Mock<DbSet<Session>>();
            _mockContext.Setup(c => c.Sessions).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.CreateSessionAsync("2023/2024");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("2023/2024", result.SessionName);
            mockSet.Verify(m => m.AddAsync(It.IsAny<Session>(), default), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region DeleteSessionAsync Tests

        [Fact]
        public async Task DeleteSessionAsync_WhenSessionNotFound_ReturnsFalse()
        {
            // Arrange
            _mockContext.Setup(c => c.Sessions.FindAsync(It.IsAny<int>())).ReturnsAsync((Session)null);

            // Act
            var result = await _adminService.DeleteSessionAsync(999);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteSessionAsync_WhenDependentEnrollmentsExist_ReturnsFalse()
        {
            // Arrange
            var session = new Session { Id = 1, SessionName = "2023/2024" };
            _mockContext.Setup(c => c.Sessions.FindAsync(1)).ReturnsAsync(session);

            var enrollments = new List<Courseenroll>
            {
                new Courseenroll { Id = 1, Session = 1 }
            };
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            // Act
            var result = await _adminService.DeleteSessionAsync(1);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task DeleteSessionAsync_WhenNoDependencies_DeletesAndReturnsTrue()
        {
            // Arrange
            var session = new Session { Id = 1, SessionName = "2023/2024" };
            _mockContext.Setup(c => c.Sessions.FindAsync(1)).ReturnsAsync(session);

            var enrollments = new List<Courseenroll>();
            var mockEnrollSet = CreateMockDbSet(enrollments);
            _mockContext.Setup(c => c.Courseenrolls).Returns(mockEnrollSet.Object);

            var mockSessionSet = new Mock<DbSet<Session>>();
            _mockContext.Setup(c => c.Sessions).Returns(mockSessionSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.DeleteSessionAsync(1);

            // Assert
            Assert.True(result);
            mockSessionSet.Verify(m => m.Remove(session), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion

        #region GetAllSessionsAsync Tests

        [Fact]
        public async Task GetAllSessionsAsync_ReturnsAllSessions()
        {
            // Arrange
            var sessions = new List<Session>
            {
                new Session { Id = 1, SessionName = "2023/2024" },
                new Session { Id = 2, SessionName = "2024/2025" }
            };
            var mockSet = CreateMockDbSet(sessions);
            _mockContext.Setup(c => c.Sessions).Returns(mockSet.Object);

            // Act
            var result = await _adminService.GetAllSessionsAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region CreateStudentAsync Tests

        [Fact]
        public async Task CreateStudentAsync_WithNullName_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateStudentAsync(null, "REG001", "password", "1234"));
        }

        [Fact]
        public async Task CreateStudentAsync_WithNullRegno_ThrowsArgumentException()
        {
            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() =>
                _adminService.CreateStudentAsync("John Doe", null, "password", "1234"));
        }

        [Fact]
        public async Task CreateStudentAsync_WhenStudentAlreadyExists_ThrowsInvalidOperationException()
        {
            // Arrange
            var existingStudent = new Student { StudentRegno = "REG001" };
            _mockContext.Setup(c => c.Students.FindAsync("REG001")).ReturnsAsync(existingStudent);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _adminService.CreateStudentAsync("John Doe", "REG001", "password", "1234"));
        }

        [Fact]
        public async Task CreateStudentAsync_WithValidData_CreatesStudentAndReturnsModel()
        {
            // Arrange
            _mockContext.Setup(c => c.Students.FindAsync(It.IsAny<string>())).ReturnsAsync((Student)null);

            var mockSet = new Mock<DbSet<Student>>();
            _mockContext.Setup(c => c.Students).Returns(mockSet.Object);
            _mockContext.Setup(c => c.SaveChangesAsync(default)).ReturnsAsync(1);

            // Act
            var result = await _adminService.CreateStudentAsync("John Doe", "REG001", "password", "1234");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("REG001", result.StudentRegno);
            Assert.Equal("John Doe", result.StudentName);
            Assert.Equal("password", result.Password);
            Assert.Equal("1234", result.Pincode);
            mockSet.Verify(m => m.AddAsync(It.IsAny<Student>(), default), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(default), Times.Once);
        }

        #endregion
    }
}
