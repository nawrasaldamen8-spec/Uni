using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Uni.Api.Extensions;
using Uni.Application.Features.Auth.Commands;
using Uni.Application.Features.Auth.DTOs;

namespace Uni.Api.Endpoints;

public sealed class AuthEndpoint : IEndpoint
{
    private const string UserNumberClaimType = "user_number";

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("Auth");

        group.MapPost("/register", Register);
        group.MapPost("/login", Login);
        group.MapPost("/logout", Logout).RequireAuthorization();
        group.MapPut("/password", UpdatePassword).RequireAuthorization();
        group.MapGet("/me", GetCurrentUser).RequireAuthorization();
    }

    private static async Task<IResult> Register(
        ISender sender,
        RegisterUserCommand command,
        CancellationToken ct = default)
    {
        var result = await sender.Send(command, ct);
        return result.ToHttpResult(value => Results.Created($"/api/users/{value.UserId}", value));
    }

    private static async Task<IResult> Login(
        ISender sender,
        LoginCommand command,
        HttpContext httpContext,
        CancellationToken ct = default)
    {
        var result = await sender.Send(command, ct);

        if (result.IsFailure)
            return result.ToProblemDetails();

        var principal = CreateClaimsPrincipal(result.Value);

        await httpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);

        return Results.Ok(result.Value);
    }

    private static async Task<IResult> Logout(
        ISender sender,
        HttpContext httpContext,
        CancellationToken ct = default)
    {
        var result = await sender.Send(new LogoutCommand(), ct);

        if (result.IsFailure)
            return result.ToProblemDetails();

        await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return Results.NoContent();
    }

    private static async Task<IResult> UpdatePassword(
        ISender sender,
        UpdatePasswordRequest request,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!TryGetUserId(user, out var userId))
            return Results.Unauthorized();

        var result = await sender.Send(new UpdatePasswordCommand(userId, request.NewPassword), ct);
        return result.ToHttpResult();
    }

    private static IResult GetCurrentUser(ClaimsPrincipal user)
    {
        return Results.Ok(new
        {
            UserId = user.FindFirstValue(ClaimTypes.NameIdentifier),
            Name = user.FindFirstValue(ClaimTypes.Name),
            Role = user.FindFirstValue(ClaimTypes.Role),
            UserNumber = user.FindFirstValue(UserNumberClaimType)
        });
    }

    private static ClaimsPrincipal CreateClaimsPrincipal(LoginResponseDto user)
    {
        Claim[] claims =
        [
            new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(ClaimTypes.Role, user.Role.ToString()),
            new(UserNumberClaimType, user.UserNumber)
        ];

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        return new ClaimsPrincipal(identity);
    }

    private static bool TryGetUserId(ClaimsPrincipal user, out Guid userId) =>
        Guid.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out userId);

    private sealed record UpdatePasswordRequest(
        [property: Required]
        [property: StringLength(12, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 12 characters.")]
        string NewPassword);
}
