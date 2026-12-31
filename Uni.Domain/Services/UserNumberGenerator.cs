using Uni.Domain.Common;
using Uni.Domain.Enums;
using Uni.Domain.Errors;

namespace Uni.Domain.Services;

public static class UserNumberGenerator
{
    public static Result<string> Generate(UserRole role, int sequence)
    {
        if (!Enum.IsDefined(role))
            return UserErrors.InvalidRole;

        if (sequence <= 0)
            return UserErrors.InvalidSequence;

        var year = DateTime.UtcNow.Year % 100;
        var randomPart = Random.Shared.Next(10, 100); // 10..99

        var prefix = role switch
        {
            UserRole.Student => "STU",
            UserRole.Instructor => "INS",
            UserRole.Admin => "ADM",
            _ => null
        };

        if (prefix is null)
            return UserErrors.InvalidRole;

        return $"{prefix}{year:D2}{sequence:D3}{randomPart}";
    }
}