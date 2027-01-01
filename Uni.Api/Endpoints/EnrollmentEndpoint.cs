using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using MediatR;
using Uni.Api.Extensions;
using Uni.Application.Features.Enrollments.Commands;
using Uni.Domain.Enums;

namespace Uni.Api.Endpoints;

public sealed class EnrollmentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/enrollments").WithTags("Enrollments").RequireAuthorization();

        group.MapPost("/", EnrollInSection)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Student)));

        group.MapPut("/{sectionId:guid}/students/{studentId:guid}/state", UpdateEnrollmentState)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Instructor)));

        group.MapPut("/{sectionId:guid}/students/{studentId:guid}/grade", AssignEnrollmentGrade)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Instructor)));
    }

    private static async Task<IResult> EnrollInSection(
        ISender sender,
        EnrollRequest request,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!user.TryGetUserId(out var studentId))
            return Results.Unauthorized();

        var result = await sender.Send(new EnrollInSectionCommand(studentId, request.SectionId), ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> UpdateEnrollmentState(
        ISender sender,
        Guid sectionId,
        Guid studentId,
        UpdateStateRequest request,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!user.TryGetUserId(out var instructorId))
            return Results.Unauthorized();

        var result = await sender.Send(
            new UpdateEnrollmentStateCommand(instructorId, sectionId, studentId, request.State),
            ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> AssignEnrollmentGrade(
        ISender sender,
        Guid sectionId,
        Guid studentId,
        AssignGradeRequest request,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!user.TryGetUserId(out var instructorId))
            return Results.Unauthorized();

        var result = await sender.Send(
            new AssignEnrollmentGradeCommand(instructorId, sectionId, studentId, request.Grade),
            ct);
        return result.ToHttpResult();
    }

    private sealed record EnrollRequest([property: Required] Guid SectionId);

    private sealed record UpdateStateRequest([property: Required] EnrollmentState State);

    private sealed record AssignGradeRequest([property: Required] decimal Grade);
}
