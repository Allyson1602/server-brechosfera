
using Brechosfera.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Brechosfera.Infrastructure.Data.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();

        var scopedServices = scope.ServiceProvider;

        var db = scopedServices.GetRequiredService<AppDbContext>();

        await db.Database.MigrateAsync(cancellationToken);

        await ProductTypeSeeder.SeedAsync(
            db,
            cancellationToken);

        await scopedServices.SeedRolesAsync();
    }
}
