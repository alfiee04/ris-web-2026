namespace Antrakt.Models;
public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string PasswordHash { get; set; } = null!;
    public string Role { get; set; } = "";
}
