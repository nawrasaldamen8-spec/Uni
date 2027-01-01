using MediatR;
using Uni.Api.Extensions;
using Uni.Application.Features.Courses.Commands;
using Uni.Application.Features.Courses.Queries;
using Uni.Domain.Enums;

namespace Uni.Api.Endpoints;

public sealed class CourseEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/courses").WithTags("Courses").RequireAuthorization();

        group.MapGet("/", GetCoursesWithSections)
            .RequireAuthorization(policy =>
                policy.RequireRole(nameof(UserRole.Admin), nameof(UserRole.Student)));

        group.MapPost("/", CreateCourse)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Admin)));
    }

    private static async Task<IResult> GetCoursesWithSections(
        ISender sender,
        [AsParameters] GetCoursesWithSectionsQuery query,
        CancellationToken ct = default)
    {
        var result = await sender.Send(query, ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> CreateCourse(
        ISender sender,
        CreateCourseCommand command,
        CancellationToken ct = default)
    {
        var result = await sender.Send(command, ct);
        return result.ToHttpResult(value => Results.Created($"/api/courses/{value.Id}", value));
    }
}
