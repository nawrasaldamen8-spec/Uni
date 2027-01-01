using Microsoft.Extensions.DependencyInjection;

namespace Uni.Infrastructure.Persistence.SeedData;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var userIds = await UserSeedData.SeedAsync(dbContext, cancellationToken);
        var courseIds = await CourseSeedData.SeedAsync(dbContext, cancellationToken);
        var sectionIds = await SectionSeedData.SeedAsync(dbContext, courseIds, userIds, cancellationToken);
        await EnrollmentSeedData.SeedAsync(dbContext, userIds, sectionIds, cancellationToken);
    }
}
