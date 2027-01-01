using Microsoft.EntityFrameworkCore;
using Uni.Domain.Entities;
using Uni.Domain.Enums;

namespace Uni.Infrastructure.Persistence.SeedData;

internal static class SectionSeedData
{
    private sealed record SectionSeed(
        string Key,
        string CourseName,
        int SectionNum,
        string InstructorNumber,
        SectionDays Days,
        TimeOnly StartTime,
        TimeOnly EndTime);

    private static readonly SectionSeed[] Items =
    [
        // Computer Science
        new("DS#1", "Data Structures", 1, "INS2600111", SectionDays.SunMon, new(8, 30), new(10, 0)),
        new("DS#2", "Data Structures", 2, "INS2600212", SectionDays.TueWed, new(8, 30), new(10, 0)), // Full 10/10
        new("ALG#1", "Algorithms", 1, "INS2600111", SectionDays.TueWed, new(10, 0), new(11, 30)),
        new("ALG#2", "Algorithms", 2, "INS2600313", SectionDays.SunMon, new(8, 30), new(10, 0)), // Conflicts with STU2600111 DS#1
        new("OS#1", "Operating Systems", 1, "INS2600212", SectionDays.SunMon, new(11, 30), new(13, 0)),
        new("OS#2", "Operating Systems", 2, "INS2600313", SectionDays.TueWed, new(13, 30), new(15, 0)), // Empty 0/10

        // Software Engineering
        new("SA#1", "Software Architecture", 1, "INS2600414", SectionDays.SunMon, new(10, 0), new(11, 30)),
        new("SA#2", "Software Architecture", 2, "INS2600515", SectionDays.TueWed, new(10, 0), new(11, 30)),
        new("REQ#1", "Requirements Engineering", 1, "INS2600414", SectionDays.TueWed, new(11, 30), new(13, 0)),
        new("TEST#1", "Software Testing", 1, "INS2600515", SectionDays.SunMon, new(13, 30), new(15, 0)),
        new("TEST#2", "Software Testing", 2, "INS2600616", SectionDays.TueWed, new(13, 30), new(15, 0)), // Empty 0/10

        // Information Technology
        new("DB#1", "Database Systems", 1, "INS2600717", SectionDays.SunMon, new(10, 0), new(11, 30)),
        new("DB#2", "Database Systems", 2, "INS2600818", SectionDays.TueWed, new(11, 30), new(13, 0)),
        new("WEB#1", "Web Development", 1, "INS2600717", SectionDays.TueWed, new(8, 30), new(10, 0)),
        new("NET#1", "Computer Networks", 1, "INS2600818", SectionDays.SunMon, new(13, 30), new(15, 0)),

        // Cyber Security
        new("SEC#1", "Network Security", 1, "INS2600919", SectionDays.SunMon, new(11, 30), new(13, 0)),
        new("SEC#2", "Network Security", 2, "INS2601020", SectionDays.TueWed, new(13, 30), new(15, 0)),
        new("ETH#1", "Ethical Hacking", 1, "INS2600919", SectionDays.TueWed, new(10, 0), new(11, 30)),
        new("CRYP#1", "Cryptography", 1, "INS2601020", SectionDays.SunMon, new(10, 0), new(11, 30)),
    ];

    public static async Task<Dictionary<string, Guid>> SeedAsync(
        ApplicationDbContext dbContext,
        Dictionary<string, Guid> courseIds,
        Dictionary<string, Guid> userIds,
        CancellationToken cancellationToken)
    {
        var existingSections = await dbContext.Sections
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var existingByCourseAndNum = existingSections
            .ToDictionary(s => (s.CourseId, s.SectionNum), s => s.Id);

        var result = new Dictionary<string, Guid>();

        foreach (var item in Items)
        {
            var courseId = courseIds[item.CourseName];
            var instructorId = userIds[item.InstructorNumber];

            if (existingByCourseAndNum.TryGetValue((courseId, item.SectionNum), out var existingId))
            {
                result[item.Key] = existingId;
                continue;
            }

            var created = Section.Create(
                item.SectionNum,
                item.StartTime,
                item.EndTime,
                item.Days,
                courseId,
                instructorId);

            if (created.IsFailure)
                throw new InvalidOperationException($"Failed to seed section '{item.Key}': {created.Error.Description}");

            dbContext.Sections.Add(created.Value);
            result[item.Key] = created.Value.Id;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return result;
    }
}
