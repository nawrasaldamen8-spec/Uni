using Uni.Domain.Common;

namespace Uni.Domain.Errors;

public static class CourseErrors
{
    public static readonly Error NotFound =
        Error.NotFound("Course.NotFound", "The specified course was not found.");

    public static readonly Error NameRequired =
        Error.Validation("Course.NameRequired", "Course name is required.");

    public static readonly Error DuplicateName =
        Error.Conflict("Course.DuplicateName", "A course with this name already exists.");

    public static readonly Error InvalidDepartment =
        Error.Validation("Course.InvalidDepartment", "A valid department must be specified.");
}