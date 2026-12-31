using Uni.Domain.Enums;

namespace Uni.Application.Features.Sections.DTOs;

public sealed record CreateSectionResponseDto(
    Guid SectionId,
    int SectionNum);

public sealed record SectionStudentDto(
    Guid StudentId,
    string StudentName,
    string UserNumber,
    EnrollmentState State,
    decimal? Grade);
