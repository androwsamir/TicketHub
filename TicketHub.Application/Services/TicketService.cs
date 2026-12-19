using TicketHub.Application.DTOs.Common;
using TicketHub.Application.DTOs.Tickets;
using TicketHub.Application.Interfaces.Repositories;
using TicketHub.Application.Interfaces.Services;
using TicketHub.Domain.Constants;
using TicketHub.Domain.Entities;
using TicketHub.Domain.Enums;

namespace TicketHub.Infrastructure.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepository;
    private readonly IUserRepository _userRepository;

    public TicketService(
    ITicketRepository ticketRepository,
    IUserRepository userRepository)
    {
        _ticketRepository = ticketRepository;
        _userRepository = userRepository;
    }

    public async Task<TicketResponseDto> CreateAsync(
        CreateTicketDto dto,
        string createdByUserId)
    {
        if (string.IsNullOrWhiteSpace(createdByUserId))
            throw new UnauthorizedAccessException(
                "Authenticated user ID is required.");

        if (!await _ticketRepository.DepartmentExistsAsync(dto.DepartmentId))
            throw new InvalidOperationException("Department not found.");

        var ticket = new Ticket
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Priority = dto.Priority,
            Status = TicketStatus.Open,
            CreatedByUserId = createdByUserId,
            DepartmentId = dto.DepartmentId,
            CreatedAt = DateTime.UtcNow
        };

        await _ticketRepository.AddAsync(ticket);

        var isSaved = await _ticketRepository.SaveChangesAsync();

        if (!isSaved)
            throw new InvalidOperationException(
                "Failed to create ticket.");

        var createdTicket = await _ticketRepository.GetByIdAsync(ticket.Id);

        var mappedTickets = await MapToDtosAsync(new[] { createdTicket! });

        return mappedTickets.First();
    }

    public async Task<IEnumerable<TicketResponseDto>> GetAllAsync()
    {
        var tickets = await _ticketRepository.GetAllAsync();

        return await MapToDtosAsync(tickets);
    }

    public async Task<TicketResponseDto?> GetByIdAsync(int id)
    {
        var ticket = await _ticketRepository.GetByIdAsync(id);

        if (ticket == null)
            return null;

        var mappedTickets = await MapToDtosAsync(new[] { ticket });

        return mappedTickets.First();
    }

    public async Task<IEnumerable<TicketResponseDto>> GetByCreatorAsync(
    string userId)
    {
        var tickets = await _ticketRepository.GetByCreatorAsync(userId);

        return await MapToDtosAsync(tickets);
    }

    public async Task<IEnumerable<TicketResponseDto>> GetByDepartmentAsync(
    int departmentId)
    {
        var tickets = await _ticketRepository.GetByDepartmentAsync(departmentId);

        return await MapToDtosAsync(tickets);
    }

    public async Task AssignAsync(
    int ticketId,
    AssignTicketDto dto,
    string changedByUserId)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId);

        if (ticket == null)
            throw new KeyNotFoundException("Ticket not found.");

        if (!await _ticketRepository.UserIsAgentAsync(dto.AssignedToUserId))
        {
            throw new InvalidOperationException(
                "The selected user is not an Agent.");
        }

        var agentDepartmentId =
            await _ticketRepository.GetUserDepartmentIdAsync(
                dto.AssignedToUserId);

        if (agentDepartmentId != ticket.DepartmentId)
        {
            throw new InvalidOperationException(
                "The Agent must belong to the ticket's department.");
        }

        if (ticket.AssignedToUserId == dto.AssignedToUserId)
        {
            throw new InvalidOperationException(
                "The ticket is already assigned to this Agent.");
        }

        var isAssigned = await _ticketRepository.AssignTicketAsync(
            ticketId,
            dto.AssignedToUserId,
            changedByUserId,
            dto.Reason);

        if (!isAssigned)
            throw new InvalidOperationException(
                "Failed to assign the ticket.");
    }

    public async Task UpdateStatusAsync(
    int ticketId,
    UpdateTicketStatusDto dto,
    string changedByUserId,
    IList<string> roles)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId);

        if (ticket == null)
            throw new KeyNotFoundException("Ticket not found.");

        // Only Admins and Agents can update ticket status.
        if (!roles.Contains(AppRoles.Admin) &&
            !roles.Contains(AppRoles.Agent))
        {
            throw new UnauthorizedAccessException(
                "Only Admins and Agents can update ticket status.");
        }

        // Admins can update any ticket.
        // Agents can update only tickets assigned to them.
        EnsureTicketAccess(ticket, changedByUserId, roles);

        var allowedTransitions = new Dictionary<TicketStatus, TicketStatus[]>
    {
        {
            TicketStatus.Open,
            new[] { TicketStatus.InProgress }
        },
        {
            TicketStatus.InProgress,
            new[] { TicketStatus.Resolved }
        },
        {
            TicketStatus.Resolved,
            new[] { TicketStatus.Closed }
        },
        {
            TicketStatus.Closed,
            Array.Empty<TicketStatus>()
        }
    };

        if (!allowedTransitions.TryGetValue(
                ticket.Status, out var allowedStatuses) ||
            !allowedStatuses.Contains(dto.Status))
        {
            throw new InvalidOperationException(
                $"Cannot change ticket status from {ticket.Status} to {dto.Status}.");
        }

        var isUpdated = await _ticketRepository.UpdateStatusAsync(
            ticketId,
            dto.Status,
            changedByUserId);

        if (!isUpdated)
            throw new InvalidOperationException(
                "Failed to update ticket status.");
    }

    public async Task AddCommentAsync(
    int ticketId,
    CreateTicketCommentDto dto,
    string userId,
    IList<string> roles)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId);

        if (ticket == null)
            throw new KeyNotFoundException("Ticket not found.");

        EnsureTicketAccess(ticket, userId, roles);

        bool canCreateInternal =
            roles.Contains(AppRoles.Admin) ||
            roles.Contains(AppRoles.Agent);

        if (dto.IsInternal && !canCreateInternal)
            throw new UnauthorizedAccessException(
                "Only Admins and Agents can create internal comments.");

        var comment = new TicketComment
        {
            TicketId = ticketId,
            AuthorId = userId,
            Content = dto.Content.Trim(),
            IsInternal = dto.IsInternal,
            CreatedAt = DateTime.UtcNow
        };

        await _ticketRepository.AddCommentAsync(comment);
    }

    public async Task<IEnumerable<TicketCommentResponseDto>> GetCommentsAsync(
        int ticketId,
        string userId,
        IList<string> roles)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId);

        if (ticket == null)
            throw new KeyNotFoundException("Ticket not found.");

        EnsureTicketAccess(ticket, userId, roles);

        bool canViewInternal =
            roles.Contains(AppRoles.Admin) ||
            roles.Contains(AppRoles.Agent);

        var comments = await _ticketRepository.GetCommentsAsync(ticketId);

        return comments
            .Where(c => canViewInternal || !c.IsInternal)
            .Select(c => new TicketCommentResponseDto
            {
                Id = c.Id,
                TicketId = c.TicketId,
                AuthorId = c.AuthorId,
                Content = c.Content,
                IsInternal = c.IsInternal,
                CreatedAt = c.CreatedAt
            });
    }

    public async Task<IEnumerable<TicketAssignmentHistoryResponseDto>>
    GetAssignmentHistoryAsync(int ticketId)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId);

        if (ticket == null)
            throw new KeyNotFoundException("Ticket not found.");

        var history = await _ticketRepository.GetAssignmentHistoryAsync(ticketId);

        return history.Select(h => new TicketAssignmentHistoryResponseDto
        {
            Id = h.Id,
            TicketId = h.TicketId,
            PreviousAssigneeId = h.PreviousAssigneeId,
            NewAssigneeId = h.NewAssigneeId,
            ChangedByUserId = h.ChangedByUserId,
            ChangedAt = h.ChangedAt,
            Reason = h.Reason
        });
    }

    public async Task<IEnumerable<TicketStatusHistoryResponseDto>>
    GetStatusHistoryAsync(int ticketId)
    {
        var ticket = await _ticketRepository.GetByIdAsync(ticketId);

        if (ticket == null)
            throw new KeyNotFoundException("Ticket not found.");

        var history = await _ticketRepository.GetStatusHistoryAsync(ticketId);

        return history.Select(h => new TicketStatusHistoryResponseDto
        {
            Id = h.Id,
            TicketId = h.TicketId,
            OldStatus = h.OldStatus,
            NewStatus = h.NewStatus,
            ChangedByUserId = h.ChangedByUserId,
            ChangedAt = h.ChangedAt
        });
    }

    public async Task<TicketDashboardDto> GetDashboardAsync(
    string? userId,
    IList<string> roles)
    {
        string? createdByUserId = null;
        int? departmentId = null;
        string? assignedToUserId = null;

        if (roles.Contains(AppRoles.Admin))
        {
            // Admin sees statistics for all tickets.
        }
        else if (roles.Contains(AppRoles.Agent))
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException();

            assignedToUserId = userId;
        }
        else if (roles.Contains(AppRoles.Employee))
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException();

            createdByUserId = userId;
        }
        else
        {
            throw new UnauthorizedAccessException();
        }

        return await _ticketRepository.GetDashboardAsync(
            createdByUserId,
            departmentId,
            assignedToUserId);
    }

    public async Task<PagedResponseDto<TicketResponseDto>> GetFilteredAsync(
    TicketQueryDto query,
    string? userId,
    IList<string> roles)
    {
        string? createdByUserId = null;
        int? departmentId = null;
        string? assignedToUserId = null;

        if (roles.Contains(AppRoles.Admin))
        {
            // Admin can see all tickets.
        }
        else if (roles.Contains(AppRoles.Agent))
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException();

            assignedToUserId = userId;
        }
        else if (roles.Contains(AppRoles.Employee))
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new UnauthorizedAccessException();

            createdByUserId = userId;
        }
        else
        {
            throw new UnauthorizedAccessException();
        }

        var (items, totalCount) = await _ticketRepository.GetFilteredAsync(
            query,
            createdByUserId,
            departmentId,
            assignedToUserId);

        var totalPages = (int)Math.Ceiling(
            totalCount / (double)query.PageSize);

        var mappedItems = await MapToDtosAsync(items);

        return new PagedResponseDto<TicketResponseDto>
        {
            Items = mappedItems,
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    private async Task<IEnumerable<TicketResponseDto>> MapToDtosAsync(
    IEnumerable<Ticket> tickets)
    {
        var ticketList = tickets.ToList();

        var userIds = ticketList
            .SelectMany(ticket => new[]
            {
            ticket.CreatedByUserId,
            ticket.AssignedToUserId
            })
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct()
            .ToList();

        var userNames = await _userRepository.GetUserNamesAsync(userIds);

        return ticketList.Select(ticket =>
        {
            var dto = MapToDto(ticket);

            dto.CreatedByName = userNames.GetValueOrDefault(
                ticket.CreatedByUserId, "Unknown User");

            if (ticket.AssignedToUserId != null)
            {
                dto.AssignedToName = userNames.GetValueOrDefault(
                    ticket.AssignedToUserId, "Unknown User");
            }

            return dto;
        });
    }

    private static void EnsureTicketAccess(
    Ticket ticket,
    string userId,
    IList<string> roles)
    {
        if (roles.Contains(AppRoles.Admin))
            return;

        if (roles.Contains(AppRoles.Agent) &&
            ticket.AssignedToUserId == userId)
            return;

        if (roles.Contains(AppRoles.Employee) &&
            ticket.CreatedByUserId == userId)
            return;

        throw new UnauthorizedAccessException(
            "You are not authorized to access this ticket.");
    }

    private static TicketResponseDto MapToDto(Ticket ticket)
    {
        return new TicketResponseDto
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Priority = ticket.Priority,
            Status = ticket.Status,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
            CreatedByUserId = ticket.CreatedByUserId,
            AssignedToUserId = ticket.AssignedToUserId,
            DepartmentId = ticket.DepartmentId,
            DepartmentName = ticket.Department.Name
        };
    }
}