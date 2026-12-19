using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TicketHub.Application.DTOs.Users;
using TicketHub.Application.Interfaces.Services;
using TicketHub.Domain.Constants;

namespace TicketHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = AppRoles.Admin)]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _userService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var result = await _userService.GetByIdAsync(id);

        if (result == null)
            return NotFound(new { message = "User not found." });

        return Ok(result);
    }

    [HttpPut("{id}/department")]
    public async Task<IActionResult> AssignDepartment(
    string id,
    AssignDepartmentDto dto)
    {
        await _userService.AssignDepartmentAsync(id, dto.DepartmentId);

        return NoContent();
    }

    [HttpPut("{id}/role")]
    public async Task<IActionResult> UpdateRole(
    string id,
    UpdateUserRoleDto dto)
    {
        await _userService.UpdateRoleAsync(id, dto.Role);

        return NoContent();
    }
}