using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Domain.Common;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Sections.Commands;

public sealed record DeleteSectionCommand(Guid SectionId) : IRequest<Result>;

public sealed class DeleteSectionCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<DeleteSectionCommand, Result>
{
    public async Task<Result> Handle(
        DeleteSectionCommand request,
        CancellationToken cancellationToken)
    {
        var section = await dbContext.Sections
            .FirstOrDefaultAsync(s => s.Id == request.SectionId, cancellationToken);

        if (section is null)
            return SectionErrors.NotFound;

        var hasEnrollments = await dbContext.Enrollments
            .AnyAsync(e => e.SectionId == section.Id, cancellationToken);

        if (hasEnrollments)
            return SectionErrors.HasEnrolledStudents;

        dbContext.Sections.Remove(section);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
