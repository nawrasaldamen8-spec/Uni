using System.Security.Claims;
using MediatR;
using Uni.Api.Extensions;
using Uni.Application.Features.Users.Queries;
using Uni.Domain.Enums;

namespace Uni.Api.Endpoints;

public sealed class UserEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users").WithTags("Users").RequireAuthorization();

        group.MapGet("/", GetUsers)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Admin)));

        group.MapGet("/instructors", GetInstructorsLookup)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Admin)));

        group.MapGet("/admin/profile", GetAdminProfile)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Admin)));

        group.MapGet("/instructor/profile", GetInstructorProfile)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Instructor)));

        group.MapGet("/student/profile", GetStudentProfile)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Student)));

        group.MapGet("/student/grades", GetStudentGradesSummary)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Student)));

        group.MapGet("/student/schedule", GetStudentSchedule)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Student)));
    }

    private static async Task<IResult> GetUsers(
        ISender sender,
        [AsParameters] GetUsersQuery query,
        CancellationToken ct = default)
    {
        var result = await sender.Send(query, ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetInstructorsLookup(
        ISender sender,
        Guid? departmentId,
        CancellationToken ct = default)
    {
        var result = await sender.Send(new GetInstructorsLookupQuery(departmentId), ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetAdminProfile(
        ISender sender,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!user.TryGetUserId(out var adminId))
            return Results.Unauthorized();

        var result = await sender.Send(new GetAdminProfileQuery(adminId), ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetInstructorProfile(
        ISender sender,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!user.TryGetUserId(out var instructorId))
            return Results.Unauthorized();

        var result = await sender.Send(new GetInstructorProfileQuery(instructorId), ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetStudentProfile(
        ISender sender,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!user.TryGetUserId(out var studentId))
            return Results.Unauthorized();

        var result = await sender.Send(new GetStudentProfileQuery(studentId), ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetStudentGradesSummary(
        ISender sender,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!user.TryGetUserId(out var studentId))
            return Results.Unauthorized();

        var result = await sender.Send(new GetStudentGradesSummaryQuery(studentId), ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> GetStudentSchedule(
        ISender sender,
        ClaimsPrincipal user,
        CancellationToken ct = default)
    {
        if (!user.TryGetUserId(out var studentId))
            return Results.Unauthorized();

        var result = await sender.Send(new GetStudentScheduleQuery(studentId), ct);
        return result.ToHttpResult();
    }
}
