
using TicketHub.Domain.Enums;

namespace TicketHub.Domain.Entities;

public class TicketStatusHistory
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public TicketStatus OldStatus { get; set; }

    public TicketStatus NewStatus { get; set; }

    public string ChangedByUserId { get; set; } = string.Empty;

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    // Navigation Property
    public Ticket Ticket { get; set; } = null!;
}
