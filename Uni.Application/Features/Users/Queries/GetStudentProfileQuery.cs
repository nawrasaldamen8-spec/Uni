using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Users.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Enums;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Users.Queries;

public sealed record GetStudentProfileQuery(Guid StudentId) : IRequest<Result<StudentProfileDto>>;

public sealed class GetStudentProfileQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetStudentProfileQuery, Result<StudentProfileDto>>
{
    public async Task<Result<StudentProfileDto>> Handle(
        GetStudentProfileQuery request,
        CancellationToken cancellationToken)
    {
        var profile = await (
            from u in dbContext.Users.AsNoTracking()
            join d in dbContext.Departments.AsNoTracking() on u.DepartmentId equals d.Id
            where u.Id == request.StudentId && u.Role == UserRole.Student
            select new UserProfileHeaderDto(
                u.Id,
                u.UserNumber,
                u.Name,
                u.Role,
                d.Name)
        ).FirstOrDefaultAsync(cancellationToken);

        if (profile is null)
            return Result.Failure<StudentProfileDto>(UserErrors.NotFound);

        var enrollments = await (
            from e in dbContext.Enrollments.AsNoTracking()
            join s in dbContext.Sections.AsNoTracking() on e.SectionId equals s.Id
            join c in dbContext.Courses.AsNoTracking() on s.CourseId equals c.Id
            join i in dbContext.Users.AsNoTracking() on s.InstructorId equals i.Id
            where e.StudentId == request.StudentId
            orderby c.Name, s.SectionNum
            select new StudentEnrollmentRowDto(
                s.Id,
                c.Name,
                s.SectionNum,
                s.Days,
                s.StartTime,
                s.EndTime,
                i.Name,
                e.State,
                e.Grade)
        ).ToListAsync(cancellationToken);

        return Result.Success(new StudentProfileDto(profile, enrollments));
    }
}
