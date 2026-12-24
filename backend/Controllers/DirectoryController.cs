using Antrakt.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Antrakt.Controllers;
[ApiController]
[Authorize]
[Route("api")]
public sealed class DirectoryController(AppDbContext db) : ControllerBase
{
    [HttpGet("events")]
    public async Task<IActionResult> Events()=>Ok(await db.Events.AsNoTracking().OrderBy(e=>e.Id).Select(e=>new{e.Id,e.Name,e.StartsAt}).ToListAsync());
    [Authorize(Roles="Administrator")]
    [HttpGet("users/cashiers")]
    public async Task<IActionResult> Cashiers()=>Ok(await db.Users.AsNoTracking().Where(u=>u.Role=="Cashier").OrderBy(u=>u.Id).Select(u=>new{u.Id,u.Login}).ToListAsync());
}
