using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Courses.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Enums;

namespace Uni.Application.Features.Courses.Queries;

public sealed record GetCoursesWithSectionsQuery(
    string? Search = null,
    Guid? DepartmentId = null
) : IRequest<Result<List<CourseWithSectionsDto>>>;

public sealed class GetCoursesWithSectionsQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetCoursesWithSectionsQuery, Result<List<CourseWithSectionsDto>>>
{
    public async Task<Result<List<CourseWithSectionsDto>>> Handle(
        GetCoursesWithSectionsQuery request,
        CancellationToken cancellationToken)
    {
        var coursesQuery =
            from c in dbContext.Courses.AsNoTracking()
            join d in dbContext.Departments.AsNoTracking() on c.DepartmentId equals d.Id
            select new
            {
                c.Id,
                c.Name,
                c.DepartmentId,
                DepartmentName = d.Name
            };

        if (request.DepartmentId.HasValue)
            coursesQuery = coursesQuery.Where(c => c.DepartmentId == request.DepartmentId.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLower();
            coursesQuery = coursesQuery.Where(c => c.Name.ToLower().Contains(term));
        }

        var courses = await coursesQuery
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

        if (courses.Count == 0)
            return Result.Success<List<CourseWithSectionsDto>>([]);

        var courseIds = courses.Select(c => c.Id).ToList();

        var sections = await (
            from s in dbContext.Sections.AsNoTracking()
            join u in dbContext.Users.AsNoTracking() on s.InstructorId equals u.Id
            where courseIds.Contains(s.CourseId)
            orderby s.SectionNum
            select new
            {
                s.CourseId,
                Item = new SectionItemDto(
                    s.Id,
                    s.SectionNum,
                    s.Days,
                    s.StartTime,
                    s.EndTime,
                    u.Name,
                    dbContext.Enrollments.Count(e =>
                        e.SectionId == s.Id && e.State == EnrollmentState.Enrolled),
                    s.Capacity)
            }
        ).ToListAsync(cancellationToken);

        var sectionsByCourse = sections.ToLookup(s => s.CourseId, s => s.Item);

        var result = courses
            .Select(c => new CourseWithSectionsDto(
                c.Id,
                c.Name,
                c.DepartmentId,
                c.DepartmentName,
                sectionsByCourse[c.Id].ToList()))
            .ToList();

        return Result.Success(result);
    }
}
