using Microsoft.EntityFrameworkCore;
using Uni.Domain.Entities;
using Uni.Domain.Enums;

namespace Uni.Infrastructure.Persistence.SeedData;

internal static class UserSeedData
{
    private const string DefaultPassword = "Pass123";

    private sealed record UserSeed(string UserNumber, string Name, UserRole Role, Guid DepartmentId);

    private static readonly UserSeed[] Items =
    [
        // Instructors (10): 3 CS, 3 SE, 2 IT, 2 Cyber Security
        new("INS2600111", "Dr. Tariq Al-Masri", UserRole.Instructor, SeedIds.ComputerScience),
        new("INS2600212", "Dr. Lina Haddad", UserRole.Instructor, SeedIds.ComputerScience),
        new("INS2600313", "Dr. Omar Khatib", UserRole.Instructor, SeedIds.ComputerScience),
        new("INS2600414", "Dr. Rana Nasser", UserRole.Instructor, SeedIds.SoftwareEngineering),
        new("INS2600515", "Dr. Zaid Al-Qudah", UserRole.Instructor, SeedIds.SoftwareEngineering),
        new("INS2600616", "Dr. Huda Barakat", UserRole.Instructor, SeedIds.SoftwareEngineering),
        new("INS2600717", "Dr. Kareem Saleh", UserRole.Instructor, SeedIds.InformationTechnology),
        new("INS2600818", "Dr. Nadia Darwish", UserRole.Instructor, SeedIds.InformationTechnology),
        new("INS2600919", "Dr. Firas Al-Zoubi", UserRole.Instructor, SeedIds.CyberSecurity),
        new("INS2601020", "Dr. Maysa Awawdeh", UserRole.Instructor, SeedIds.CyberSecurity),

        // Students (20): 5 per department
        new("STU2600111", "Ahmad Nassar", UserRole.Student, SeedIds.ComputerScience),
        new("STU2600212", "Sara Al-Tamimi", UserRole.Student, SeedIds.ComputerScience),
        new("STU2600313", "Yousef Majali", UserRole.Student, SeedIds.ComputerScience),
        new("STU2600414", "Dana Khoury", UserRole.Student, SeedIds.ComputerScience),
        new("STU2600515", "Rami Farahat", UserRole.Student, SeedIds.ComputerScience),
        new("STU2600616", "Lama Hamdan", UserRole.Student, SeedIds.SoftwareEngineering),
        new("STU2600717", "Khaled Obeidat", UserRole.Student, SeedIds.SoftwareEngineering),
        new("STU2600818", "Nour Al-Rifai", UserRole.Student, SeedIds.SoftwareEngineering),
        new("STU2600919", "Fadi Jaber", UserRole.Student, SeedIds.SoftwareEngineering),
        new("STU2601020", "Hala Sweiss", UserRole.Student, SeedIds.SoftwareEngineering),
        new("STU2601121", "Mohammad Awad", UserRole.Student, SeedIds.InformationTechnology),
        new("STU2601222", "Reem Shami", UserRole.Student, SeedIds.InformationTechnology),
        new("STU2601323", "Bader Al-Kilani", UserRole.Student, SeedIds.InformationTechnology),
        new("STU2601424", "Tala Bisharat", UserRole.Student, SeedIds.InformationTechnology),
        new("STU2601525", "Anas Al-Harbi", UserRole.Student, SeedIds.InformationTechnology),
        new("STU2601626", "Dina Al-Najjar", UserRole.Student, SeedIds.CyberSecurity),
        new("STU2601727", "Hamza Rawashdeh", UserRole.Student, SeedIds.CyberSecurity),
        new("STU2601828", "Salma Al-Sabbagh", UserRole.Student, SeedIds.CyberSecurity),
        new("STU2601929", "Qusai Al-Momani", UserRole.Student, SeedIds.CyberSecurity),
        new("STU2602030", "Maya Al-Khatib", UserRole.Student, SeedIds.CyberSecurity),
    ];

    public static async Task<Dictionary<string, Guid>> SeedAsync(
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken)
    {
        var numbers = Items.Select(i => i.UserNumber).ToList();

        var existing = await dbContext.Users
            .Where(u => numbers.Contains(u.UserNumber))
            .ToDictionaryAsync(u => u.UserNumber, u => u.Id, cancellationToken);

        foreach (var item in Items)
        {
            if (existing.ContainsKey(item.UserNumber))
                continue;

            var result = User.Create(
                item.UserNumber,
                item.Name,
                item.Role,
                item.DepartmentId,
                DefaultPassword);

            if (result.IsFailure)
                throw new InvalidOperationException($"Failed to seed user '{item.UserNumber}': {result.Error.Description}");

            dbContext.Users.Add(result.Value);
            existing[item.UserNumber] = result.Value.Id;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return existing;
    }
}
