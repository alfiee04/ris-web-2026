using Antrakt.Dtos;
using Antrakt.Models;
namespace Antrakt.Services;
public static class BookingRules
{
    public static (string Title, string Description) Validate(CreateBookingRequest dto)
    {
        var title = dto.Title?.Trim() ?? "";
        var description = dto.Description?.Trim() ?? "";
        if(title.Length is < 5 or > 80) throw new ApiException(400,"Название должно содержать 5–80 символов.");
        if(dto.EventId <= 0) throw new ApiException(400,"ID мероприятия должен быть положительным.");
        if(description.Length is < 10 or > 500) throw new ApiException(400,"Описание должно содержать 10–500 символов.");
        return (title, description);
    }
    public static void CheckAssignment(Booking booking)
    {
        if(booking.Status != "New") throw new ApiException(409,"Назначение возможно только для новой брони.");
    }
    public static void CheckTransition(Booking booking, string? status)
    {
        if(status is not ("New" or "InProgress" or "Closed" or "Cancelled"))
            throw new ApiException(400,"Недопустимый статус.");
        if(booking.AssigneeUserId is null) throw new ApiException(409,"Сначала назначьте кассира.");
        var allowed = (booking.Status == "New" && status is ("InProgress" or "Cancelled"))
                   || (booking.Status == "InProgress" && status is ("Closed" or "Cancelled"));
        if(!allowed) throw new ApiException(409,"Переход между данными статусами запрещён.");
    }
}
