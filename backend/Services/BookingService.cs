using Antrakt.Data;
using Antrakt.Auth;
using Antrakt.Dtos;
using Antrakt.Models;
using Microsoft.EntityFrameworkCore;
namespace Antrakt.Services;
public sealed class BookingService(AppDbContext db, ILogger<BookingService> log, IActor actor) : IBookingService
{
    private async Task<Booking> Find(int id)
    {
        var b=await db.Bookings.SingleOrDefaultAsync(b=>b.Id==id)
            ?? throw new ApiException(404,"Бронь не найдена.");
        if(actor.Role=="Cashier" && b.AssigneeUserId!=actor.Id) throw new ApiException(403,"Доступ к чужой брони запрещён.");
        return b;
    }
    public async Task<IReadOnlyList<BookingResponse>> List() =>
        (await db.Bookings.AsNoTracking().Where(b=>actor.Role!="Cashier" || b.AssigneeUserId==actor.Id).OrderByDescending(b=>b.CreatedAt).ThenByDescending(b=>b.Id).ToListAsync()).Select(BookingResponse.From).ToArray();
    public async Task<BookingResponse> Get(int id) => BookingResponse.From(await Find(id));
    public async Task<BookingResponse> Create(CreateBookingRequest dto)
    {
        var (title,description)=BookingRules.Validate(dto);
        if(!await db.Events.AnyAsync(e=>e.Id==dto.EventId)) throw new ApiException(400,"Мероприятие не найдено.");
        var b=new Booking{Title=title,Description=description,EventId=dto.EventId,CreatedByUserId=actor.Id};
        db.Bookings.Add(b);await db.SaveChangesAsync();
        log.LogInformation("Create booking {Id}",b.Id);
        return BookingResponse.From(b);
    }
    private async Task SaveChanges()
    {
        try{await db.SaveChangesAsync();}
        catch(DbUpdateConcurrencyException){throw new ApiException(409,"Бронь изменилась. Обновите список и повторите действие.");}
    }
    public async Task<BookingResponse> Assign(int id, AssignBookingRequest dto)
    {
        var b=await Find(id);BookingRules.CheckAssignment(b);
        if(!await db.Users.AnyAsync(u=>u.Id==dto.AssigneeUserId&&u.Role=="Cashier")) throw new ApiException(400,"Выберите действующего кассира.");
        b.AssigneeUserId=dto.AssigneeUserId;await SaveChanges();
        log.LogInformation("Assign booking {Id}",id);return BookingResponse.From(b);
    }
    public async Task<BookingResponse> SetStatus(int id, ChangeStatusRequest dto)
    {
        var b=await Find(id);BookingRules.CheckTransition(b,dto.Status);
        b.Status=dto.Status!;await SaveChanges();log.LogInformation("Set booking {Id} status {Status}",id,b.Status);
        return BookingResponse.From(b);
    }
}
