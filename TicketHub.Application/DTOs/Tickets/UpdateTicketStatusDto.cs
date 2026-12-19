using TicketHub.Domain.Enums;

namespace TicketHub.Application.DTOs.Tickets;

public class UpdateTicketStatusDto
{
    public TicketStatus Status { get; set; }
}