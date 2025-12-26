using Microsoft.EntityFrameworkCore;
using MySqlDemo.Data;

namespace MySqlDemo.Configurations;

public static class DatabaseConfig
{
    public static void AddDatabase(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("DefaultConnection");
        
        // Replace environment variable placeholders
        connectionString = Environment.ExpandEnvironmentVariables(connectionString ?? "")
            .Replace("${DB_HOST}", Environment.GetEnvironmentVariable("DB_HOST") ?? "localhost")
            .Replace("${DB_NAME}", Environment.GetEnvironmentVariable("DB_NAME") ?? "dotnet10_db")
            .Replace("${DB_USER}", Environment.GetEnvironmentVariable("DB_USER") ?? "root")
            .Replace("${DB_PASSWORD}", Environment.GetEnvironmentVariable("DB_PASSWORD") ?? "");

        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
        );
    }
}
