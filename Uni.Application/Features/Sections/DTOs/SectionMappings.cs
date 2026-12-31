using Uni.Domain.Entities;

namespace Uni.Application.Features.Sections.DTOs;

public static class SectionMappings
{
    public static CreateSectionResponseDto ToCreateResponse(this Section section) =>
        new(section.Id, section.SectionNum);
}
