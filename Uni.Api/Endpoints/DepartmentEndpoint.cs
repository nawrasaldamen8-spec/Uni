using MediatR;
using Uni.Api.Extensions;
using Uni.Application.Features.Departments.Commands;
using Uni.Application.Features.Departments.Queries;
using Uni.Domain.Enums;

namespace Uni.Api.Endpoints;

public sealed class DepartmentEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/departments").WithTags("Departments");

        group.MapGet("/", GetDepartments);

        group.MapPost("/", CreateDepartment)
            .RequireAuthorization(policy => policy.RequireRole(nameof(UserRole.Admin)));
    }

    private static async Task<IResult> GetDepartments(
        ISender sender,
        CancellationToken ct = default)
    {
        var result = await sender.Send(new GetDepartmentsQuery(), ct);
        return result.ToHttpResult();
    }

    private static async Task<IResult> CreateDepartment(
        ISender sender,
        CreateDepartmentCommand command,
        CancellationToken ct = default)
    {
        var result = await sender.Send(command, ct);
        return result.ToHttpResult(value => Results.Created($"/api/departments/{value.Id}", value));
    }
}
