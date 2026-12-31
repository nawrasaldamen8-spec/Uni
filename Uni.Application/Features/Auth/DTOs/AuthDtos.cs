using Uni.Domain.Enums;

namespace Uni.Application.Features.Auth.DTOs;

public sealed record RegisterUserResponseDto(
    Guid UserId,
    string UserNumber);

public sealed record LoginResponseDto(
    Guid UserId,
    string UserNumber,
    string Name,
    UserRole Role);
