using Uni.Domain.Enums;

namespace Uni.Application.Features.Users.DTOs;

public sealed record UserProfileHeaderDto(
    Guid Id,
    string UserNumber,
    string Name,
    UserRole Role,
    string DepartmentName);

public sealed record InstructorLookupDto(
    Guid Id,
    string Name);

public sealed record UserListItemDto(
    Guid Id,
    string UserNumber,
    string Name,
    UserRole Role,
    string DepartmentName);

public sealed record StudentProfileDto(
    UserProfileHeaderDto Profile,
    List<StudentEnrollmentRowDto> Enrollments);

public sealed record StudentEnrollmentRowDto(
    Guid SectionId,
    string CourseName,
    int SectionNum,
    SectionDays Days,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string InstructorName,
    EnrollmentState State,
    decimal? Grade);

public sealed record StudentGradesSummaryDto(
    List<StudentGradeRowDto> Courses,
    int GradedCount,
    decimal? Average);

public sealed record StudentGradeRowDto(
    string CourseName,
    decimal? Grade,
    EnrollmentState State);

public sealed record ScheduleItemDto(
    Guid SectionId,
    string CourseName,
    int SectionNum,
    SectionDays Days,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string InstructorName);

public sealed record InstructorProfileDto(
    UserProfileHeaderDto Profile,
    List<InstructorSectionRowDto> Sections);

public sealed record InstructorSectionRowDto(
    Guid SectionId,
    string CourseName,
    int SectionNum,
    SectionDays Days,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int EnrolledCount,
    int Capacity);
