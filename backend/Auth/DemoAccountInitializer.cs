using Antrakt.Data;
using Antrakt.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
namespace Antrakt.Auth;
public static class DemoAccountInitializer
{
    public static async Task Initialize(IServiceProvider services, IConfiguration configuration)
    {
        await using var scope=services.CreateAsyncScope();
        var db=scope.ServiceProvider.GetRequiredService<AppDbContext>();
        // Миграция создаёт четыре отключённые учебные записи без паролей.
        // Только первый локальный запуск активирует их через Identity.
        var accounts=await db.Users.Where(u=>u.PasswordHash=="!").ToListAsync();
        if(accounts.Count==0)return;
        var password=configuration["Demo:Password"];
        if(string.IsNullOrWhiteSpace(password)||password.Length<8)
            throw new InvalidOperationException("Set Demo:Password (at least 8 characters) with dotnet user-secrets before the first run.");
        var hasher=scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        foreach(var user in accounts) user.PasswordHash=hasher.HashPassword(user,password);
        await db.SaveChangesAsync();
    }
}
