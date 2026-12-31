using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Application.Features.Auth.DTOs;
using Uni.Domain.Common;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Auth.Commands;

public sealed record LoginCommand(
    [property: Required]
    string UserNumber,
    [property: Required]
    [property: StringLength(12, MinimumLength = 6, ErrorMessage ="Password must be between 6 and 12 characters.")]
    string Password
) : IRequest<Result<LoginResponseDto>>;

public sealed class LoginCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<LoginCommand, Result<LoginResponseDto>>
{
    public async Task<Result<LoginResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserNumber.Trim() == request.UserNumber.Trim() && u.Password == request.Password,
            cancellationToken);

        if (user is null)
            return Result.Failure<LoginResponseDto>(UserErrors.InvalidCredentials);

        return Result.Success(user.ToLoginResponse());
    }
}