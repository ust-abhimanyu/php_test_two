using ModernApiProjecttwo.Domain.Entities;
using ModernApiProjecttwo.Application.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ModernApiProjecttwo.Application.Models;

namespace ModernApiProjecttwo.Application.Interfaces
{
    public interface IStandaloneService
    {
        Task<bool> ValidateStudentPasswordAsync(string studentRegno, string password);

        Task<bool> UpdateStudentPasswordAsync(string studentRegno, string newPassword);

        Task<bool> IsStudentEnrolledInCourseAsync(int courseId, string studentRegno);

        Task<int> GetCourseEnrollmentCountAsync(int courseId);

        Task<int> GetCourseAvailableSeatsAsync(int courseId);

        Task<IEnumerable<CourseenrollModel>> GetCourseenrollsDetailsFromEnrollHistoryAsync(string studentRegno);

        Task<CourseenrollModel> CreateCourseenrollAsync(CourseEnrollModel model);

        Task<StudentModel?> GetStudentByRegnoAsync(string studentRegno);

        Task<IEnumerable<SessionModel>> GetAllSessionsAsync();

        Task<IEnumerable<DepartmentModel>> GetAllDepartmentsAsync();

        Task<IEnumerable<LevelModel>> GetAllLevelsForEnrollmentAsync();

        Task<IEnumerable<SemesterModel>> GetAllSemestersForEnrollmentAsync();

        Task<IEnumerable<CourseModel>> GetAllCoursesForEnrollmentAsync();

        Task<StudentModel?> AuthenticateStudentAsync(string regno, string password);

        Task<UserlogModel> CreateUserLoginLogAsync(string studentRegno, byte[] userIp, int status);

        Task<bool> UpdateUserlogLogoutAsync(string studentRegno, DateTime logoutDate);

        Task<bool> UpdateStudentProfileAsync(string studentRegno, string studentName, string studentPhoto, decimal cgpa);

        Task<StudentModel?> GetStudentByPincodeAsync(string pincode);

        Task<CourseEnrollmentPrintModel?> GetPrintableCourseEnrollmentDetailsAsync(string studentRegno);
    }
}
