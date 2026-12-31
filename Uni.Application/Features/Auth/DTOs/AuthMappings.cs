using Uni.Domain.Entities;

namespace Uni.Application.Features.Auth.DTOs;

public static class AuthMappings
{
    public static RegisterUserResponseDto ToRegisterResponse(this User user) =>
        new(user.Id, user.UserNumber);

    public static LoginResponseDto ToLoginResponse(this User user) =>
        new(user.Id, user.UserNumber, user.Name, user.Role);
}
