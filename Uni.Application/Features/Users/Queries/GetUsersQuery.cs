using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Users.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Enums;

namespace Uni.Application.Features.Users.Queries;

public sealed record GetUsersQuery(
    Guid? DepartmentId = null,
    [property: EnumDataType(typeof(UserRole))]
    UserRole? Role = null,
    [property: MaxLength(100)]
    string? Search = null
) : IRequest<Result<List<UserListItemDto>>>;

public sealed class GetUsersQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetUsersQuery, Result<List<UserListItemDto>>>
{
    public async Task<Result<List<UserListItemDto>>> Handle(
        GetUsersQuery request,
        CancellationToken cancellationToken)
    {
        var query = dbContext.Users.AsNoTracking();

        if (request.DepartmentId.HasValue)
            query = query.Where(u => u.DepartmentId == request.DepartmentId.Value);

        if (request.Role.HasValue)
            query = query.Where(u => u.Role == request.Role.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim().ToLower();
            query = query.Where(u =>
                u.Name.ToLower().Contains(term) ||
                u.UserNumber.ToLower().Contains(term));
        }

        var users = await (
            from u in query
            join d in dbContext.Departments.AsNoTracking() on u.DepartmentId equals d.Id
            orderby u.Name
            select new UserListItemDto(
                u.Id,
                u.UserNumber,
                u.Name,
                u.Role,
                d.Name)
        ).ToListAsync(cancellationToken);

        return Result.Success(users);
    }
}
