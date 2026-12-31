using Uni.Domain.Common;
using Uni.Domain.Errors;

namespace Uni.Domain.Entities;

public sealed class Department : BaseEntity
{
    private Department() { }
    public string Name { get; private set; } = string.Empty;

    public static Result<Department> Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return DepartmentErrors.NameRequired;

        return new Department
        {
            Name = name.Trim()
        };
    }
}