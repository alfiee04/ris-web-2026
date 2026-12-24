using Antrakt.Dtos;
namespace Antrakt.Services;
public interface IBookingService
{
    Task<IReadOnlyList<BookingResponse>> List();
    Task<BookingResponse> Get(int id);
    Task<BookingResponse> Create(CreateBookingRequest dto);
    Task<BookingResponse> Assign(int id, AssignBookingRequest dto);
    Task<BookingResponse> SetStatus(int id, ChangeStatusRequest dto);
}
