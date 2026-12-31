using MediatR;
using Uni.Domain.Common;

namespace Uni.Application.Features.Auth.Commands;

public sealed record LogoutCommand : IRequest<Result>;

public sealed class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
{
    public Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        // Cookie sign-out is handled in the API layer via HttpContext.SignOutAsync.
        return Task.FromResult(Result.Success());
    }
}
