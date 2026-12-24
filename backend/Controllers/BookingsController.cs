using Antrakt.Dtos;
using Antrakt.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
namespace Antrakt.Controllers;
[ApiController]
[Authorize]
[Route("api/bookings")]
public sealed class BookingsController(IBookingService service) : ControllerBase
{
    [HttpGet] public async Task<ActionResult<IReadOnlyList<BookingResponse>>> List() => Ok(await service.List());
    [HttpGet("{id:int}")] public async Task<ActionResult<BookingResponse>> Get(int id) => Ok(await service.Get(id));
    [Authorize(Roles="Administrator")]
    [HttpPost] public async Task<ActionResult<BookingResponse>> Create(CreateBookingRequest dto)
    {
        var result=await service.Create(dto);
        return CreatedAtAction(nameof(Get),new{id=result.Id},result);
    }
    [Authorize(Roles="Administrator")]
    [HttpPatch("{id:int}/assignee")] public async Task<ActionResult<BookingResponse>> Assign(int id,AssignBookingRequest dto) => Ok(await service.Assign(id,dto));
    [Authorize(Roles="Cashier")]
    [HttpPatch("{id:int}/status")] public async Task<ActionResult<BookingResponse>> SetStatus(int id,ChangeStatusRequest dto) => Ok(await service.SetStatus(id,dto));
}
