using Uni.Domain.Entities;

namespace Uni.Application.Features.Users.DTOs;

public static class UserMappings
{
    public static InstructorLookupDto ToLookupDto(this User user) =>
        new(user.Id, user.Name);

    public static UserProfileHeaderDto ToProfileHeaderDto(this User user, string departmentName) =>
        new(user.Id, user.UserNumber, user.Name, user.Role, departmentName);
}
