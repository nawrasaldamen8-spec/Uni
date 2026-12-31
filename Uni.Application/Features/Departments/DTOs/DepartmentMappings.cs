using Uni.Domain.Entities;

namespace Uni.Application.Features.Departments.DTOs;

public static class DepartmentMappings
{
    public static DepartmentDto ToDto(this Department department) =>
        new(department.Id, department.Name);
}
