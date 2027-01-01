using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Departments.DTOs;
using Uni.Domain.Common;

namespace Uni.Application.Features.Departments.Queries;

public sealed record GetDepartmentsQuery : IRequest<Result<List<DepartmentDto>>>;

public sealed class GetDepartmentsQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetDepartmentsQuery, Result<List<DepartmentDto>>>
{
    public async Task<Result<List<DepartmentDto>>> Handle(
        GetDepartmentsQuery request,
        CancellationToken cancellationToken)
    {
        var departments = await dbContext.Departments
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .Select(d => new DepartmentDto(d.Id, d.Name))
            .ToListAsync(cancellationToken);

        return Result.Success(departments);
    }
}
