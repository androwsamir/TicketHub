using TicketHub.Domain.Enums;

namespace TicketHub.Application.DTOs.Tickets;

public class TicketStatusHistoryResponseDto
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public TicketStatus OldStatus { get; set; }
    public TicketStatus NewStatus { get; set; }
    public string ChangedByUserId { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
}