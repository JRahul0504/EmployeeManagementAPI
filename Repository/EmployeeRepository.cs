using EmployeeManagementAPI.Data;
using EmployeeManagementAPI.Interfaces;
using EmployeeManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementAPI.Repository;

public class EmployeeRepository
    : GenericRepository<Employee>,
      IEmployeeRepository
{
    public EmployeeRepository(
        ApplicationDbContext context)
        : base(context)
    {
    }

    public override async Task<IEnumerable<Employee>>
        GetAllAsync()
    {
        return await DbSet
            .Include(employee => employee.Department)
            .ToListAsync();
    }

    public override async Task<Employee?>
        GetByIdAsync(int id)
    {
        return await DbSet
            .Include(employee => employee.Department)
            .FirstOrDefaultAsync(employee => employee.Id == id);
    }
}