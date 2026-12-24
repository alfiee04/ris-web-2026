using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
namespace Antrakt.Data;
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var config=new ConfigurationBuilder().AddJsonFile("appsettings.json",optional:true)
            .AddUserSecrets<AppDbContextFactory>(optional:true).AddEnvironmentVariables().Build();
        // Локальная настройка требуется даже для миграций: пароль не хранится в проекте.
        var connection=config.GetConnectionString("Default") ?? throw new InvalidOperationException("Set ConnectionStrings:Default using user-secrets.");
        return new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().UseNpgsql(connection).Options);
    }
}
