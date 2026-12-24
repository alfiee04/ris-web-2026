namespace Antrakt.Models;

public class Booking
{
    public int Id { get; set; }
    public string Number { get; set; } = null!;
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int EventId { get; set; }
    public string Status { get; set; } = "New";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CreatedByUserId { get; set; }
    public int? AssigneeUserId { get; set; }
}
