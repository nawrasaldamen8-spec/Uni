using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Domain.Common;
using Uni.Domain.Enums;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Enrollments.Commands;

public sealed record UpdateEnrollmentStateCommand(
    Guid InstructorId,
    Guid SectionId,
    Guid StudentId,
    EnrollmentState State
) : IRequest<Result>;

public sealed class UpdateEnrollmentStateCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<UpdateEnrollmentStateCommand, Result>
{
    public async Task<Result> Handle(
        UpdateEnrollmentStateCommand request,
        CancellationToken cancellationToken)
    {
        var sectionOwnedByInstructor = await dbContext.Sections
            .AsNoTracking()
            .AnyAsync(
                s => s.Id == request.SectionId && s.InstructorId == request.InstructorId,
                cancellationToken);

        if (!sectionOwnedByInstructor)
            return SectionErrors.NotFound;

        var enrollment = await dbContext.Enrollments
            .FirstOrDefaultAsync(
                e => e.SectionId == request.SectionId && e.StudentId == request.StudentId,
                cancellationToken);

        if (enrollment is null)
            return EnrollmentErrors.NotFound;

        var changeResult = enrollment.ChangeState(request.State);
        if (changeResult.IsFailure)
            return changeResult.Error;

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
