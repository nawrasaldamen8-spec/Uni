using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Courses.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Entities;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Courses.Commands;

public sealed record CreateCourseCommand(
    [property: Required]
    [property: MaxLength(150)]
    string Name,

    [property: Required]
    Guid DepartmentId
) : IRequest<Result<CourseDto>>;

public sealed class CreateCourseCommandHandler
(IApplicationDbContext dbContext)
 : IRequestHandler<CreateCourseCommand, Result<CourseDto>>
{
    public async Task<Result<CourseDto>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
    {
        var courseResult = Course.Create(request.Name, request.DepartmentId);

        if (courseResult.IsFailure)
            return Result.Failure<CourseDto>(courseResult.Error);

        var course = courseResult.Value;

        var departmentExists =
            await dbContext.Departments
            .AnyAsync(d => d.Id == course.DepartmentId,
            cancellationToken);

        if (!departmentExists)
            return Result.Failure<CourseDto>(DepartmentErrors.NotFound);

        var normalizedName = course.Name.ToLower();

        var courseExists =
            await dbContext.Courses
            .AnyAsync(c => c.Name.ToLower() == normalizedName,
            cancellationToken);

        if (courseExists)
            return Result.Failure<CourseDto>(CourseErrors.DuplicateName);

        dbContext.Courses.Add(course);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(
            new CourseDto(
                course.Id,
                course.Name,
                course.DepartmentId));
    }
}
