using Microsoft.EntityFrameworkCore;
using Uni.Domain.Entities;

namespace Uni.Infrastructure.Persistence.SeedData;

internal static class CourseSeedData
{
    private sealed record CourseSeed(string Name, Guid DepartmentId);

    private static readonly CourseSeed[] Items =
    [
        // Computer Science (3)
        new("Data Structures", SeedIds.ComputerScience),
        new("Algorithms", SeedIds.ComputerScience),
        new("Operating Systems", SeedIds.ComputerScience),

        // Software Engineering (3)
        new("Software Architecture", SeedIds.SoftwareEngineering),
        new("Requirements Engineering", SeedIds.SoftwareEngineering),
        new("Software Testing", SeedIds.SoftwareEngineering),

        // Information Technology (3)
        new("Database Systems", SeedIds.InformationTechnology),
        new("Web Development", SeedIds.InformationTechnology),
        new("Computer Networks", SeedIds.InformationTechnology),

        // Cyber Security (3)
        new("Network Security", SeedIds.CyberSecurity),
        new("Ethical Hacking", SeedIds.CyberSecurity),
        new("Cryptography", SeedIds.CyberSecurity),
    ];

    public static async Task<Dictionary<string, Guid>> SeedAsync(
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var names = Items.Select(i => i.Name).ToList();

        var existing = await dbContext.Courses
            .Where(c => names.Contains(c.Name))
            .ToDictionaryAsync(c => c.Name, c => c.Id, cancellationToken);

        foreach (var item in Items)
        {
            if (existing.ContainsKey(item.Name))
                continue;

            var result = Course.Create(item.Name, item.DepartmentId);
            if (result.IsFailure)
                throw new InvalidOperationException($"Failed to seed course '{item.Name}': {result.Error.Description}");

            dbContext.Courses.Add(result.Value);
            existing[item.Name] = result.Value.Id;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return existing;
    }
}
