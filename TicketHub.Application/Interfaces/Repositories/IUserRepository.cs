using TicketHub.Application.DTOs.Users;

namespace TicketHub.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<IEnumerable<UserResponseDto>> GetAllAsync();

    Task<UserResponseDto?> GetByIdAsync(string id);

    Task<bool> ExistsAsync(string userId);

    Task<bool> DepartmentExistsAsync(int departmentId);

    Task<bool> AssignDepartmentAsync(
        string userId,
        int? departmentId);

    Task<IList<string>> GetRolesAsync(string userId);

    Task<bool> UpdateRoleAsync(
        string userId,
        string newRole);

    Task<int?> GetDepartmentIdAsync(string userId);

    Task<Dictionary<string, string>> GetUserNamesAsync(
    IEnumerable<string> userIds);
}