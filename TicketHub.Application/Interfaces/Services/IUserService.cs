using TicketHub.Application.DTOs.Users;

namespace TicketHub.Application.Interfaces.Services;

public interface IUserService
{
    Task<IEnumerable<UserResponseDto>> GetAllAsync();

    Task<UserResponseDto?> GetByIdAsync(string id);

    Task<int?> GetDepartmentIdAsync(string userId);

    Task AssignDepartmentAsync(
        string userId,
        int? departmentId);

    Task UpdateRoleAsync(
        string userId,
        string newRole);
}