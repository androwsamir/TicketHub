
namespace TicketHub.Domain.Entities;

public class TicketComment
{
    public int Id { get; set; }

    public int TicketId { get; set; }

    public string AuthorId { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public bool IsInternal { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation Properties
    public Ticket Ticket { get; set; } = null!;
}
