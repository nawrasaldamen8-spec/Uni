using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Users.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Enums;

namespace Uni.Application.Features.Users.Queries;

public sealed record GetInstructorsLookupQuery(Guid? DepartmentId = null)
    : IRequest<Result<List<InstructorLookupDto>>>;

public sealed class GetInstructorsLookupQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetInstructorsLookupQuery, Result<List<InstructorLookupDto>>>
{
    public async Task<Result<List<InstructorLookupDto>>> Handle(
        GetInstructorsLookupQuery request,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Users
            .AsNoTracking()
            .Where(u => u.Role == UserRole.Instructor);

        if (request.DepartmentId.HasValue)
            query = query.Where(u => u.DepartmentId == request.DepartmentId.Value);

        var instructors = await query
            .OrderBy(u => u.Name)
            .Select(u => new InstructorLookupDto(u.Id, u.Name))
            .ToListAsync(cancellationToken);

        return Result.Success(instructors);
    }
}
