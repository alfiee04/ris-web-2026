namespace Antrakt.Auth;

/// <summary>Настоящие хеши случайных одноразовых паролей, созданные PasswordHasher.
/// Исходные пароли не сохранены. Эти записи активируются только локально
/// через Demo:Password; существующие пользовательские хеши не заменяются.</summary>
public static class DemoSeedHashes
{
    public const string Admin = "AQAAAAIAAYagAAAAEOH0jy0bFSieE855daLAH5bhqWyQhmeu3YzNbyXVelRf32sfiu2C53dn1q6pNOEsww==";
    public const string Cashier = "AQAAAAIAAYagAAAAEIPkWc/8VcAv8Pt3/ZV81m6dO9PMPi3EDlh74qjrYv0p6836RcquzMFq1Dp0szh4ig==";
    public const string Cashier2 = "AQAAAAIAAYagAAAAEEMgYd2YimV7bPcDE3/N2z3aEOVUOIuWgKv0wEURi4zGg4Gs+urkd0H2xXTuWIqpCg==";
    public const string Manager = "AQAAAAIAAYagAAAAECmEVtGLg6XFSu6wOyN28fMTVl1t5uUHoeLuf9fcsn0A8JR1alNUz6L8yWWoDaREAQ==";
    public static string[] Values => [Admin, Cashier, Cashier2, Manager];
    // Поддержка старой InitialCreate при обновлении существующей БД.
    public static bool IsUninitialized(string hash) => hash == "!" || Values.Contains(hash);
}
