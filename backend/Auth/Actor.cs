using System.Security.Claims;
namespace Antrakt.Auth;
public interface IActor { int Id { get; } string Role { get; } }
public sealed class HttpActor(IHttpContextAccessor accessor) : IActor
{
    private ClaimsPrincipal Principal => accessor.HttpContext?.User ?? throw new InvalidOperationException("No HTTP context");
    public int Id => int.Parse(Principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new InvalidOperationException("No user id"));
    public string Role => Principal.FindFirstValue(ClaimTypes.Role) ?? "";
}
