using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Auth.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Entities;
using Uni.Domain.Enums;
using Uni.Domain.Errors;
using Uni.Domain.Services;

namespace Uni.Application.Features.Auth.Commands;

public sealed record RegisterUserCommand(
    [property: Required]
    [property: StringLength(12, MinimumLength = 6, ErrorMessage ="Password must be between 6 and 12 characters.")]
    string Password,
    [property: Required]
    [property: MaxLength(100)]
    string Name,
    UserRole Role,
    Guid DepartmentId
) : IRequest<Result<RegisterUserResponseDto>>;

public sealed class RegisterUserCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<RegisterUserCommand, Result<RegisterUserResponseDto>>
{
    public async Task<Result<RegisterUserResponseDto>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        if (request.Role is not (UserRole.Student or UserRole.Instructor))
            return Result.Failure<RegisterUserResponseDto>(UserErrors.InvalidRegistrationRole);

        var nextSequence = await dbContext.Users
            .CountAsync(u => u.Role == request.Role, cancellationToken) + 1;

        var userNumberResult = UserNumberGenerator.Generate(request.Role, nextSequence);
        if (userNumberResult.IsFailure)
            return Result.Failure<RegisterUserResponseDto>(userNumberResult.Error);

        var departmentExists = await dbContext.Departments
            .AnyAsync(d => d.Id == request.DepartmentId, cancellationToken);

        if (!departmentExists)
            return Result.Failure<RegisterUserResponseDto>(DepartmentErrors.NotFound);

        var userResult = User.Create(
            userNumberResult.Value,
            request.Name,
            request.Role,
            request.DepartmentId,
            request.Password);

        if (userResult.IsFailure)
            return Result.Failure<RegisterUserResponseDto>(userResult.Error);

        var user = userResult.Value;

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(user.ToRegisterResponse());
    }
}