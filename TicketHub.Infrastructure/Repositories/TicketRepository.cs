using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TicketHub.Application.DTOs.Tickets;
using TicketHub.Application.Interfaces.Repositories;
using TicketHub.Domain.Entities;
using TicketHub.Domain.Enums;
using TicketHub.Infrastructure.Data;
using TicketHub.Infrastructure.Identity;

namespace TicketHub.Infrastructure.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly TicketHubDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public TicketRepository(
    TicketHubDbContext context,
    UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IEnumerable<Ticket>> GetAllAsync()
    {
        return await _context.Tickets
            .Include(t => t.Department)
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> DepartmentExistsAsync(int departmentId)
    {
        return await _context.Departments
            .AnyAsync(d => d.Id == departmentId);
    }

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _context.Tickets
            .Include(t => t.Department)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task AddAsync(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);
    }

    public async Task<IEnumerable<Ticket>> GetByCreatorAsync(string userId)
    {
        return await _context.Tickets
            .Include(t => t.Department)
            .AsNoTracking()
            .Where(t => t.CreatedByUserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Ticket>> GetByDepartmentAsync(int departmentId)
    {
        return await _context.Tickets
            .Include(t => t.Department)
            .AsNoTracking()
            .Where(t => t.DepartmentId == departmentId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> UserIsAgentAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return false;

        return await _userManager.IsInRoleAsync(user, "Agent");
    }

    public async Task<int?> GetUserDepartmentIdAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        return user?.DepartmentId;
    }

    public async Task<bool> AssignTicketAsync(
        int ticketId,
        string assignedToUserId,
        string changedByUserId,
        string? reason)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        if (ticket == null)
            return false;

        var previousAssigneeId = ticket.AssignedToUserId;

        ticket.AssignedToUserId = assignedToUserId;
        ticket.UpdatedAt = DateTime.UtcNow;

        var history = new TicketAssignmentHistory
        {
            TicketId = ticket.Id,
            PreviousAssigneeId = previousAssigneeId,
            NewAssigneeId = assignedToUserId,
            ChangedByUserId = changedByUserId,
            ChangedAt = DateTime.UtcNow,
            Reason = reason?.Trim()
        };

        await _context.TicketAssignmentHistories.AddAsync(history);

        return await SaveChangesAsync();
    }

    public async Task<bool> UpdateStatusAsync(
    int ticketId,
    TicketStatus newStatus,
    string changedByUserId)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId);

        if (ticket == null)
            return false;

        var oldStatus = ticket.Status;

        ticket.Status = newStatus;
        ticket.UpdatedAt = DateTime.UtcNow;

        var history = new TicketStatusHistory
        {
            TicketId = ticket.Id,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedByUserId = changedByUserId,
            ChangedAt = DateTime.UtcNow
        };

        await _context.TicketStatusHistories.AddAsync(history);
        

        return await SaveChangesAsync();
    }

    public async Task AddCommentAsync(TicketComment comment)
    {
        await _context.TicketComments.AddAsync(comment);
        await SaveChangesAsync();
    }

    public async Task<IEnumerable<TicketComment>> GetCommentsAsync(int ticketId)
    {
        return await _context.TicketComments
            .AsNoTracking()
            .Where(c => c.TicketId == ticketId)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<TicketAssignmentHistory>>
    GetAssignmentHistoryAsync(int ticketId)
    {
        return await _context.TicketAssignmentHistories
            .AsNoTracking()
            .Where(h => h.TicketId == ticketId)
            .OrderBy(h => h.ChangedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<TicketStatusHistory>>
    GetStatusHistoryAsync(int ticketId)
    {
        return await _context.TicketStatusHistories
            .AsNoTracking()
            .Where(h => h.TicketId == ticketId)
            .OrderBy(h => h.ChangedAt)
            .ToListAsync();
    }

    public async Task<(IEnumerable<Ticket> Items, int TotalCount)>
    GetFilteredAsync(
        TicketQueryDto query,
        string? createdByUserId,
        int? departmentId,
        string? assignedToUserId)
    {
        var ticketsQuery = _context.Tickets
            .AsNoTracking()
            .Include(t => t.Department)
            .AsQueryable();

        // Security filters
        if (!string.IsNullOrWhiteSpace(createdByUserId))
        {
            ticketsQuery = ticketsQuery.Where(
                t => t.CreatedByUserId == createdByUserId);
        }

        if (departmentId.HasValue)
        {
            ticketsQuery = ticketsQuery.Where(
                t => t.DepartmentId == departmentId.Value);
        }

        if (!string.IsNullOrWhiteSpace(assignedToUserId))
        {
            ticketsQuery = ticketsQuery.Where(
                t => t.AssignedToUserId == assignedToUserId);
        }

        // User-requested filters
        if (query.DepartmentId.HasValue)
        {
            ticketsQuery = ticketsQuery.Where(
                t => t.DepartmentId == query.DepartmentId.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var searchTerm = query.SearchTerm.Trim();

            ticketsQuery = ticketsQuery.Where(t =>
                t.Title.Contains(searchTerm) ||
                t.Description.Contains(searchTerm));
        }

        if (query.Status.HasValue)
        {
            ticketsQuery = ticketsQuery.Where(
                t => t.Status == query.Status.Value);
        }

        if (query.Priority.HasValue)
        {
            ticketsQuery = ticketsQuery.Where(
                t => t.Priority == query.Priority.Value);
        }

        var totalCount = await ticketsQuery.CountAsync();

        var orderedQuery = query.SortBy.Trim().ToLowerInvariant() switch
        {
            "createdat" => query.SortDescending
                ? ticketsQuery.OrderByDescending(t => t.CreatedAt)
                : ticketsQuery.OrderBy(t => t.CreatedAt),

            "priority" => query.SortDescending
                ? ticketsQuery.OrderByDescending(t => t.Priority)
                : ticketsQuery.OrderBy(t => t.Priority),

            "status" => query.SortDescending
                ? ticketsQuery.OrderByDescending(t => t.Status)
                : ticketsQuery.OrderBy(t => t.Status),

            "title" => query.SortDescending
                ? ticketsQuery.OrderByDescending(t => t.Title)
                : ticketsQuery.OrderBy(t => t.Title),

            _ => throw new InvalidOperationException(
                "Invalid sort field. Allowed values: CreatedAt, Priority, Status, Title.")
        };

        var items = await orderedQuery
            .ThenByDescending(t => t.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    public async Task<TicketDashboardDto> GetDashboardAsync(
    string? createdByUserId,
    int? departmentId,
    string? assignedToUserId)
    {
        var ticketsQuery = _context.Tickets
            .AsNoTracking()
            .AsQueryable();

        // Security filters
        if (!string.IsNullOrWhiteSpace(createdByUserId))
        {
            ticketsQuery = ticketsQuery.Where(
                t => t.CreatedByUserId == createdByUserId);
        }

        if (departmentId.HasValue)
        {
            ticketsQuery = ticketsQuery.Where(
                t => t.DepartmentId == departmentId.Value);
        }

        if (!string.IsNullOrWhiteSpace(assignedToUserId))
        {
            ticketsQuery = ticketsQuery.Where(
                t => t.AssignedToUserId == assignedToUserId);
        }

        return await ticketsQuery
            .GroupBy(t => 1)
            .Select(g => new TicketDashboardDto
            {
                TotalTickets = g.Count(),

                OpenTickets = g.Count(
                    t => t.Status == TicketStatus.Open),

                InProgressTickets = g.Count(
                    t => t.Status == TicketStatus.InProgress),

                ResolvedTickets = g.Count(
                    t => t.Status == TicketStatus.Resolved),

                ClosedTickets = g.Count(
                    t => t.Status == TicketStatus.Closed),

                LowPriorityTickets = g.Count(
                    t => t.Priority == TicketPriority.Low),

                MediumPriorityTickets = g.Count(
                    t => t.Priority == TicketPriority.Medium),

                HighPriorityTickets = g.Count(
                    t => t.Priority == TicketPriority.High),

                CriticalPriorityTickets = g.Count(
                    t => t.Priority == TicketPriority.Critical)
            })
            .FirstOrDefaultAsync() ?? new TicketDashboardDto();
    }

    public async Task<bool> SaveChangesAsync()
    {

        return await _context.SaveChangesAsync() > 0;
    }

}