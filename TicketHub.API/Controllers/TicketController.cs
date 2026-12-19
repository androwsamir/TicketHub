using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketHub.Application.DTOs.Tickets;
using TicketHub.Application.Interfaces.Services;
using TicketHub.Domain.Constants;

namespace TicketHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TicketController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpPost]
    [Authorize(Roles = $"{AppRoles.Employee},{AppRoles.Admin}")]
    public async Task<IActionResult> Create(CreateTicketDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var result = await _ticketService.CreateAsync(dto, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] TicketQueryDto query)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var roles = User.FindAll(ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        var result = await _ticketService.GetFilteredAsync(
            query,
            userId,
            roles);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var roles = User.FindAll(ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        var ticket = await _ticketService.GetByIdAsync(id);

        if (ticket == null)
            return NotFound(new { message = "Ticket not found." });

        var hasAccess =
            roles.Contains(AppRoles.Admin) ||
            (roles.Contains(AppRoles.Agent) &&
             ticket.AssignedToUserId == userId) ||
            (roles.Contains(AppRoles.Employee) &&
             ticket.CreatedByUserId == userId);

        if (!hasAccess)
            return Forbid();

        return Ok(ticket);
    }

    [HttpPut("{id:int}/assign")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> Assign(
    int id,
    AssignTicketDto dto)
    {
        var adminId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (adminId == null)
            return Unauthorized();

        await _ticketService.AssignAsync(id, dto, adminId);

        return NoContent();
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
    int id,
    UpdateTicketStatusDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var roles = User.FindAll(ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        await _ticketService.UpdateStatusAsync(
            id,
            dto,
            userId,
            roles);

        return NoContent();
    }

    [HttpPost("{id:int}/comments")]
    public async Task<IActionResult> AddComment(
    int id,
    CreateTicketCommentDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var roles = User.FindAll(ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        await _ticketService.AddCommentAsync(
            id,
            dto,
            userId,
            roles);

        return Ok(new { message = "Comment added successfully." });
    }

    [HttpGet("{id:int}/comments")]
    public async Task<IActionResult> GetComments(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
            return Unauthorized();

        var roles = User.FindAll(ClaimTypes.Role)
            .Select(c => c.Value)
            .ToList();

        var comments = await _ticketService.GetCommentsAsync(
            id,
            userId,
            roles);

        return Ok(comments);
    }

    [HttpGet("{id:int}/assignment-history")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> GetAssignmentHistory(int id)
    {
        var history = await _ticketService.GetAssignmentHistoryAsync(id);

        return Ok(history);
    }

    [HttpGet("{id:int}/status-history")]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> GetStatusHistory(int id)
    {
        var history = await _ticketService.GetStatusHistoryAsync(id);

        return Ok(history);
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var roles = User.FindAll(ClaimTypes.Role)
            .Select(claim => claim.Value)
            .ToList();

        var dashboard = await _ticketService.GetDashboardAsync(
            userId,
            roles);

        return Ok(dashboard);
    }
}