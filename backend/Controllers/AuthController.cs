using Antrakt.Data;
using Antrakt.Models;
using Antrakt.Auth;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Antrakt.Controllers;
public record LoginRequest(string? Login, string? Password);
public record UserResponse(int Id,string Login,string Role);
[ApiController]
[Route("api/auth")]
public sealed class AuthController(AppDbContext db, IPasswordHasher<User> hasher, IActor actor) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<UserResponse>> Login(LoginRequest dto)
    {
        if(string.IsNullOrWhiteSpace(dto.Login)||string.IsNullOrEmpty(dto.Password)||dto.Login.Length>80||dto.Password.Length>200)
            return Unauthorized(new ProblemDetails{Status=401,Title="Неверный логин или пароль."});
        var login=dto.Login.Trim().ToLowerInvariant();
        var user=await db.Users.SingleOrDefaultAsync(u=>u.Login==login);
        if(user is null||DemoSeedHashes.IsUninitialized(user.PasswordHash))
            return Unauthorized(new ProblemDetails{Status=401,Title="Неверный логин или пароль."});
        var result=hasher.VerifyHashedPassword(user,user.PasswordHash,dto.Password);
        if(result==PasswordVerificationResult.Failed)
            return Unauthorized(new ProblemDetails{Status=401,Title="Неверный логин или пароль."});
        if(result==PasswordVerificationResult.SuccessRehashNeeded)
        {user.PasswordHash=hasher.HashPassword(user,dto.Password);await db.SaveChangesAsync();}
        var identity=new ClaimsIdentity(new[]{
            new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
            new Claim(ClaimTypes.Name,user.Login),new Claim(ClaimTypes.Role,user.Role)
        },CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,new ClaimsPrincipal(identity),
            new AuthenticationProperties{IsPersistent=false});
        return Ok(new UserResponse(user.Id,user.Login,user.Role));
    }
    [Authorize]
    [HttpGet("me")]
    public ActionResult<UserResponse> Me()=>Ok(new UserResponse(actor.Id,User.Identity!.Name!,actor.Role));
    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(){await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);return NoContent();}
}
