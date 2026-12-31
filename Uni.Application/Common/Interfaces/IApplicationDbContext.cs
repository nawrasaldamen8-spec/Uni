using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Uni.Domain.Entities;

namespace Uni.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DatabaseFacade Database { get; }
    DbSet<Course> Courses { get; }
    DbSet<Department> Departments { get; }
    DbSet<Enrollment> Enrollments { get; }
    DbSet<Section> Sections { get; }
    DbSet<User> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
