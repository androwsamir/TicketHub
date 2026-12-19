namespace TicketHub.Application.DTOs.Tickets;

public class AssignTicketDto
{
    public string AssignedToUserId { get; set; } = string.Empty;
    public string? Reason { get; set; }
}