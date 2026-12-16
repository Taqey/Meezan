using Meezan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.Tests.Testing;

public static class TestDbContextServiceCollectionExtensions
{
    public static IServiceCollection RemoveApplicationDbContextRegistrations(this IServiceCollection services)
    {
        var descriptors = services.Where(d =>
            d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>) ||
            d.ServiceType == typeof(DbContextOptions) ||
            d.ServiceType == typeof(ApplicationDbContext) ||
            (d.ServiceType.FullName ?? string.Empty).Contains("IDbContextOptionsConfiguration", StringComparison.Ordinal) ||
            (d.ServiceType.FullName ?? string.Empty).Contains("IDbContextPool", StringComparison.Ordinal) ||
            (d.ServiceType.FullName ?? string.Empty).Contains("IScopedDbContextLease", StringComparison.Ordinal))
            .ToList();

        foreach (var descriptor in descriptors)
        {
            services.Remove(descriptor);
        }

        return services;
    }
}
