using System.Security.Claims;
using MediatR;
using Uni.Api.Extensions;
using Uni.Application.Features.Sections.Commands;
using Uni.Application.Features.Sections.Queries;
using Uni.Domain.Enums;

namespace Uni.Api.Endpoints;

public sealed class SectionEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/sections").WithTags("Sections").RequireAuthorization();

        group.MapPost("/", CreateSection)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Admin)));

        group.MapDelete("/{sectionId:guid}", DeleteSection)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Admin)));

        group.MapGet("/{sectionId:guid}/students", GetSectionStudents)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Instructor)));
    }

    private static async Task<IResult> CreateSection(
        ISender sender,
        CreateSectionCommand command,
        CancellationToken ct = default)
    {
        var result = await sender.Send(command, ct);
        return result.ToHttpResult(value => Results.Created($"/api/sections/{value.SectionId}", value));
    }

    private static async Task<IResult> DeleteSection(
        ISender sender,
        Guid sectionId,
        CancellationToken ct = default)
    {
        var result = await sender.Send(new DeleteSectionCommand(sectionId), ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetSectionStudents(
        ISender sender,
        Guid sectionId,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!user.TryGetUserId(out var instructorId))
            return Results.Unauthorized();

        var result = await sender.Send(new GetSectionStudentsQuery(sectionId, instructorId), ct);
        return result.ToHttpResult();
    }
}
