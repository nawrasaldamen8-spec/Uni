using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Users.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Enums;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Users.Queries;

public sealed record GetInstructorProfileQuery(Guid InstructorId)
    : IRequest<Result<InstructorProfileDto>>;

public sealed class GetInstructorProfileQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetInstructorProfileQuery, Result<InstructorProfileDto>>
{
    public async Task<Result<InstructorProfileDto>> Handle(
        GetInstructorProfileQuery request,
        CancellationToken cancellationToken)
    {
        var profile = await (
            from u in dbContext.Users.AsNoTracking()
            join d in dbContext.Departments.AsNoTracking() on u.DepartmentId equals d.Id
            where u.Id == request.InstructorId && u.Role == UserRole.Instructor
            select new UserProfileHeaderDto(
                u.Id,
                u.UserNumber,
                u.Name,
                u.Role,
                d.Name)
        ).FirstOrDefaultAsync(cancellationToken);

        if (profile is null)
            return Result.Failure<InstructorProfileDto>(UserErrors.NotFound);

        var sections = await (
            from s in dbContext.Sections.AsNoTracking()
            join c in dbContext.Courses.AsNoTracking() on s.CourseId equals c.Id
            where s.InstructorId == request.InstructorId
            orderby c.Name, s.SectionNum
            select new InstructorSectionRowDto(
                s.Id,
                c.Name,
                s.SectionNum,
                s.Days,
                s.StartTime,
                s.EndTime,
                dbContext.Enrollments.Count(e =>
                    e.SectionId == s.Id && e.State == EnrollmentState.Enrolled),
                s.Capacity)
        ).ToListAsync(cancellationToken);

        return Result.Success(new InstructorProfileDto(profile, sections));
    }
}
