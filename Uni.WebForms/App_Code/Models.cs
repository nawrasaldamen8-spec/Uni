using System;
using System.Collections.Generic;

namespace Uni.WebForms
{
    public enum UserRole { Admin = 0, Student = 1, Instructor = 2 }
    public enum SectionDays { SunMon = 0, TueWed = 1 }
    public enum EnrollmentState { Enrolled = 0, Completed = 1, Dropped = 2 }

    public class ApiResult<T>
    {
        public bool Success { get; set; }
        public T Data { get; set; }
        public string Error { get; set; }
    }

    public class AuthUser
    {
        public Guid UserId { get; set; }
        public string UserNumber { get; set; }
        public string Name { get; set; }
        public string Role { get; set; }
    }

    public class LoginResponseDto
    {
        public Guid UserId { get; set; }
        public string UserNumber { get; set; }
        public string Name { get; set; }
        public int Role { get; set; }
    }

    public class RegisterUserResponseDto
    {
        public Guid UserId { get; set; }
        public string UserNumber { get; set; }
    }

    public class DepartmentDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

    public class UserProfileHeaderDto
    {
        public Guid Id { get; set; }
        public string UserNumber { get; set; }
        public string Name { get; set; }
        public int Role { get; set; }
        public string DepartmentName { get; set; }
    }

    public class UserListItemDto
    {
        public Guid Id { get; set; }
        public string UserNumber { get; set; }
        public string Name { get; set; }
        public int Role { get; set; }
        public string DepartmentName { get; set; }
    }

    public class InstructorLookupDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }

    public class StudentEnrollmentRowDto
    {
        public Guid SectionId { get; set; }
        public string CourseName { get; set; }
        public int SectionNum { get; set; }
        public int Days { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string InstructorName { get; set; }
        public int State { get; set; }
        public decimal? Grade { get; set; }
    }

    public class StudentProfileDto
    {
        public UserProfileHeaderDto Profile { get; set; }
        public List<StudentEnrollmentRowDto> Enrollments { get; set; }
    }

    public class StudentGradeRowDto
    {
        public string CourseName { get; set; }
        public decimal? Grade { get; set; }
        public int State { get; set; }
    }

    public class StudentGradesSummaryDto
    {
        public List<StudentGradeRowDto> Courses { get; set; }
        public int GradedCount { get; set; }
        public decimal? Average { get; set; }
    }

    [Serializable]
    public class CalcTempCourse
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal Grade { get; set; }
    }

    public class ScheduleItemDto
    {
        public Guid SectionId { get; set; }
        public string CourseName { get; set; }
        public int SectionNum { get; set; }
        public int Days { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string InstructorName { get; set; }
    }

    public class InstructorSectionRowDto
    {
        public Guid SectionId { get; set; }
        public string CourseName { get; set; }
        public int SectionNum { get; set; }
        public int Days { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int EnrolledCount { get; set; }
        public int Capacity { get; set; }
    }

    public class InstructorProfileDto
    {
        public UserProfileHeaderDto Profile { get; set; }
        public List<InstructorSectionRowDto> Sections { get; set; }
    }

    public class SectionStudentDto
    {
        public Guid StudentId { get; set; }
        public string StudentName { get; set; }
        public string UserNumber { get; set; }
        public int State { get; set; }
        public decimal? Grade { get; set; }
    }

    public class SectionItemDto
    {
        public Guid SectionId { get; set; }
        public int SectionNum { get; set; }
        public int Days { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string InstructorName { get; set; }
        public int EnrolledCount { get; set; }
        public int Capacity { get; set; }
    }

    public class CourseWithSectionsDto
    {
        public Guid CourseId { get; set; }
        public string CourseName { get; set; }
        public Guid DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public List<SectionItemDto> Sections { get; set; }
    }

    public static class UiFormat
    {
        public static string RoleName(int role)
        {
            switch (role)
            {
                case 0: return "Admin";
                case 1: return "Student";
                case 2: return "Instructor";
                default: return "User";
            }
        }

        public static string DaysName(int days) => days == 1 ? "TueWed" : "SunMon";

        public static string StateName(int state)
        {
            switch (state)
            {
                case 1: return "Completed";
                case 2: return "Dropped";
                default: return "Enrolled";
            }
        }

        public static string TimeShort(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return value.Length >= 5 ? value.Substring(0, 5) : value;
        }

        public static string ToApiTime(string value) =>
            !string.IsNullOrEmpty(value) && value.Length == 5 ? value + ":00" : value;

        public static string BadgeClass(string value)
        {
            switch (value)
            {
                case "Admin":
                case "Temp": return "badge-primary";
                case "Enrolled":
                case "Student":
                case "SunMon":
                case "Expected": return "badge-tint";
                case "Completed": return "badge-success";
                case "Dropped": return "badge-danger";
                case "Instructor": return "badge-info";
                case "TueWed":
                case "Planned": return "badge-accent";
                case "Excluded": return "badge-muted";
                default: return "badge-soft";
            }
        }
    }
}
