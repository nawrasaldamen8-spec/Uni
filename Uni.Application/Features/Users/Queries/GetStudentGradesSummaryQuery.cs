using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Users.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Enums;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Users.Queries;

public sealed record GetStudentGradesSummaryQuery(Guid StudentId)
    : IRequest<Result<StudentGradesSummaryDto>>;

public sealed class GetStudentGradesSummaryQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetStudentGradesSummaryQuery, Result<StudentGradesSummaryDto>>
{
    public async Task<Result<StudentGradesSummaryDto>> Handle(
        GetStudentGradesSummaryQuery request,
        CancellationToken cancellationToken)
    {
        var studentExists = await dbContext.Users
            .AsNoTracking()
            .AnyAsync(u => u.Id == request.StudentId && u.Role == UserRole.Student, cancellationToken);

        if (!studentExists)
            return Result.Failure<StudentGradesSummaryDto>(UserErrors.NotFound);

        var courses = await (
            from e in dbContext.Enrollments.AsNoTracking()
            join s in dbContext.Sections.AsNoTracking() on e.SectionId equals s.Id
            join c in dbContext.Courses.AsNoTracking() on s.CourseId equals c.Id
            where e.StudentId == request.StudentId
            orderby c.Name
            select new StudentGradeRowDto(
                c.Name,
                e.Grade,
                e.State)
        ).ToListAsync(cancellationToken);

        var graded = courses
            .Where(c => c.State != EnrollmentState.Dropped && c.Grade.HasValue)
            .ToList();

        var gradedCount = graded.Count;
        decimal? average = gradedCount > 0
            ? Math.Round(graded.Average(c => c.Grade!.Value), 2)
            : null;

        return Result.Success(new StudentGradesSummaryDto(courses, gradedCount, average));
    }
}
