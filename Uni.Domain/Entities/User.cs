using Uni.Domain.Common;
using Uni.Domain.Enums;
using Uni.Domain.Errors;

namespace Uni.Domain.Entities;

public sealed class User : BaseEntity
{
    public string UserNumber { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public UserRole Role { get; private set; }
    public string Password { get; private set; } = string.Empty;
    public Guid DepartmentId { get; private set; }

    private User() { }

    public static Result<User> Create(
        string userNumber,
        string name,
        UserRole role,
        Guid departmentId,
        string password)
    {
        if (string.IsNullOrWhiteSpace(userNumber))
            return UserErrors.UNumberRequired;

        if (string.IsNullOrWhiteSpace(name))
            return UserErrors.NameRequired;

        if (string.IsNullOrWhiteSpace(password))
            return UserErrors.PasswordRequired;

        if (!Enum.IsDefined(role))
            return UserErrors.InvalidRole;
            
        if (departmentId == Guid.Empty)
            return UserErrors.InvalidDepartment;

        return new User
        {
            UserNumber = userNumber.Trim(),
            Name = name.Trim(),
            Role = role,
            DepartmentId = departmentId,
            Password = password
        };
    }

    public Result UpdatePassword(string newPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword))
            return Result.Failure(UserErrors.PasswordRequired);

        Password = newPassword;
        return Result.Success();
    }
}