using Antrakt.Models;
namespace Antrakt.Dtos;
public record CreateBookingRequest(string? Title, int EventId, string? Description);
public record AssignBookingRequest(int AssigneeUserId);
public record ChangeStatusRequest(string? Status);
public record BookingResponse(int Id, string Number, string Title, int EventId, string Description,
    string Status, DateTime CreatedAt, int CreatedByUserId, int? AssigneeUserId)
{
    public static BookingResponse From(Booking b) => new(b.Id,b.Number,b.Title,b.EventId,b.Description,
        b.Status,b.CreatedAt,b.CreatedByUserId,b.AssigneeUserId);
}
