using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ModernApiProjecttwo.Application.Models;
using ModernApiProjecttwo.Application.Interfaces;
using ModernApiProjecttwo.Application.Models;
using ModernApiProjecttwo.WebApi.Controllers;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace ModernApiProjecttwo.WebApi.Tests.Controllers
{
    public class StandaloneControllerTests
    {
        private readonly Mock<IStandaloneService> _mockStandaloneService;
        private readonly Mock<ILogger<StandaloneController>> _mockLogger;
        private readonly StandaloneController _controller;

        public StandaloneControllerTests()
        {
            _mockStandaloneService = new Mock<IStandaloneService>();
            _mockLogger = new Mock<ILogger<StandaloneController>>();
            _controller = new StandaloneController(_mockStandaloneService.Object, _mockLogger.Object);
        }

        #region ValidateStudentPassword Tests

        [Fact]
        public async Task ValidateStudentPassword_WithValidCredentials_ReturnsOkWithValidTrue()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", Password = "password123" };
            _mockStandaloneService.Setup(s => s.ValidateStudentPasswordAsync(model.StudentRegno, model.Password))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.ValidateStudentPassword(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var validProperty = value.GetType().GetProperty("valid");
            var messageProperty = value.GetType().GetProperty("message");
            Assert.NotNull(validProperty);
            Assert.NotNull(messageProperty);
            Assert.True((bool)validProperty.GetValue(value));
            Assert.Equal("Password is valid.", messageProperty.GetValue(value));
        }

        [Fact]
        public async Task ValidateStudentPassword_WithInvalidCredentials_ReturnsOkWithValidFalse()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", Password = "wrongpassword" };
            _mockStandaloneService.Setup(s => s.ValidateStudentPasswordAsync(model.StudentRegno, model.Password))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.ValidateStudentPassword(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var validProperty = value.GetType().GetProperty("valid");
            var messageProperty = value.GetType().GetProperty("message");
            Assert.NotNull(validProperty);
            Assert.NotNull(messageProperty);
            Assert.False((bool)validProperty.GetValue(value));
            Assert.Equal("Invalid password.", messageProperty.GetValue(value));
        }

        [Fact]
        public async Task ValidateStudentPassword_WithEmptyRegno_ReturnsBadRequest()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "", Password = "password123" };

            // Act
            var result = await _controller.ValidateStudentPassword(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number and password are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task ValidateStudentPassword_WithEmptyPassword_ReturnsBadRequest()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", Password = "" };

            // Act
            var result = await _controller.ValidateStudentPassword(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number and password are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task ValidateStudentPassword_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", Password = "password123" };
            _mockStandaloneService.Setup(s => s.ValidateStudentPasswordAsync(model.StudentRegno, model.Password))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.ValidateStudentPassword(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while validating the password.", statusCodeResult.Value);
        }

        #endregion

        #region ChangeStudentPassword Tests

        [Fact]
        public async Task ChangeStudentPassword_WithValidData_ReturnsOkWithSuccess()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", Password = "newpassword123" };
            _mockStandaloneService.Setup(s => s.UpdateStudentPasswordAsync(model.StudentRegno, model.Password))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.ChangeStudentPassword(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var successProperty = value.GetType().GetProperty("success");
            var messageProperty = value.GetType().GetProperty("message");
            Assert.NotNull(successProperty);
            Assert.NotNull(messageProperty);
            Assert.True((bool)successProperty.GetValue(value));
            Assert.Equal("Password updated successfully.", messageProperty.GetValue(value));
        }

        [Fact]
        public async Task ChangeStudentPassword_WhenStudentNotFound_ReturnsNotFound()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG999", Password = "newpassword123" };
            _mockStandaloneService.Setup(s => s.UpdateStudentPasswordAsync(model.StudentRegno, model.Password))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.ChangeStudentPassword(model);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Student not found or password update failed.", notFoundResult.Value);
        }

        [Fact]
        public async Task ChangeStudentPassword_WithEmptyRegno_ReturnsBadRequest()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "", Password = "newpassword123" };

            // Act
            var result = await _controller.ChangeStudentPassword(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number and new password are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task ChangeStudentPassword_WithEmptyPassword_ReturnsBadRequest()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", Password = "" };

            // Act
            var result = await _controller.ChangeStudentPassword(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number and new password are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task ChangeStudentPassword_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", Password = "newpassword123" };
            _mockStandaloneService.Setup(s => s.UpdateStudentPasswordAsync(model.StudentRegno, model.Password))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.ChangeStudentPassword(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while changing the password.", statusCodeResult.Value);
        }

        #endregion

        #region CheckStudentEnrollment Tests

        [Fact]
        public async Task CheckStudentEnrollment_WhenEnrolled_ReturnsOkWithEnrolledTrue()
        {
            // Arrange
            int courseId = 1;
            string studentRegno = "REG001";
            _mockStandaloneService.Setup(s => s.IsStudentEnrolledInCourseAsync(courseId, studentRegno))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.CheckStudentEnrollment(courseId, studentRegno);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var enrolledProperty = value.GetType().GetProperty("enrolled");
            Assert.NotNull(enrolledProperty);
            Assert.True((bool)enrolledProperty.GetValue(value));
        }

        [Fact]
        public async Task CheckStudentEnrollment_WhenNotEnrolled_ReturnsOkWithEnrolledFalse()
        {
            // Arrange
            int courseId = 1;
            string studentRegno = "REG001";
            _mockStandaloneService.Setup(s => s.IsStudentEnrolledInCourseAsync(courseId, studentRegno))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.CheckStudentEnrollment(courseId, studentRegno);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var enrolledProperty = value.GetType().GetProperty("enrolled");
            Assert.NotNull(enrolledProperty);
            Assert.False((bool)enrolledProperty.GetValue(value));
        }

        [Fact]
        public async Task CheckStudentEnrollment_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            int courseId = 1;
            string studentRegno = "REG001";
            _mockStandaloneService.Setup(s => s.IsStudentEnrolledInCourseAsync(courseId, studentRegno))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.CheckStudentEnrollment(courseId, studentRegno);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while checking enrollment status.", statusCodeResult.Value);
        }

        #endregion

        #region GetCourseEnrollmentCount Tests

        [Fact]
        public async Task GetCourseEnrollmentCount_WithValidCourseId_ReturnsOkWithCount()
        {
            // Arrange
            int courseId = 1;
            int expectedCount = 25;
            _mockStandaloneService.Setup(s => s.GetCourseEnrollmentCountAsync(courseId))
                .ReturnsAsync(expectedCount);

            // Act
            var result = await _controller.GetCourseEnrollmentCount(courseId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var courseIdProperty = value.GetType().GetProperty("courseId");
            var enrollmentCountProperty = value.GetType().GetProperty("enrollmentCount");
            Assert.NotNull(courseIdProperty);
            Assert.NotNull(enrollmentCountProperty);
            Assert.Equal(courseId, courseIdProperty.GetValue(value));
            Assert.Equal(expectedCount, enrollmentCountProperty.GetValue(value));
        }

        [Fact]
        public async Task GetCourseEnrollmentCount_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            int courseId = 1;
            _mockStandaloneService.Setup(s => s.GetCourseEnrollmentCountAsync(courseId))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetCourseEnrollmentCount(courseId);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving enrollment count.", statusCodeResult.Value);
        }

        #endregion

        #region GetCourseAvailableSeats Tests

        [Fact]
        public async Task GetCourseAvailableSeats_WithValidCourseId_ReturnsOkWithSeats()
        {
            // Arrange
            int courseId = 1;
            int expectedSeats = 15;
            _mockStandaloneService.Setup(s => s.GetCourseAvailableSeatsAsync(courseId))
                .ReturnsAsync(expectedSeats);

            // Act
            var result = await _controller.GetCourseAvailableSeats(courseId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var courseIdProperty = value.GetType().GetProperty("courseId");
            var availableSeatsProperty = value.GetType().GetProperty("availableSeats");
            Assert.NotNull(courseIdProperty);
            Assert.NotNull(availableSeatsProperty);
            Assert.Equal(courseId, courseIdProperty.GetValue(value));
            Assert.Equal(expectedSeats, availableSeatsProperty.GetValue(value));
        }

        [Fact]
        public async Task GetCourseAvailableSeats_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            int courseId = 1;
            _mockStandaloneService.Setup(s => s.GetCourseAvailableSeatsAsync(courseId))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetCourseAvailableSeats(courseId);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving available seats.", statusCodeResult.Value);
        }

        #endregion

        #region GetEnrollmentHistory Tests

        [Fact]
        public async Task GetEnrollmentHistory_WithValidRegno_ReturnsOkWithEnrollments()
        {
            // Arrange
            string studentRegno = "REG001";
            var expectedEnrollments = new List<CourseEnrollmentDetailsModel>
            {
                new CourseEnrollmentDetailsModel { CourseId = 1, CourseName = "Math 101" },
                new CourseEnrollmentDetailsModel { CourseId = 2, CourseName = "Physics 101" }
            };
            _mockStandaloneService.Setup(s => s.GetCourseenrollsDetailsFromEnrollHistoryAsync(studentRegno))
                .ReturnsAsync(expectedEnrollments);

            // Act
            var result = await _controller.GetEnrollmentHistory(studentRegno);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var enrollments = Assert.IsAssignableFrom<IEnumerable<CourseEnrollmentDetailsModel>>(okResult.Value);
            Assert.Equal(expectedEnrollments, enrollments);
        }

        [Fact]
        public async Task GetEnrollmentHistory_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            string studentRegno = "REG001";
            _mockStandaloneService.Setup(s => s.GetCourseenrollsDetailsFromEnrollHistoryAsync(studentRegno))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetEnrollmentHistory(studentRegno);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving enrollment history.", statusCodeResult.Value);
        }

        #endregion

        #region CreateCourseEnrollment Tests

        [Fact]
        public async Task CreateCourseEnrollment_WithValidData_ReturnsOkWithEnrollment()
        {
            // Arrange
            var model = new CourseEnrollModel { StudentRegno = "REG001", CourseId = 1 };
            var expectedEnrollment = new CourseEnrollModel { Id = 1, StudentRegno = "REG001", CourseId = 1 };
            _mockStandaloneService.Setup(s => s.CreateCourseenrollAsync(model))
                .ReturnsAsync(expectedEnrollment);

            // Act
            var result = await _controller.CreateCourseEnrollment(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var successProperty = value.GetType().GetProperty("success");
            var messageProperty = value.GetType().GetProperty("message");
            var enrollmentProperty = value.GetType().GetProperty("enrollment");
            Assert.NotNull(successProperty);
            Assert.NotNull(messageProperty);
            Assert.NotNull(enrollmentProperty);
            Assert.True((bool)successProperty.GetValue(value));
            Assert.Equal("Course enrollment created successfully.", messageProperty.GetValue(value));
            Assert.Equal(expectedEnrollment, enrollmentProperty.GetValue(value));
        }

        [Fact]
        public async Task CreateCourseEnrollment_WhenServiceReturnsNull_ReturnsBadRequest()
        {
            // Arrange
            var model = new CourseEnrollModel { StudentRegno = "REG001", CourseId = 1 };
            _mockStandaloneService.Setup(s => s.CreateCourseenrollAsync(model))
                .ReturnsAsync((CourseEnrollModel)null);

            // Act
            var result = await _controller.CreateCourseEnrollment(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Failed to create course enrollment.", badRequestResult.Value);
        }

        [Fact]
        public async Task CreateCourseEnrollment_WithEmptyRegno_ReturnsBadRequest()
        {
            // Arrange
            var model = new CourseEnrollModel { StudentRegno = "", CourseId = 1 };

            // Act
            var result = await _controller.CreateCourseEnrollment(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number is required.", badRequestResult.Value);
        }

        [Fact]
        public async Task CreateCourseEnrollment_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var model = new CourseEnrollModel { StudentRegno = "REG001", CourseId = 1 };
            _mockStandaloneService.Setup(s => s.CreateCourseenrollAsync(model))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.CreateCourseEnrollment(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while creating the enrollment.", statusCodeResult.Value);
        }

        #endregion

        #region GetStudentByRegno Tests

        [Fact]
        public async Task GetStudentByRegno_WithValidRegno_ReturnsOkWithStudent()
        {
            // Arrange
            string studentRegno = "REG001";
            var expectedStudent = new StudentModel { StudentRegno = studentRegno, StudentName = "John Doe" };
            _mockStandaloneService.Setup(s => s.GetStudentByRegnoAsync(studentRegno))
                .ReturnsAsync(expectedStudent);

            // Act
            var result = await _controller.GetStudentByRegno(studentRegno);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var student = Assert.IsType<StudentModel>(okResult.Value);
            Assert.Equal(expectedStudent, student);
        }

        [Fact]
        public async Task GetStudentByRegno_WhenStudentNotFound_ReturnsNotFound()
        {
            // Arrange
            string studentRegno = "REG999";
            _mockStandaloneService.Setup(s => s.GetStudentByRegnoAsync(studentRegno))
                .ReturnsAsync((StudentModel)null);

            // Act
            var result = await _controller.GetStudentByRegno(studentRegno);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Student not found.", notFoundResult.Value);
        }

        [Fact]
        public async Task GetStudentByRegno_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            string studentRegno = "REG001";
            _mockStandaloneService.Setup(s => s.GetStudentByRegnoAsync(studentRegno))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetStudentByRegno(studentRegno);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving student information.", statusCodeResult.Value);
        }

        #endregion

        #region GetAllSessions Tests

        [Fact]
        public async Task GetAllSessions_ReturnsOkWithSessions()
        {
            // Arrange
            var expectedSessions = new List<SessionModel>
            {
                new SessionModel { Id = 1, SessionName = "2023/2024" },
                new SessionModel { Id = 2, SessionName = "2024/2025" }
            };
            _mockStandaloneService.Setup(s => s.GetAllSessionsAsync())
                .ReturnsAsync(expectedSessions);

            // Act
            var result = await _controller.GetAllSessions();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var sessions = Assert.IsAssignableFrom<IEnumerable<SessionModel>>(okResult.Value);
            Assert.Equal(expectedSessions, sessions);
        }

        [Fact]
        public async Task GetAllSessions_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            _mockStandaloneService.Setup(s => s.GetAllSessionsAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetAllSessions();

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving sessions.", statusCodeResult.Value);
        }

        #endregion

        #region GetAllDepartments Tests

        [Fact]
        public async Task GetAllDepartments_ReturnsOkWithDepartments()
        {
            // Arrange
            var expectedDepartments = new List<DepartmentModel>
            {
                new DepartmentModel { Id = 1, DepartmentName = "Computer Science" },
                new DepartmentModel { Id = 2, DepartmentName = "Mathematics" }
            };
            _mockStandaloneService.Setup(s => s.GetAllDepartmentsAsync())
                .ReturnsAsync(expectedDepartments);

            // Act
            var result = await _controller.GetAllDepartments();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var departments = Assert.IsAssignableFrom<IEnumerable<DepartmentModel>>(okResult.Value);
            Assert.Equal(expectedDepartments, departments);
        }

        [Fact]
        public async Task GetAllDepartments_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            _mockStandaloneService.Setup(s => s.GetAllDepartmentsAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetAllDepartments();

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving departments.", statusCodeResult.Value);
        }

        #endregion

        #region GetAllLevels Tests

        [Fact]
        public async Task GetAllLevels_ReturnsOkWithLevels()
        {
            // Arrange
            var expectedLevels = new List<LevelModel>
            {
                new LevelModel { Id = 1, LevelName = "100" },
                new LevelModel { Id = 2, LevelName = "200" }
            };
            _mockStandaloneService.Setup(s => s.GetAllLevelsForEnrollmentAsync())
                .ReturnsAsync(expectedLevels);

            // Act
            var result = await _controller.GetAllLevels();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var levels = Assert.IsAssignableFrom<IEnumerable<LevelModel>>(okResult.Value);
            Assert.Equal(expectedLevels, levels);
        }

        [Fact]
        public async Task GetAllLevels_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            _mockStandaloneService.Setup(s => s.GetAllLevelsForEnrollmentAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetAllLevels();

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving levels.", statusCodeResult.Value);
        }

        #endregion

        #region GetAllSemesters Tests

        [Fact]
        public async Task GetAllSemesters_ReturnsOkWithSemesters()
        {
            // Arrange
            var expectedSemesters = new List<SemesterModel>
            {
                new SemesterModel { Id = 1, SemesterName = "First" },
                new SemesterModel { Id = 2, SemesterName = "Second" }
            };
            _mockStandaloneService.Setup(s => s.GetAllSemestersForEnrollmentAsync())
                .ReturnsAsync(expectedSemesters);

            // Act
            var result = await _controller.GetAllSemesters();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var semesters = Assert.IsAssignableFrom<IEnumerable<SemesterModel>>(okResult.Value);
            Assert.Equal(expectedSemesters, semesters);
        }

        [Fact]
        public async Task GetAllSemesters_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            _mockStandaloneService.Setup(s => s.GetAllSemestersForEnrollmentAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetAllSemesters();

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving semesters.", statusCodeResult.Value);
        }

        #endregion

        #region GetAllCourses Tests

        [Fact]
        public async Task GetAllCourses_ReturnsOkWithCourses()
        {
            // Arrange
            var expectedCourses = new List<CourseModel>
            {
                new CourseModel { Id = 1, CourseName = "Math 101" },
                new CourseModel { Id = 2, CourseName = "Physics 101" }
            };
            _mockStandaloneService.Setup(s => s.GetAllCoursesForEnrollmentAsync())
                .ReturnsAsync(expectedCourses);

            // Act
            var result = await _controller.GetAllCourses();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var courses = Assert.IsAssignableFrom<IEnumerable<CourseModel>>(okResult.Value);
            Assert.Equal(expectedCourses, courses);
        }

        [Fact]
        public async Task GetAllCourses_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            _mockStandaloneService.Setup(s => s.GetAllCoursesForEnrollmentAsync())
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetAllCourses();

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving courses.", statusCodeResult.Value);
        }

        #endregion

        #region LoginStudent Tests

        [Fact]
        public async Task LoginStudent_WithValidCredentials_ReturnsOkWithStudent()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", Password = "password123" };
            var expectedStudent = new StudentModel { StudentRegno = "REG001", StudentName = "John Doe" };
            _mockStandaloneService.Setup(s => s.AuthenticateStudentAsync(model.StudentRegno, model.Password))
                .ReturnsAsync(expectedStudent);

            // Act
            var result = await _controller.LoginStudent(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var successProperty = value.GetType().GetProperty("success");
            var messageProperty = value.GetType().GetProperty("message");
            var studentProperty = value.GetType().GetProperty("student");
            Assert.NotNull(successProperty);
            Assert.NotNull(messageProperty);
            Assert.NotNull(studentProperty);
            Assert.True((bool)successProperty.GetValue(value));
            Assert.Equal("Login successful.", messageProperty.GetValue(value));
            Assert.Equal(expectedStudent, studentProperty.GetValue(value));
        }

        [Fact]
        public async Task LoginStudent_WithInvalidCredentials_ReturnsUnauthorized()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", Password = "wrongpassword" };
            _mockStandaloneService.Setup(s => s.AuthenticateStudentAsync(model.StudentRegno, model.Password))
                .ReturnsAsync((StudentModel)null);

            // Act
            var result = await _controller.LoginStudent(model);

            // Assert
            var unauthorizedResult = Assert.IsType<UnauthorizedObjectResult>(result);
            Assert.Equal("Invalid registration number or password.", unauthorizedResult.Value);
        }

        [Fact]
        public async Task LoginStudent_WithEmptyRegno_ReturnsBadRequest()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "", Password = "password123" };

            // Act
            var result = await _controller.LoginStudent(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Registration number and password are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task LoginStudent_WithEmptyPassword_ReturnsBadRequest()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", Password = "" };

            // Act
            var result = await _controller.LoginStudent(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Registration number and password are required.", badRequestResult.Value);
        }

        [Fact]
        public async Task LoginStudent_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", Password = "password123" };
            _mockStandaloneService.Setup(s => s.AuthenticateStudentAsync(model.StudentRegno, model.Password))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.LoginStudent(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred during login.", statusCodeResult.Value);
        }

        #endregion

        #region CreateLoginLog Tests

        [Fact]
        public async Task CreateLoginLog_WithValidData_ReturnsOkWithLog()
        {
            // Arrange
            var model = new UserlogModel { StudentRegno = "REG001", Userip = new byte[] { 192, 168, 1, 1 }, Status = 1 };
            var expectedLog = new UserlogModel { Id = 1, StudentRegno = "REG001" };
            _mockStandaloneService.Setup(s => s.CreateUserLoginLogAsync(model.StudentRegno, model.Userip, model.Status.Value))
                .ReturnsAsync(expectedLog);

            // Act
            var result = await _controller.CreateLoginLog(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var successProperty = value.GetType().GetProperty("success");
            var messageProperty = value.GetType().GetProperty("message");
            var logProperty = value.GetType().GetProperty("log");
            Assert.NotNull(successProperty);
            Assert.NotNull(messageProperty);
            Assert.NotNull(logProperty);
            Assert.True((bool)successProperty.GetValue(value));
            Assert.Equal("Login log created successfully.", messageProperty.GetValue(value));
            Assert.Equal(expectedLog, logProperty.GetValue(value));
        }

        [Fact]
        public async Task CreateLoginLog_WithNullUserip_UsesEmptyByteArray()
        {
            // Arrange
            var model = new UserlogModel { StudentRegno = "REG001", Userip = null, Status = 1 };
            var expectedLog = new UserlogModel { Id = 1, StudentRegno = "REG001" };
            _mockStandaloneService.Setup(s => s.CreateUserLoginLogAsync(model.StudentRegno, It.IsAny<byte[]>(), 1))
                .ReturnsAsync(expectedLog);

            // Act
            var result = await _controller.CreateLoginLog(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            _mockStandaloneService.Verify(s => s.CreateUserLoginLogAsync(model.StudentRegno, It.Is<byte[]>(b => b.Length == 0), 1), Times.Once);
        }

        [Fact]
        public async Task CreateLoginLog_WithNullStatus_UsesDefaultValue()
        {
            // Arrange
            var model = new UserlogModel { StudentRegno = "REG001", Userip = new byte[] { 192, 168, 1, 1 }, Status = null };
            var expectedLog = new UserlogModel { Id = 1, StudentRegno = "REG001" };
            _mockStandaloneService.Setup(s => s.CreateUserLoginLogAsync(model.StudentRegno, model.Userip, 1))
                .ReturnsAsync(expectedLog);

            // Act
            var result = await _controller.CreateLoginLog(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            _mockStandaloneService.Verify(s => s.CreateUserLoginLogAsync(model.StudentRegno, model.Userip, 1), Times.Once);
        }

        [Fact]
        public async Task CreateLoginLog_WhenServiceReturnsNull_ReturnsBadRequest()
        {
            // Arrange
            var model = new UserlogModel { StudentRegno = "REG001", Userip = new byte[] { 192, 168, 1, 1 }, Status = 1 };
            _mockStandaloneService.Setup(s => s.CreateUserLoginLogAsync(model.StudentRegno, model.Userip, model.Status.Value))
                .ReturnsAsync((UserlogModel)null);

            // Act
            var result = await _controller.CreateLoginLog(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Failed to create login log.", badRequestResult.Value);
        }

        [Fact]
        public async Task CreateLoginLog_WithEmptyRegno_ReturnsBadRequest()
        {
            // Arrange
            var model = new UserlogModel { StudentRegno = "", Userip = new byte[] { 192, 168, 1, 1 }, Status = 1 };

            // Act
            var result = await _controller.CreateLoginLog(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number is required.", badRequestResult.Value);
        }

        [Fact]
        public async Task CreateLoginLog_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var model = new UserlogModel { StudentRegno = "REG001", Userip = new byte[] { 192, 168, 1, 1 }, Status = 1 };
            _mockStandaloneService.Setup(s => s.CreateUserLoginLogAsync(model.StudentRegno, model.Userip, model.Status.Value))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.CreateLoginLog(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while creating the login log.", statusCodeResult.Value);
        }

        #endregion

        #region LogoutStudent Tests

        [Fact]
        public async Task LogoutStudent_WithValidData_ReturnsOkWithSuccess()
        {
            // Arrange
            var model = new UserlogModel { StudentRegno = "REG001" };
            _mockStandaloneService.Setup(s => s.UpdateUserlogLogoutAsync(model.StudentRegno, It.IsAny<DateTime>()))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.LogoutStudent(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var successProperty = value.GetType().GetProperty("success");
            var messageProperty = value.GetType().GetProperty("message");
            Assert.NotNull(successProperty);
            Assert.NotNull(messageProperty);
            Assert.True((bool)successProperty.GetValue(value));
            Assert.Equal("Logout recorded successfully.", messageProperty.GetValue(value));
        }

        [Fact]
        public async Task LogoutStudent_WhenServiceReturnsFalse_ReturnsNotFound()
        {
            // Arrange
            var model = new UserlogModel { StudentRegno = "REG999" };
            _mockStandaloneService.Setup(s => s.UpdateUserlogLogoutAsync(model.StudentRegno, It.IsAny<DateTime>()))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.LogoutStudent(model);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Student log entry not found or logout update failed.", notFoundResult.Value);
        }

        [Fact]
        public async Task LogoutStudent_WithEmptyRegno_ReturnsBadRequest()
        {
            // Arrange
            var model = new UserlogModel { StudentRegno = "" };

            // Act
            var result = await _controller.LogoutStudent(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number is required.", badRequestResult.Value);
        }

        [Fact]
        public async Task LogoutStudent_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var model = new UserlogModel { StudentRegno = "REG001" };
            _mockStandaloneService.Setup(s => s.UpdateUserlogLogoutAsync(model.StudentRegno, It.IsAny<DateTime>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.LogoutStudent(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while recording logout.", statusCodeResult.Value);
        }

        #endregion

        #region UpdateStudentProfile Tests

        [Fact]
        public async Task UpdateStudentProfile_WithValidData_ReturnsOkWithSuccess()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", StudentName = "John Doe", StudentPhoto = "photo.jpg", Cgpa = 3.5m };
            _mockStandaloneService.Setup(s => s.UpdateStudentProfileAsync(model.StudentRegno, model.StudentName, model.StudentPhoto, model.Cgpa.Value))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.UpdateStudentProfile(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var successProperty = value.GetType().GetProperty("success");
            var messageProperty = value.GetType().GetProperty("message");
            Assert.NotNull(successProperty);
            Assert.NotNull(messageProperty);
            Assert.True((bool)successProperty.GetValue(value));
            Assert.Equal("Profile updated successfully.", messageProperty.GetValue(value));
        }

        [Fact]
        public async Task UpdateStudentProfile_WithNullValues_UsesDefaults()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", StudentName = null, StudentPhoto = null, Cgpa = null };
            _mockStandaloneService.Setup(s => s.UpdateStudentProfileAsync(model.StudentRegno, string.Empty, string.Empty, 0.0m))
                .ReturnsAsync(true);

            // Act
            var result = await _controller.UpdateStudentProfile(model);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            _mockStandaloneService.Verify(s => s.UpdateStudentProfileAsync(model.StudentRegno, string.Empty, string.Empty, 0.0m), Times.Once);
        }

        [Fact]
        public async Task UpdateStudentProfile_WhenServiceReturnsFalse_ReturnsNotFound()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG999", StudentName = "John Doe", StudentPhoto = "photo.jpg", Cgpa = 3.5m };
            _mockStandaloneService.Setup(s => s.UpdateStudentProfileAsync(model.StudentRegno, model.StudentName, model.StudentPhoto, model.Cgpa.Value))
                .ReturnsAsync(false);

            // Act
            var result = await _controller.UpdateStudentProfile(model);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Student not found or profile update failed.", notFoundResult.Value);
        }

        [Fact]
        public async Task UpdateStudentProfile_WithEmptyRegno_ReturnsBadRequest()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "", StudentName = "John Doe", StudentPhoto = "photo.jpg", Cgpa = 3.5m };

            // Act
            var result = await _controller.UpdateStudentProfile(model);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Student registration number is required.", badRequestResult.Value);
        }

        [Fact]
        public async Task UpdateStudentProfile_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var model = new StudentModel { StudentRegno = "REG001", StudentName = "John Doe", StudentPhoto = "photo.jpg", Cgpa = 3.5m };
            _mockStandaloneService.Setup(s => s.UpdateStudentProfileAsync(model.StudentRegno, model.StudentName, model.StudentPhoto, model.Cgpa.Value))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.UpdateStudentProfile(model);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while updating the profile.", statusCodeResult.Value);
        }

        #endregion

        #region GetStudentProfile Tests

        [Fact]
        public async Task GetStudentProfile_WithValidRegno_ReturnsOkWithStudent()
        {
            // Arrange
            string studentRegno = "REG001";
            var expectedStudent = new StudentModel { StudentRegno = studentRegno, StudentName = "John Doe" };
            _mockStandaloneService.Setup(s => s.GetStudentByRegnoAsync(studentRegno))
                .ReturnsAsync(expectedStudent);

            // Act
            var result = await _controller.GetStudentProfile(studentRegno);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var student = Assert.IsType<StudentModel>(okResult.Value);
            Assert.Equal(expectedStudent, student);
        }

        [Fact]
        public async Task GetStudentProfile_WhenStudentNotFound_ReturnsNotFound()
        {
            // Arrange
            string studentRegno = "REG999";
            _mockStandaloneService.Setup(s => s.GetStudentByRegnoAsync(studentRegno))
                .ReturnsAsync((StudentModel)null);

            // Act
            var result = await _controller.GetStudentProfile(studentRegno);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Student not found.", notFoundResult.Value);
        }

        [Fact]
        public async Task GetStudentProfile_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            string studentRegno = "REG001";
            _mockStandaloneService.Setup(s => s.GetStudentByRegnoAsync(studentRegno))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetStudentProfile(studentRegno);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving the profile.", statusCodeResult.Value);
        }

        #endregion

        #region VerifyStudentByPincode Tests

        [Fact]
        public async Task VerifyStudentByPincode_WithValidPincode_ReturnsOkWithStudent()
        {
            // Arrange
            string pincode = "123456";
            var expectedStudent = new StudentModel { StudentRegno = "REG001", StudentName = "John Doe" };
            _mockStandaloneService.Setup(s => s.GetStudentByPincodeAsync(pincode))
                .ReturnsAsync(expectedStudent);

            // Act
            var result = await _controller.VerifyStudentByPincode(pincode);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var value = okResult.Value;
            var verifiedProperty = value.GetType().GetProperty("verified");
            var studentProperty = value.GetType().GetProperty("student");
            Assert.NotNull(verifiedProperty);
            Assert.NotNull(studentProperty);
            Assert.True((bool)verifiedProperty.GetValue(value));
            Assert.Equal(expectedStudent, studentProperty.GetValue(value));
        }

        [Fact]
        public async Task VerifyStudentByPincode_WithInvalidPincode_ReturnsNotFound()
        {
            // Arrange
            string pincode = "999999";
            _mockStandaloneService.Setup(s => s.GetStudentByPincodeAsync(pincode))
                .ReturnsAsync((StudentModel)null);

            // Act
            var result = await _controller.VerifyStudentByPincode(pincode);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Invalid pincode or student not found.", notFoundResult.Value);
        }

        [Fact]
        public async Task VerifyStudentByPincode_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            string pincode = "123456";
            _mockStandaloneService.Setup(s => s.GetStudentByPincodeAsync(pincode))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.VerifyStudentByPincode(pincode);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while verifying the pincode.", statusCodeResult.Value);
        }

        #endregion

        #region GetPrintableEnrollmentDetails Tests

        [Fact]
        public async Task GetPrintableEnrollmentDetails_WithValidRegno_ReturnsOkWithDetails()
        {
            // Arrange
            string studentRegno = "REG001";
            var expectedDetails = new PrintableCourseEnrollmentModel { StudentRegno = studentRegno, StudentName = "John Doe" };
            _mockStandaloneService.Setup(s => s.GetPrintableCourseEnrollmentDetailsAsync(studentRegno))
                .ReturnsAsync(expectedDetails);

            // Act
            var result = await _controller.GetPrintableEnrollmentDetails(studentRegno);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var details = Assert.IsType<PrintableCourseEnrollmentModel>(okResult.Value);
            Assert.Equal(expectedDetails, details);
        }

        [Fact]
        public async Task GetPrintableEnrollmentDetails_WhenDetailsNotFound_ReturnsNotFound()
        {
            // Arrange
            string studentRegno = "REG999";
            _mockStandaloneService.Setup(s => s.GetPrintableCourseEnrollmentDetailsAsync(studentRegno))
                .ReturnsAsync((PrintableCourseEnrollmentModel)null);

            // Act
            var result = await _controller.GetPrintableEnrollmentDetails(studentRegno);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Enrollment details not found for the student.", notFoundResult.Value);
        }

        [Fact]
        public async Task GetPrintableEnrollmentDetails_WhenServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            string studentRegno = "REG001";
            _mockStandaloneService.Setup(s => s.GetPrintableCourseEnrollmentDetailsAsync(studentRegno))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.GetPrintableEnrollmentDetails(studentRegno);

            // Assert
            var statusCodeResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusCodeResult.StatusCode);
            Assert.Equal("An error occurred while retrieving enrollment details.", statusCodeResult.Value);
        }

        #endregion
    }
}