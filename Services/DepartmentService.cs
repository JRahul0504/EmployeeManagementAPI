using EmployeeManagementAPI.Interfaces;
using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.Services;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;

    public DepartmentService(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<IEnumerable<Department>> GetAllDepartmentsAsync()
    {
        return await _departmentRepository.GetAllAsync();
    }

    public async Task<Department?> GetDepartmentByIdAsync(int id)
    {
        ValidateId(id);
        return await _departmentRepository.GetByIdAsync(id);
    }

    public async Task<Department> CreateDepartmentAsync(Department department)
    {
        ArgumentNullException.ThrowIfNull(department);

        await _departmentRepository.AddAsync(department);
        await _departmentRepository.SaveAsync();

        return department;
    }

    public async Task<Department?> UpdateDepartmentAsync(int id, Department department)
    {
        ValidateId(id);

        var existingDepartment = await _departmentRepository.GetByIdAsync(id);

        if (existingDepartment == null)
        {
            return null;
        }

        existingDepartment.DepartmentName = department.DepartmentName;

        await _departmentRepository.UpdateAsync(existingDepartment);
        await _departmentRepository.SaveAsync();

        return existingDepartment;
    }

    public async Task<bool> DeleteDepartmentAsync(int id)
    {
        ValidateId(id);

        var department = await _departmentRepository.GetByIdAsync(id);

        if (department is null)
        {
            return false;
        }

        await _departmentRepository.DeleteAsync(id);
        await _departmentRepository.SaveAsync();

        return true;
    }

    private static void ValidateId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Id must be greater than zero.", nameof(id));
        }
    }
}
