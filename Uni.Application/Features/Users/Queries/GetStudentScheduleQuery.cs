using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Users.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Enums;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Users.Queries;

public sealed record GetStudentScheduleQuery(Guid StudentId)
    : IRequest<Result<List<ScheduleItemDto>>>;

public sealed class GetStudentScheduleQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetStudentScheduleQuery, Result<List<ScheduleItemDto>>>
{
    public async Task<Result<List<ScheduleItemDto>>> Handle(
        GetStudentScheduleQuery request,
        CancellationToken cancellationToken)
    {
        var studentExists = await dbContext.Users
            .AsNoTracking()
            .AnyAsync(u => u.Id == request.StudentId && u.Role == UserRole.Student, cancellationToken);

        if (!studentExists)
            return Result.Failure<List<ScheduleItemDto>>(UserErrors.NotFound);

        var schedule = await (
            from e in dbContext.Enrollments.AsNoTracking()
            join s in dbContext.Sections.AsNoTracking() on e.SectionId equals s.Id
            join c in dbContext.Courses.AsNoTracking() on s.CourseId equals c.Id
            join i in dbContext.Users.AsNoTracking() on s.InstructorId equals i.Id
            where e.StudentId == request.StudentId && e.State == EnrollmentState.Enrolled
            orderby s.Days, s.StartTime
            select new ScheduleItemDto(
                s.Id,
                c.Name,
                s.SectionNum,
                s.Days,
                s.StartTime,
                s.EndTime,
                i.Name)
        ).ToListAsync(cancellationToken);

        return Result.Success(schedule);
    }
}
