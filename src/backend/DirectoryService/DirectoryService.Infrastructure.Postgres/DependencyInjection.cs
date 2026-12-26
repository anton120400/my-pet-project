using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DirectoryService.Infrastructure.Postgres;

public static class DependencyInjection
{
    public static IServiceCollection AddPostgres(this IServiceCollection services, IConfiguration configuration)
    {
        var settings = configuration.GetSection("Database").Get<DatabaseOptions>() ?? new();
        var connectionString = configuration.GetConnectionString("DirectoryService")
            ?? settings.GetConnectionString();

        services.AddDbContext<DirectoryDbContext>(options =>
            options.UseNpgsql(connectionString).EnableDetailedErrors());
        return services;
    }
}
