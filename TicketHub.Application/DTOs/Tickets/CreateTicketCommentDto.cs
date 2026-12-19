namespace TicketHub.Application.DTOs.Tickets;

public class CreateTicketCommentDto
{
    public string Content { get; set; } = string.Empty;
    public bool IsInternal { get; set; } = false;
}