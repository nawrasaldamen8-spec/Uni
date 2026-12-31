using Uni.Domain.Common;

namespace Uni.Domain.Errors;

public static class DepartmentErrors
{
    public static readonly Error NotFound =
        Error.NotFound("Department.NotFound", "The specified department was not found.");

    public static readonly Error NameRequired =
        Error.Validation("Department.NameRequired", "Department name is required.");

    public static readonly Error DuplicateName =
        Error.Conflict("Department.DuplicateName", "A department with this name already exists.");
}