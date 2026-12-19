using TicketHub.Domain.Enums;

namespace TicketHub.Application.DTOs.Tickets;

public class TicketQueryDto
{
    public TicketStatus? Status { get; set; }
    public TicketPriority? Priority { get; set; }
    public string? SearchTerm { get; set; }
    public string SortBy { get; set; } = "CreatedAt";
    public bool SortDescending { get; set; } = true;
    public int? DepartmentId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}