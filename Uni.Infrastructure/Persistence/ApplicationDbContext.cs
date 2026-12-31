using Microsoft.EntityFrameworkCore;
using Uni.Application.Common.Interfaces;
using Uni.Domain.Entities;
using Uni.Domain.Enums;

namespace Uni.Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options), IApplicationDbContext
{
    public DbSet<Course> Courses { get; set; }

    public DbSet<Department> Departments { get; set; }

    public DbSet<Enrollment> Enrollments { get; set; }

    public DbSet<Section> Sections { get; set; }

    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Fake Data until create Department logic
        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var csDepartmentId = Guid.Parse("11111111-1111-1111-1111-111111111111");

        modelBuilder.Entity<Department>().HasData(
            new { Id = csDepartmentId, Name = "Computer Science", CreatedAt = seedDate },
            new { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Software Engineering", CreatedAt = seedDate },
            new { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "Information Technology", CreatedAt = seedDate },
            new { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "Cyber Security", CreatedAt = seedDate });

        modelBuilder.Entity<User>().HasData(
            new
            {
                Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                UserNumber = "ADM2600101",
                Name = "System Admin",
                Role = UserRole.Admin,
                Password = "Admin123",
                DepartmentId = csDepartmentId,
                CreatedAt = seedDate
            });
    }
}
