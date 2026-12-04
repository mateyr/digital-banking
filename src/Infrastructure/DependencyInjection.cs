using Application.Abstractions.Data;

using Infrastructure.Database;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
    this IServiceCollection services, string connectionString) =>
    services.AddDatabase(connectionString);

    public static void MigrateDatabase(this IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();

        scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.Migrate();
    }

    private static IServiceCollection AddDatabase(
        this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<IApplicationDbContext, ApplicationDbContext>(options => options
            .UseSqlite(connectionString)
            .UseSnakeCaseNamingConvention());

        return services;
    }
}
