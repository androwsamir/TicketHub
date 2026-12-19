using TicketHub.Application.DTOs.Common;
using TicketHub.Application.DTOs.Tickets;

namespace TicketHub.Application.Interfaces.Services;

public interface ITicketService
{
    Task<TicketResponseDto> CreateAsync(
        CreateTicketDto dto,
        string createdByUserId);

    Task<IEnumerable<TicketResponseDto>> GetAllAsync();

    Task<TicketResponseDto?> GetByIdAsync(int id);

    Task<IEnumerable<TicketResponseDto>> GetByCreatorAsync(string userId);

    Task<IEnumerable<TicketResponseDto>> GetByDepartmentAsync(int departmentId);

    Task AssignAsync(
    int ticketId,
    AssignTicketDto dto,
    string changedByUserId);

    Task UpdateStatusAsync(
    int ticketId,
    UpdateTicketStatusDto dto,
    string changedByUserId,
    IList<string> roles);

    Task AddCommentAsync(
    int ticketId,
    CreateTicketCommentDto dto,
    string userId,
    IList<string> roles);

    Task<IEnumerable<TicketCommentResponseDto>> GetCommentsAsync(
        int ticketId,
        string userId,
        IList<string> roles);

    Task<IEnumerable<TicketAssignmentHistoryResponseDto>>
    GetAssignmentHistoryAsync(int ticketId);

    Task<IEnumerable<TicketStatusHistoryResponseDto>>
    GetStatusHistoryAsync(int ticketId);

    Task<PagedResponseDto<TicketResponseDto>> GetFilteredAsync(
    TicketQueryDto query,
    string? userId,
    IList<string> roles);

    Task<TicketDashboardDto> GetDashboardAsync(
    string? userId,
    IList<string> roles);
}