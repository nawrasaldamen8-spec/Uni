using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Users.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Enums;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Users.Queries;

public sealed record GetAdminProfileQuery(Guid AdminId) : IRequest<Result<UserProfileHeaderDto>>;

public sealed class GetAdminProfileQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetAdminProfileQuery, Result<UserProfileHeaderDto>>
{
    public async Task<Result<UserProfileHeaderDto>> Handle(
        GetAdminProfileQuery request,
        CancellationToken cancellationToken)
    {
        var profile = await (
            from u in dbContext.Users.AsNoTracking()
            join d in dbContext.Departments.AsNoTracking() on u.DepartmentId equals d.Id
            where u.Id == request.AdminId && u.Role == UserRole.Admin
            select new UserProfileHeaderDto(
                u.Id,
                u.UserNumber,
                u.Name,
                u.Role,
                d.Name)
        ).FirstOrDefaultAsync(cancellationToken);

        if (profile is null)
            return Result.Failure<UserProfileHeaderDto>(UserErrors.NotFound);

        return Result.Success(profile);
    }
}
