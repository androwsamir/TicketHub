using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TicketHub.Application.DTOs.Users;
using TicketHub.Application.Interfaces.Repositories;
using TicketHub.Infrastructure.Data;
using TicketHub.Infrastructure.Identity;

namespace TicketHub.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly TicketHubDbContext _context;

    public UserRepository(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        TicketHubDbContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
    {
        var users = await _userManager.Users
            .AsNoTracking()
            .OrderBy(u => u.FullName)
            .ToListAsync();

        var result = new List<UserResponseDto>();

        foreach (var user in users)
        {
            result.Add(await MapToDtoAsync(user));
        }

        return result;
    }

    public async Task<UserResponseDto?> GetByIdAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        return user == null ? null : await MapToDtoAsync(user);
    }

    public async Task<bool> ExistsAsync(string userId)
    {
        return await _userManager.Users
            .AnyAsync(u => u.Id == userId);
    }

    public async Task<bool> DepartmentExistsAsync(int departmentId)
    {
        return await _context.Departments
            .AnyAsync(d => d.Id == departmentId);
    }

    public async Task<bool> AssignDepartmentAsync(
        string userId,
        int? departmentId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return false;

        user.DepartmentId = departmentId;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ",
                result.Errors.Select(e => e.Description));

            throw new InvalidOperationException(errors);
        }

        return true;
    }

    public async Task<IList<string>> GetRolesAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return new List<string>();

        return await _userManager.GetRolesAsync(user);
    }

    public async Task<bool> UpdateRoleAsync(
        string userId,
        string newRole)
    {
        var user = await _userManager.FindByIdAsync(userId);

        if (user == null)
            return false;

        if (!await _roleManager.RoleExistsAsync(newRole))
            throw new InvalidOperationException("Role does not exist.");

        var currentRoles = await _userManager.GetRolesAsync(user);

        var removeResult = await _userManager.RemoveFromRolesAsync(
            user,
            currentRoles);

        if (!removeResult.Succeeded)
            throw new InvalidOperationException(
                "Failed to remove the user's current roles.");

        var addResult = await _userManager.AddToRoleAsync(user, newRole);

        if (!addResult.Succeeded)
            throw new InvalidOperationException(
                "Failed to assign the new role.");

        return true;
    }

    public async Task<int?> GetDepartmentIdAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);

        return user?.DepartmentId;
    }

    public async Task<Dictionary<string, string>> GetUserNamesAsync(
    IEnumerable<string> userIds)
    {
        var ids = userIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct()
            .ToList();

        return await _userManager.Users
            .Where(user => ids.Contains(user.Id))
            .ToDictionaryAsync(
                user => user.Id,
                user => user.FullName);
    }

    private async Task<UserResponseDto> MapToDtoAsync(
        ApplicationUser user)
    {
        var departmentName = user.DepartmentId == null
            ? null
            : await _context.Departments
                .Where(d => d.Id == user.DepartmentId)
                .Select(d => d.Name)
                .FirstOrDefaultAsync();

        var roles = await _userManager.GetRolesAsync(user);

        return new UserResponseDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            DepartmentId = user.DepartmentId,
            DepartmentName = departmentName,
            Roles = roles
        };
    }
}