using TicketHub.Domain.Entities;

namespace TicketHub.Application.Interfaces.Repositories;

public interface IDepartmentRepository
{
    Task<IEnumerable<Department>> GetAllAsync();

    Task<Department?> GetByIdAsync(int id);

    Task<bool> ExistsByNameAsync(string name);

    Task<bool> HasEmployeesAsync(int departmentId);

    Task<bool> HasTicketsAsync(int departmentId);

    Task AddAsync(Department department);

    void Delete(Department department);

    Task<bool> SaveChangesAsync();
}