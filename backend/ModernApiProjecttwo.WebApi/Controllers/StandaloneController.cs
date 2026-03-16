using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ModernApiProjecttwo.Application.Models;
using ModernApiProjecttwo.Application.Interfaces;
using ModernApiProjecttwo.Application.Models;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace ModernApiProjecttwo.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StandaloneController : ControllerBase
    {
        private readonly IStandaloneService _standaloneService;
        private readonly ILogger<StandaloneController> _logger;

        public StandaloneController(IStandaloneService standaloneService, ILogger<StandaloneController> logger)
        {
            _standaloneService = standaloneService;
            _logger = logger;
        }

        /// <summary>
        /// Validates student password (from change-password.php - GetStudentsFromChangePassword1)
        /// </summary>
        [HttpPost("validate-password")]
        public async Task<IActionResult> ValidateStudentPassword([FromBody] StudentModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.StudentRegno) || string.IsNullOrWhiteSpace(model.Password))
                {
                    return BadRequest("Student registration number and password are required.");
                }

                var isValid = await _standaloneService.ValidateStudentPasswordAsync(model.StudentRegno, model.Password);
                
                if (isValid)
                {
                    return Ok(new { valid = true, message = "Password is valid." });
                }
                
                return Ok(new { valid = false, message = "Invalid password." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating student password for {StudentRegno}", model.StudentRegno);
                return StatusCode(500, "An error occurred while validating the password.");
            }
        }

        /// <summary>
        /// Updates student password (from change-password.php - UpdateStudentsFromChangePassword2)
        /// </summary>
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangeStudentPassword([FromBody] StudentModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.StudentRegno) || string.IsNullOrWhiteSpace(model.Password))
                {
                    return BadRequest("Student registration number and new password are required.");
                }

                var result = await _standaloneService.UpdateStudentPasswordAsync(model.StudentRegno, model.Password);
                
                if (result)
                {
                    return Ok(new { success = true, message = "Password updated successfully." });
                }
                
                return NotFound("Student not found or password update failed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password for student {StudentRegno}", model.StudentRegno);
                return StatusCode(500, "An error occurred while changing the password.");
            }
        }

        /// <summary>
        /// Checks if student is already enrolled in a course (from check_availability.php - GetCourseenrollsFromCheckAvailability1)
        /// </summary>
        [HttpGet("check-enrollment/{courseId}/{studentRegno}")]
        public async Task<IActionResult> CheckStudentEnrollment(int courseId, string studentRegno)
        {
            try
            {
                var isEnrolled = await _standaloneService.IsStudentEnrolledInCourseAsync(courseId, studentRegno);
                
                return Ok(new { enrolled = isEnrolled });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking enrollment for student {StudentRegno} in course {CourseId}", studentRegno, courseId);
                return StatusCode(500, "An error occurred while checking enrollment status.");
            }
        }

        /// <summary>
        /// Gets enrollment count for a course (from check_availability.php - GetCourseenrollsFromCheckAvailability2)
        /// </summary>
        [HttpGet("course-enrollment-count/{courseId}")]
        public async Task<IActionResult> GetCourseEnrollmentCount(int courseId)
        {
            try
            {
                var count = await _standaloneService.GetCourseEnrollmentCountAsync(courseId);
                
                return Ok(new { courseId = courseId, enrollmentCount = count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting enrollment count for course {CourseId}", courseId);
                return StatusCode(500, "An error occurred while retrieving enrollment count.");
            }
        }

        /// <summary>
        /// Gets available seats for a course (from check_availability.php - GetCourseFromCheckAvailability3)
        /// </summary>
        [HttpGet("course-available-seats/{courseId}")]
        public async Task<IActionResult> GetCourseAvailableSeats(int courseId)
        {
            try
            {
                var availableSeats = await _standaloneService.GetCourseAvailableSeatsAsync(courseId);
                
                return Ok(new { courseId = courseId, availableSeats = availableSeats });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available seats for course {CourseId}", courseId);
                return StatusCode(500, "An error occurred while retrieving available seats.");
            }
        }

        /// <summary>
        /// Gets enrollment history for a student (from enroll-history.php - GetCourseenrollsDetailsFromEnrollHistory1)
        /// </summary>
        [HttpGet("enroll-history/{studentRegno}")]
        public async Task<IActionResult> GetEnrollmentHistory(string studentRegno)
        {
            try
            {
                var enrollments = await _standaloneService.GetCourseenrollsDetailsFromEnrollHistoryAsync(studentRegno);
                
                return Ok(enrollments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting enrollment history for student {StudentRegno}", studentRegno);
                return StatusCode(500, "An error occurred while retrieving enrollment history.");
            }
        }

        /// <summary>
        /// Creates a new course enrollment (from enroll.php - CreateCourseenrollsFromEnroll1)
        /// </summary>
        [HttpPost("enroll")]
        public async Task<IActionResult> CreateCourseEnrollment([FromBody] CourseEnrollModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.StudentRegno))
                {
                    return BadRequest("Student registration number is required.");
                }

                var enrollment = await _standaloneService.CreateCourseenrollAsync(model);
                
                if (enrollment != null)
                {
                    return Ok(new { success = true, message = "Course enrollment created successfully.", enrollment = enrollment });
                }
                
                return BadRequest("Failed to create course enrollment.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating course enrollment for student {StudentRegno}", model.StudentRegno);
                return StatusCode(500, "An error occurred while creating the enrollment.");
            }
        }

        /// <summary>
        /// Gets student by registration number (from enroll.php - GetStudentsFromEnroll2)
        /// </summary>
        [HttpGet("student/{studentRegno}")]
        public async Task<IActionResult> GetStudentByRegno(string studentRegno)
        {
            try
            {
                var student = await _standaloneService.GetStudentByRegnoAsync(studentRegno);
                
                if (student != null)
                {
                    return Ok(student);
                }
                
                return NotFound("Student not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting student {StudentRegno}", studentRegno);
                return StatusCode(500, "An error occurred while retrieving student information.");
            }
        }

        /// <summary>
        /// Gets all sessions (from enroll.php - GetAllSessionFromEnroll3)
        /// </summary>
        [HttpGet("sessions")]
        public async Task<IActionResult> GetAllSessions()
        {
            try
            {
                var sessions = await _standaloneService.GetAllSessionsAsync();
                
                return Ok(sessions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all sessions");
                return StatusCode(500, "An error occurred while retrieving sessions.");
            }
        }

        /// <summary>
        /// Gets all departments (from enroll.php - GetAllDepartmentFromEnroll4)
        /// </summary>
        [HttpGet("departments")]
        public async Task<IActionResult> GetAllDepartments()
        {
            try
            {
                var departments = await _standaloneService.GetAllDepartmentsAsync();
                
                return Ok(departments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all departments");
                return StatusCode(500, "An error occurred while retrieving departments.");
            }
        }

        /// <summary>
        /// Gets all levels (from enroll.php - GetAllLevelFromEnroll5)
        /// </summary>
        [HttpGet("levels")]
        public async Task<IActionResult> GetAllLevels()
        {
            try
            {
                var levels = await _standaloneService.GetAllLevelsForEnrollmentAsync();
                
                return Ok(levels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all levels");
                return StatusCode(500, "An error occurred while retrieving levels.");
            }
        }

        /// <summary>
        /// Gets all semesters (from enroll.php - GetAllSemesterFromEnroll6)
        /// </summary>
        [HttpGet("semesters")]
        public async Task<IActionResult> GetAllSemesters()
        {
            try
            {
                var semesters = await _standaloneService.GetAllSemestersForEnrollmentAsync();
                
                return Ok(semesters);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all semesters");
                return StatusCode(500, "An error occurred while retrieving semesters.");
            }
        }

        /// <summary>
        /// Gets all courses (from enroll.php - GetAllCourseFromEnroll7)
        /// </summary>
        [HttpGet("courses")]
        public async Task<IActionResult> GetAllCourses()
        {
            try
            {
                var courses = await _standaloneService.GetAllCoursesForEnrollmentAsync();
                
                return Ok(courses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all courses");
                return StatusCode(500, "An error occurred while retrieving courses.");
            }
        }

        /// <summary>
        /// Authenticates a student (from index.php - GetStudentsFromIndex1)
        /// </summary>
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginStudent([FromBody] StudentModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.StudentRegno) || string.IsNullOrWhiteSpace(model.Password))
                {
                    return BadRequest("Registration number and password are required.");
                }

                var student = await _standaloneService.AuthenticateStudentAsync(model.StudentRegno, model.Password);
                
                if (student != null)
                {
                    return Ok(new { success = true, message = "Login successful.", student = student });
                }
                
                return Unauthorized("Invalid registration number or password.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during student login for {StudentRegno}", model.StudentRegno);
                return StatusCode(500, "An error occurred during login.");
            }
        }

        /// <summary>
        /// Creates a user login log entry (from index.php - CreateUserlogFromIndex2)
        /// </summary>
        [HttpPost("login-log")]
        public async Task<IActionResult> CreateLoginLog([FromBody] UserlogModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.StudentRegno))
                {
                    return BadRequest("Student registration number is required.");
                }

                var userIp = model.Userip ?? new byte[0];
                var status = model.Status ?? 1;

                var logEntry = await _standaloneService.CreateUserLoginLogAsync(model.StudentRegno, userIp, status);
                
                if (logEntry != null)
                {
                    return Ok(new { success = true, message = "Login log created successfully.", log = logEntry });
                }
                
                return BadRequest("Failed to create login log.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating login log for student {StudentRegno}", model.StudentRegno);
                return StatusCode(500, "An error occurred while creating the login log.");
            }
        }

        /// <summary>
        /// Updates user logout timestamp (from logout.php - UpdateUserlogFromLogout1)
        /// </summary>
        [HttpPut("logout")]
        public async Task<IActionResult> LogoutStudent([FromBody] UserlogModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.StudentRegno))
                {
                    return BadRequest("Student registration number is required.");
                }

                var logoutDate = DateTime.UtcNow;
                var result = await _standaloneService.UpdateUserlogLogoutAsync(model.StudentRegno, logoutDate);
                
                if (result)
                {
                    return Ok(new { success = true, message = "Logout recorded successfully." });
                }
                
                return NotFound("Student log entry not found or logout update failed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recording logout for student {StudentRegno}", model.StudentRegno);
                return StatusCode(500, "An error occurred while recording logout.");
            }
        }

        /// <summary>
        /// Updates student profile (from my-profile.php - UpdateStudentsFromMyProfile1)
        /// </summary>
        [HttpPut("my-profile")]
        public async Task<IActionResult> UpdateStudentProfile([FromBody] StudentModel model)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(model.StudentRegno))
                {
                    return BadRequest("Student registration number is required.");
                }

                var result = await _standaloneService.UpdateStudentProfileAsync(
                    model.StudentRegno,
                    model.StudentName ?? string.Empty,
                    model.StudentPhoto ?? string.Empty,
                    model.Cgpa ?? 0.0m
                );
                
                if (result)
                {
                    return Ok(new { success = true, message = "Profile updated successfully." });
                }
                
                return NotFound("Student not found or profile update failed.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for student {StudentRegno}", model.StudentRegno);
                return StatusCode(500, "An error occurred while updating the profile.");
            }
        }

        /// <summary>
        /// Gets student profile (from my-profile.php - GetStudentsFromMyProfile2)
        /// </summary>
        [HttpGet("my-profile/{studentRegno}")]
        public async Task<IActionResult> GetStudentProfile(string studentRegno)
        {
            try
            {
                var student = await _standaloneService.GetStudentByRegnoAsync(studentRegno);
                
                if (student != null)
                {
                    return Ok(student);
                }
                
                return NotFound("Student not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting profile for student {StudentRegno}", studentRegno);
                return StatusCode(500, "An error occurred while retrieving the profile.");
            }
        }

        /// <summary>
        /// Verifies student by pincode (from pincode-verification.php - GetStudentsFromPincodeVerification1)
        /// </summary>
        [HttpGet("verify-pincode/{pincode}")]
        public async Task<IActionResult> VerifyStudentByPincode(string pincode)
        {
            try
            {
                var student = await _standaloneService.GetStudentByPincodeAsync(pincode);
                
                if (student != null)
                {
                    return Ok(new { verified = true, student = student });
                }
                
                return NotFound("Invalid pincode or student not found.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying pincode {Pincode}", pincode);
                return StatusCode(500, "An error occurred while verifying the pincode.");
            }
        }

        /// <summary>
        /// Gets printable course enrollment details (from print.php - GetPrintableCourseenrollsDetailsFromPrint1)
        /// </summary>
        [HttpGet("print-enrollment/{studentRegno}")]
        public async Task<IActionResult> GetPrintableEnrollmentDetails(string studentRegno)
        {
            try
            {
                var enrollmentDetails = await _standaloneService.GetPrintableCourseEnrollmentDetailsAsync(studentRegno);
                
                if (enrollmentDetails != null)
                {
                    return Ok(enrollmentDetails);
                }
                
                return NotFound("Enrollment details not found for the student.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting printable enrollment details for student {StudentRegno}", studentRegno);
                return StatusCode(500, "An error occurred while retrieving enrollment details.");
            }
        }
    }
}
