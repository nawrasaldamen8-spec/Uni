using Uni.Domain.Common;

namespace Uni.Domain.Errors;

public static class UserErrors
{
    public static readonly Error NotFound =
        Error.NotFound("User.NotFound", "The specified user was not found.");

    public static readonly Error UNumberRequired =
        Error.Validation("User.UNumberRequired", "User number is required.");

    public static readonly Error DuplicateUNumber =
        Error.Conflict("User.DuplicateUNumber", "A user with this number already exists.");

    public static readonly Error NameRequired =
        Error.Validation("User.NameRequired", "User name is required.");

    public static readonly Error PasswordRequired =
        Error.Validation("User.PasswordRequired", "Password is required.");

    public static readonly Error InvalidDepartment =
        Error.Validation("User.InvalidDepartment", "A valid department must be specified.");

    public static readonly Error InvalidRole =
        Error.Validation("User.InvalidRole", "The specified user role is invalid.");

    public static readonly Error InvalidRegistrationRole =
        Error.Validation("User.InvalidRegistrationRole", "Only Student and Instructor accounts can be registered.");

    public static readonly Error InvalidCredentials =
        Error.Unauthorized("User.InvalidCredentials", "Invalid user number or password.");

    public static readonly Error InvalidSequence =
    Error.Validation("User.InvalidSequence", "Sequence number must be greater than zero.");
}