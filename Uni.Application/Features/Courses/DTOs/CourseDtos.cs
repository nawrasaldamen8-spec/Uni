using Uni.Domain.Enums;

namespace Uni.Application.Features.Courses.DTOs;

public sealed record CourseDto(Guid Id, string Name, Guid DepartmentId);

public sealed record CourseWithSectionsDto(
    Guid CourseId,
    string CourseName,
    Guid DepartmentId,
    string DepartmentName,
    List<SectionItemDto> Sections);

public sealed record SectionItemDto(
    Guid SectionId,
    int SectionNum,
    SectionDays Days,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string InstructorName,
    int EnrolledCount,
    int Capacity);
