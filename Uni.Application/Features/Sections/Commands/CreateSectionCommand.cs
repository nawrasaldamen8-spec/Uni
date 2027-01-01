using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Sections.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Entities;
using Uni.Domain.Enums;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Sections.Commands;

public sealed record CreateSectionCommand(
    [property: Required]
    TimeOnly StartTime,
    [property: Required]
    TimeOnly EndTime,
    [property: Required]
    SectionDays Days,
    [property: Required]
    Guid CourseId,
    [property: Required]
    Guid InstructorId
) : IRequest<Result<CreateSectionResponseDto>>;

public sealed class CreateSectionCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<CreateSectionCommand, Result<CreateSectionResponseDto>>
{
    public async Task<Result<CreateSectionResponseDto>> Handle(
        CreateSectionCommand request,
        CancellationToken cancellationToken)
    {
        var previewResult = Section.Create(
            1,
            request.StartTime,
            request.EndTime,
            request.Days,
            request.CourseId,
            request.InstructorId);

        if (previewResult.IsFailure)
            return Result.Failure<CreateSectionResponseDto>(previewResult.Error);

        var courseExists = await dbContext.Courses
            .AnyAsync(c => c.Id == request.CourseId, cancellationToken);

        if (!courseExists)
            return Result.Failure<CreateSectionResponseDto>(CourseErrors.NotFound);

        var instructor = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.InstructorId, cancellationToken);

        if (instructor is null)
            return Result.Failure<CreateSectionResponseDto>(SectionErrors.InstructorNotFound);

        if (instructor.Role != UserRole.Instructor)
            return Result.Failure<CreateSectionResponseDto>(SectionErrors.UserNotInstructor);

        var instructorSections = await dbContext.Sections
            .AsNoTracking()
            .Where(s => s.InstructorId == request.InstructorId)
            .ToListAsync(cancellationToken);

        if (instructorSections.Any(previewResult.Value.HasTimeConflictWith))
            return Result.Failure<CreateSectionResponseDto>(SectionErrors.TimeConflict);

        var maxSectionNum = await dbContext.Sections
            .Where(s => s.CourseId == request.CourseId)
            .MaxAsync(s => (int?)s.SectionNum, cancellationToken);

        var nextSectionNum = (maxSectionNum ?? 0) + 1;

        var sectionResult = Section.Create(
            nextSectionNum,
            request.StartTime,
            request.EndTime,
            request.Days,
            request.CourseId,
            request.InstructorId);

        if (sectionResult.IsFailure)
            return Result.Failure<CreateSectionResponseDto>(sectionResult.Error);

        var section = sectionResult.Value;

        dbContext.Sections.Add(section);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(section.ToCreateResponse());
    }
}
