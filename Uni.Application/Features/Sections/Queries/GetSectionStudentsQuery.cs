using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Sections.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Sections.Queries;

public sealed record GetSectionStudentsQuery(
    Guid SectionId,
    Guid InstructorId
) : IRequest<Result<List<SectionStudentDto>>>;

public sealed class GetSectionStudentsQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetSectionStudentsQuery, Result<List<SectionStudentDto>>>
{
    public async Task<Result<List<SectionStudentDto>>> Handle(
        GetSectionStudentsQuery request,
        CancellationToken cancellationToken)
    {
        var sectionExists = await dbContext.Sections
            .AsNoTracking()
            .AnyAsync(
                s => s.Id == request.SectionId && s.InstructorId == request.InstructorId,
                cancellationToken);

        if (!sectionExists)
            return Result.Failure<List<SectionStudentDto>>(SectionErrors.NotFound);

        var students = await (
            from e in dbContext.Enrollments.AsNoTracking()
            join u in dbContext.Users.AsNoTracking() on e.StudentId equals u.Id
            where e.SectionId == request.SectionId
            orderby u.Name
            select new SectionStudentDto(
                u.Id,
                u.Name,
                u.UserNumber,
                e.State,
                e.Grade)
        ).ToListAsync(cancellationToken);

        return Result.Success(students);
    }
}
