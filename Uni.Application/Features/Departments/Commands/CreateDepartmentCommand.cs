using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Departments.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Entities;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Departments.Commands;

public sealed record CreateDepartmentCommand(
    [property: Required]
    [property: MaxLength(100)]
    string Name
) : IRequest<Result<DepartmentDto>>;

public sealed class CreateDepartmentCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<CreateDepartmentCommand, Result<DepartmentDto>>
{
    public async Task<Result<DepartmentDto>> Handle(
        CreateDepartmentCommand request,
        CancellationToken cancellationToken)
    {
        var normalizedName = request.Name.Trim().ToLower();

        var departmentExists = await dbContext.Departments
            .AnyAsync(d => d.Name.ToLower() == normalizedName, cancellationToken);

        if (departmentExists)
            return Result.Failure<DepartmentDto>(DepartmentErrors.DuplicateName);

        var departmentResult = Department.Create(request.Name);
        if (departmentResult.IsFailure)
            return Result.Failure<DepartmentDto>(departmentResult.Error);

        var department = departmentResult.Value;

        dbContext.Departments.Add(department);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(department.ToDto());
    }
}
