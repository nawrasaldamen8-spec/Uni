using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Domain.Common;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Enrollments.Commands;

public sealed record AssignEnrollmentGradeCommand(
    Guid InstructorId,
    Guid SectionId,
    Guid StudentId,
    decimal Grade
) : IRequest<Result>;

public sealed class AssignEnrollmentGradeCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<AssignEnrollmentGradeCommand, Result>
{
    public async Task<Result> Handle(
        AssignEnrollmentGradeCommand request,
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

        var gradeResult = enrollment.AssignGrade(request.Grade);
        if (gradeResult.IsFailure)
            return gradeResult.Error;

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
