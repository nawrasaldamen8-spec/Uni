using Microsoft.EntityFrameworkCore;
using Uni.Domain.Entities;
using Uni.Domain.Enums;

namespace Uni.Infrastructure.Persistence.SeedData;

internal static class EnrollmentSeedData
{
    private sealed record EnrollmentSeed(
        string StudentNumber,
        string SectionKey,
        EnrollmentState State,
        decimal? Grade = null);

    private static readonly EnrollmentSeed[] Items =
    [
        // Main demo student (STU2600111): 2 Enrolled (no conflict), 2 Completed, 1 Dropped
        new("STU2600111", "DS#1", EnrollmentState.Enrolled),
        new("STU2600111", "ALG#1", EnrollmentState.Enrolled),
        new("STU2600111", "DB#1", EnrollmentState.Completed, 88.50m),
        new("STU2600111", "WEB#1", EnrollmentState.Completed, 92.00m),
        new("STU2600111", "NET#1", EnrollmentState.Dropped),

        // Full section DS#2 (10/10 Enrolled): STU2600212 .. STU2601121
        new("STU2600212", "DS#2", EnrollmentState.Enrolled),
        new("STU2600212", "OS#1", EnrollmentState.Enrolled),
        new("STU2600212", "SA#1", EnrollmentState.Completed, 81.00m),

        new("STU2600313", "DS#2", EnrollmentState.Enrolled),
        new("STU2600313", "ALG#1", EnrollmentState.Enrolled),
        new("STU2600313", "DB#1", EnrollmentState.Completed, 79.50m),

        new("STU2600414", "DS#2", EnrollmentState.Enrolled),
        new("STU2600414", "REQ#1", EnrollmentState.Enrolled),
        new("STU2600414", "ALG#1", EnrollmentState.Completed, 90.00m),

        new("STU2600515", "DS#2", EnrollmentState.Enrolled),
        new("STU2600515", "OS#1", EnrollmentState.Enrolled),
        new("STU2600515", "DS#1", EnrollmentState.Dropped),

        new("STU2600616", "DS#2", EnrollmentState.Enrolled),
        new("STU2600616", "SA#1", EnrollmentState.Enrolled),
        new("STU2600616", "TEST#1", EnrollmentState.Completed, 85.00m),

        new("STU2600717", "DS#2", EnrollmentState.Enrolled),
        new("STU2600717", "SA#2", EnrollmentState.Enrolled),
        new("STU2600717", "REQ#1", EnrollmentState.Completed, 76.00m),

        new("STU2600818", "DS#2", EnrollmentState.Enrolled),
        new("STU2600818", "TEST#1", EnrollmentState.Enrolled),
        new("STU2600818", "DB#2", EnrollmentState.Completed, 84.25m),

        new("STU2600919", "DS#2", EnrollmentState.Enrolled),
        new("STU2600919", "SA#1", EnrollmentState.Enrolled),
        new("STU2600919", "WEB#1", EnrollmentState.Completed, 95.00m),

        new("STU2601020", "DS#2", EnrollmentState.Enrolled),
        new("STU2601020", "ALG#1", EnrollmentState.Enrolled),
        new("STU2601020", "CRYP#1", EnrollmentState.Dropped),

        new("STU2601121", "DS#2", EnrollmentState.Enrolled),
        new("STU2601121", "DB#1", EnrollmentState.Enrolled),
        new("STU2601121", "NET#1", EnrollmentState.Completed, 87.00m),

        // Remaining students across IT, CS, SE, Cyber (OS#2 and TEST#2 intentionally stay 0/10)
        new("STU2601222", "DS#1", EnrollmentState.Enrolled),
        new("STU2601222", "DB#2", EnrollmentState.Enrolled),
        new("STU2601222", "WEB#1", EnrollmentState.Completed, 73.50m),

        new("STU2601323", "DS#1", EnrollmentState.Completed, 86.00m),
        new("STU2601323", "ALG#1", EnrollmentState.Dropped),
        new("STU2601323", "DB#1", EnrollmentState.Enrolled),
        new("STU2601323", "NET#1", EnrollmentState.Enrolled),

        new("STU2601424", "ALG#2", EnrollmentState.Enrolled),
        new("STU2601424", "DB#2", EnrollmentState.Enrolled),
        new("STU2601424", "SEC#1", EnrollmentState.Completed, 80.50m),

        new("STU2601525", "WEB#1", EnrollmentState.Enrolled),
        new("STU2601525", "NET#1", EnrollmentState.Enrolled),
        new("STU2601525", "DB#1", EnrollmentState.Completed, 91.00m),

        new("STU2601626", "SEC#1", EnrollmentState.Enrolled),
        new("STU2601626", "ETH#1", EnrollmentState.Enrolled),
        new("STU2601626", "CRYP#1", EnrollmentState.Completed, 89.00m),

        new("STU2601727", "SEC#1", EnrollmentState.Enrolled),
        new("STU2601727", "CRYP#1", EnrollmentState.Enrolled),
        new("STU2601727", "ETH#1", EnrollmentState.Completed, 94.00m),

        new("STU2601828", "SEC#2", EnrollmentState.Enrolled),
        new("STU2601828", "ETH#1", EnrollmentState.Enrolled),
        new("STU2601828", "ALG#2", EnrollmentState.Enrolled),

        new("STU2601929", "DS#1", EnrollmentState.Enrolled),
        new("STU2601929", "SEC#2", EnrollmentState.Enrolled),
        new("STU2601929", "CRYP#1", EnrollmentState.Completed, 78.00m),

        new("STU2602030", "OS#1", EnrollmentState.Enrolled),
        new("STU2602030", "REQ#1", EnrollmentState.Enrolled),
        new("STU2602030", "TEST#1", EnrollmentState.Dropped),
    ];

    public static async Task SeedAsync(
        ApplicationDbContext dbContext,
        Dictionary<string, Guid> userIds,
        Dictionary<string, Guid> sectionIds,
        CancellationToken cancellationToken)
    {
        var existingKeys = await dbContext.Enrollments
            .AsNoTracking()
            .Select(e => new { e.SectionId, e.StudentId })
            .ToListAsync(cancellationToken);

        var existingSet = existingKeys
            .Select(k => (k.SectionId, k.StudentId))
            .ToHashSet();

        foreach (var item in Items)
        {
            var studentId = userIds[item.StudentNumber];
            var sectionId = sectionIds[item.SectionKey];

            if (existingSet.Contains((sectionId, studentId)))
                continue;

            var created = Enrollment.Create(studentId, sectionId);
            if (created.IsFailure)
                throw new InvalidOperationException($"Failed to seed enrollment ({item.StudentNumber}, {item.SectionKey}): {created.Error.Description}");

            var enrollment = created.Value;

            if (item.State != EnrollmentState.Enrolled)
            {
                var stateResult = enrollment.ChangeState(item.State);
                if (stateResult.IsFailure)
                    throw new InvalidOperationException($"Failed to set enrollment state ({item.StudentNumber}, {item.SectionKey}): {stateResult.Error.Description}");
            }

            if (item.Grade.HasValue)
            {
                var gradeResult = enrollment.AssignGrade(item.Grade.Value);
                if (gradeResult.IsFailure)
                    throw new InvalidOperationException($"Failed to assign grade ({item.StudentNumber}, {item.SectionKey}): {gradeResult.Error.Description}");
            }

            dbContext.Enrollments.Add(enrollment);
            existingSet.Add((sectionId, studentId));
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
