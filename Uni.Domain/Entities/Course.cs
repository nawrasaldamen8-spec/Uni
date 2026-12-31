using Uni.Domain.Common;
using Uni.Domain.Errors;

namespace Uni.Domain.Entities;

public sealed class Course : BaseEntity
{
    private Course() { }
    public string Name { get; private set; } = string.Empty;
    public Guid DepartmentId { get; private set; }
    
    public static Result<Course> Create(string name, Guid departmentId)
    {
        if (string.IsNullOrWhiteSpace(name))
            return CourseErrors.NameRequired;

        if (departmentId == Guid.Empty)
            return CourseErrors.InvalidDepartment;

        return new Course
        {
            Name = name.Trim(),
            DepartmentId = departmentId
        };
    }
}