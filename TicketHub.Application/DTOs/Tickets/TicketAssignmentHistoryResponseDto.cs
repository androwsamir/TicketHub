namespace TicketHub.Application.DTOs.Tickets;

public class TicketAssignmentHistoryResponseDto
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public string? PreviousAssigneeId { get; set; }
    public string? NewAssigneeId { get; set; }
    public string ChangedByUserId { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
    public string? Reason { get; set; }
}