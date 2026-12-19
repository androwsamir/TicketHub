using TicketHub.Application.DTOs.Departments;
using TicketHub.Application.Interfaces.Repositories;
using TicketHub.Application.Interfaces.Services;
using TicketHub.Domain.Entities;

namespace TicketHub.Infrastructure.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;

    public DepartmentService(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<DepartmentResponseDto> CreateAsync(
        CreateDepartmentDto dto)
    {
        var name = dto.Name.Trim();

        if (await _departmentRepository.ExistsByNameAsync(name))
            throw new InvalidOperationException(
                "A department with this name already exists.");

        var department = new Department
        {
            Name = name,
            Description = dto.Description?.Trim()
        };

        await _departmentRepository.AddAsync(department);
        await _departmentRepository.SaveChangesAsync();

        return MapToDto(department);
    }

    public async Task<IEnumerable<DepartmentResponseDto>> GetAllAsync()
    {
        var departments = await _departmentRepository.GetAllAsync();

        return departments.Select(MapToDto);
    }

    public async Task<DepartmentResponseDto?> GetByIdAsync(int id)
    {
        var department = await _departmentRepository.GetByIdAsync(id);

        return department == null ? null : MapToDto(department);
    }

    public async Task<DepartmentResponseDto?> UpdateAsync(
        int id,
        UpdateDepartmentDto dto)
    {
        var department = await _departmentRepository.GetByIdAsync(id);

        if (department == null)
            return null;

        var name = dto.Name.Trim();

        if (await _departmentRepository.ExistsByNameAsync(name) &&
            !string.Equals(department.Name, name,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "A department with this name already exists.");
        }

        department.Name = name;
        department.Description = dto.Description?.Trim();

        await _departmentRepository.SaveChangesAsync();

        return MapToDto(department);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var department = await _departmentRepository.GetByIdAsync(id);

        if (department == null)
            return false;

        if (await _departmentRepository.HasEmployeesAsync(id))
            throw new InvalidOperationException(
                "Cannot delete a department that has employees.");

        if (await _departmentRepository.HasTicketsAsync(id))
            throw new InvalidOperationException(
                "Cannot delete a department that has tickets.");

        _departmentRepository.Delete(department);

        await _departmentRepository.SaveChangesAsync();

        return true;
    }

    private static DepartmentResponseDto MapToDto(Department department)
    {
        return new DepartmentResponseDto
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description
        };
    }
}