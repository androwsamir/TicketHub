using TicketHub.Application.DTOs.Users;
using TicketHub.Application.Interfaces.Repositories;
using TicketHub.Application.Interfaces.Services;
using TicketHub.Domain.Constants;

namespace TicketHub.Infrastructure.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
    {
        return await _userRepository.GetAllAsync();
    }

    public async Task<UserResponseDto?> GetByIdAsync(string id)
    {
        return await _userRepository.GetByIdAsync(id);
    }

    public async Task<int?> GetDepartmentIdAsync(string userId)
    {
        return await _userRepository.GetDepartmentIdAsync(userId);
    }

    public async Task AssignDepartmentAsync(
        string userId,
        int? departmentId)
    {
        if (!await _userRepository.ExistsAsync(userId))
            throw new InvalidOperationException("User not found.");

        var currentRoles = await _userRepository.GetRolesAsync(userId);

        if (!departmentId.HasValue &&
            currentRoles.Contains(AppRoles.Agent))
        {
            throw new InvalidOperationException(
                "An Agent must be assigned to a department.");
        }

        if (departmentId.HasValue &&
            !await _userRepository.DepartmentExistsAsync(departmentId.Value))
        {
            throw new InvalidOperationException("Department not found.");
        }

        await _userRepository.AssignDepartmentAsync(userId, departmentId);
    }

    public async Task UpdateRoleAsync(
        string userId,
        string newRole)
    {
        if (!await _userRepository.ExistsAsync(userId))
            throw new InvalidOperationException("User not found.");

        var currentRoles = await _userRepository.GetRolesAsync(userId);

        if (newRole == AppRoles.Agent)
        {
            var departmentId = await _userRepository.GetDepartmentIdAsync(userId);

            if (!departmentId.HasValue)
            {
                throw new InvalidOperationException(
                    "An employee must be assigned to a department before becoming an Agent.");
            }
        }

        if (currentRoles.Contains(AppRoles.Admin))
        {
            throw new InvalidOperationException(
                "Admin accounts cannot be modified through this operation.");
        }

        await _userRepository.UpdateRoleAsync(userId, newRole);
    }
}