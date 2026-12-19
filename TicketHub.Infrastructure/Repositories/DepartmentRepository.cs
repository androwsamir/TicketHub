using Microsoft.EntityFrameworkCore;
using TicketHub.Application.Interfaces.Repositories;
using TicketHub.Domain.Entities;
using TicketHub.Infrastructure.Data;

namespace TicketHub.Infrastructure.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly TicketHubDbContext _context;

    public DepartmentRepository(TicketHubDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Department>> GetAllAsync()
    {
        return await _context.Departments
            .AsNoTracking()
            .OrderBy(d => d.Name)
            .ToListAsync();
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        return await _context.Departments
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task<bool> ExistsByNameAsync(string name)
    {
        return await _context.Departments
            .AnyAsync(d => d.Name == name.Trim());
    }

    public async Task<bool> HasEmployeesAsync(int departmentId)
    {
        return await _context.Users
            .AnyAsync(u => u.DepartmentId == departmentId);
    }

    public async Task<bool> HasTicketsAsync(int departmentId)
    {
        return await _context.Tickets
            .AnyAsync(t => t.DepartmentId == departmentId);
    }

    public async Task AddAsync(Department department)
    {
        await _context.Departments.AddAsync(department);
    }

    public void Delete(Department department)
    {
        _context.Departments.Remove(department);
    }

    public async Task<bool> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync() > 0;
    }
}