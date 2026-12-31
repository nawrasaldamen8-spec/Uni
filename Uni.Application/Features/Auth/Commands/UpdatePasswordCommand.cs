using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Domain.Common;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Auth.Commands;

public sealed record UpdatePasswordCommand(
    Guid UserId,
    [property: Required]
    [property: StringLength(12, MinimumLength = 6, ErrorMessage ="Password must be between 6 and 12 characters.")]
    string NewPassword
) : IRequest<Result>;

public sealed class UpdatePasswordCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<UpdatePasswordCommand, Result>
{
    public async Task<Result> Handle(UpdatePasswordCommand request, CancellationToken cancellationToken)
    {
        var user = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken);

        if (user is null)
            return Result.Failure(UserErrors.NotFound);

        var updateResult = user.UpdatePassword(request.NewPassword);

        if (updateResult.IsFailure)
            return updateResult;

        await dbContext.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}