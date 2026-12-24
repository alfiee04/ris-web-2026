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
        // Справочные seed-хеши соответствуют случайным одноразовым паролям,
        // которые не сохранены. Только Development активирует эти аккаунты.
        // Существующие рабочие хеши не меняются при обновлении или рестарте.
        var seedHashes=DemoSeedHashes.Values;
        var accounts=await db.Users.Where(u=>u.PasswordHash=="!" || seedHashes.Contains(u.PasswordHash)).ToListAsync();
        if(accounts.Count==0)return;
        var password=configuration["Demo:Password"];
        if(string.IsNullOrWhiteSpace(password)||password.Length<8||password.Length>200)
            throw new InvalidOperationException("Set Demo:Password (8 to 200 characters) with dotnet user-secrets before the first run.");
        var hasher=scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        foreach(var user in accounts) user.PasswordHash=hasher.HashPassword(user,password);
        await db.SaveChangesAsync();
    }
}
