using TicketHub.Application.DTOs.Departments;

namespace TicketHub.Application.Interfaces.Services;

public interface IDepartmentService
{
    Task<IEnumerable<DepartmentResponseDto>> GetAllAsync();

    Task<DepartmentResponseDto?> GetByIdAsync(int id);

    Task<DepartmentResponseDto> CreateAsync(CreateDepartmentDto dto);

    Task<DepartmentResponseDto?> UpdateAsync(
        int id,
        UpdateDepartmentDto dto);

    Task<bool> DeleteAsync(int id);
}