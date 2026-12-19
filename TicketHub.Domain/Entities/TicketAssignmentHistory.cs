
namespace TicketHub.Domain.Entities;

public class TicketAssignmentHistory
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public string? PreviousAssigneeId { get; set; }

    public string? NewAssigneeId { get; set; }

    public string ChangedByUserId { get; set; } = string.Empty;

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;

    public string? Reason { get; set; }

    // Navigation Property
    public Ticket Ticket { get; set; } = null!;
}
