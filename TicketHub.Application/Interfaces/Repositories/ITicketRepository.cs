using TicketHub.Application.DTOs.Tickets;
using TicketHub.Domain.Entities;
using TicketHub.Domain.Enums;

namespace TicketHub.Application.Interfaces.Repositories;

public interface ITicketRepository
{
    Task<IEnumerable<Ticket>> GetAllAsync();

    Task<Ticket?> GetByIdAsync(int id);

    Task<IEnumerable<Ticket>> GetByCreatorAsync(string userId);

    Task<IEnumerable<Ticket>> GetByDepartmentAsync(int departmentId);

    Task<bool> UserIsAgentAsync(string userId);

    Task<int?> GetUserDepartmentIdAsync(string userId);

    Task<bool> AssignTicketAsync(
        int ticketId,
        string assignedToUserId,
        string changedByUserId,
        string? reason);

    Task<bool> UpdateStatusAsync(
    int ticketId,
    TicketStatus newStatus,
    string changedByUserId);

    Task AddCommentAsync(TicketComment comment);

    Task<IEnumerable<TicketComment>> GetCommentsAsync(int ticketId);

    Task<IEnumerable<TicketAssignmentHistory>> GetAssignmentHistoryAsync(
    int ticketId);

    Task<IEnumerable<TicketStatusHistory>> GetStatusHistoryAsync(
    int ticketId);

    Task<(IEnumerable<Ticket> Items, int TotalCount)> GetFilteredAsync(
    TicketQueryDto query,
    string? createdByUserId,
    int? departmentId,
    string? assignedToUserId);

    Task<TicketDashboardDto> GetDashboardAsync(
    string? createdByUserId,
    int? departmentId,
    string? assignedToUserId);

    Task<bool> DepartmentExistsAsync(int departmentId);

    Task AddAsync(Ticket ticket);

    Task<bool> SaveChangesAsync();
}