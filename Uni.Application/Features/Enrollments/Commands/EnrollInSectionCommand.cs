using MediatR;
using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Domain.Common;
using Uni.Domain.Entities;
using Uni.Domain.Enums;
using Uni.Domain.Errors;

namespace Uni.Application.Features.Enrollments.Commands;

public sealed record EnrollInSectionCommand(
    Guid StudentId,
    Guid SectionId
) : IRequest<Result>;

public sealed class EnrollInSectionCommandHandler(IApplicationDbContext dbContext)
    : IRequestHandler<EnrollInSectionCommand, Result>
{
    public async Task<Result> Handle(
        EnrollInSectionCommand request,
        CancellationToken cancellationToken)
    {
        var student = await dbContext.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == request.StudentId, cancellationToken);

        if (student is null)
            return UserErrors.NotFound;

        if (student.Role != UserRole.Student)
            return EnrollmentErrors.UserNotStudent;

        var section = await dbContext.Sections
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.SectionId, cancellationToken);

        if (section is null)
            return SectionErrors.NotFound;

        var alreadyEnrolled = await dbContext.Enrollments
            .AnyAsync(
                e => e.StudentId == student.Id && e.SectionId == section.Id,
                cancellationToken);

        if (alreadyEnrolled)
            return EnrollmentErrors.AlreadyEnrolled;

        var activeCount = await dbContext.Enrollments
            .CountAsync(
                e => e.SectionId == section.Id && e.State == EnrollmentState.Enrolled,
                cancellationToken);

        if (section.IsFull(activeCount))
            return SectionErrors.Full;

        var currentSections = await (
            from e in dbContext.Enrollments.AsNoTracking()
            join s in dbContext.Sections.AsNoTracking() on e.SectionId equals s.Id
            where e.StudentId == student.Id && e.State == EnrollmentState.Enrolled
            select s
        ).ToListAsync(cancellationToken);

        if (currentSections.Any(section.HasTimeConflictWith))
            return SectionErrors.TimeConflict;

        var enrollmentResult = Enrollment.Create(student.Id, section.Id);
        if (enrollmentResult.IsFailure)
            return enrollmentResult.Error;

        dbContext.Enrollments.Add(enrollmentResult.Value);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
