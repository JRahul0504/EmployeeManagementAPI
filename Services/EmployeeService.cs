using EmployeeManagementAPI.Interfaces;
using EmployeeManagementAPI.Models;

namespace EmployeeManagementAPI.Services;

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;

    public EmployeeService(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
    {
        return await _employeeRepository.GetAllAsync();
    }

    public async Task<Employee?> GetEmployeeByIdAsync(int id)
    {
        ValidateId(id);
        return await _employeeRepository.GetByIdAsync(id);
    }

    public async Task<Employee> CreateEmployeeAsync(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);

        await _employeeRepository.AddAsync(employee);
        await _employeeRepository.SaveAsync();

        return employee;
    }

    public async Task<Employee?> UpdateEmployeeAsync(int id, Employee employee)
    {
        ValidateId(id);
        ArgumentNullException.ThrowIfNull(employee);

        var existingEmployee = await _employeeRepository.GetByIdAsync(id);

        if (existingEmployee is null)
        {
            return null;
        }

        existingEmployee.Name = employee.Name;
        existingEmployee.Email = employee.Email;
        existingEmployee.Phone = employee.Phone;
        existingEmployee.Salary = employee.Salary;
        existingEmployee.DepartmentId = employee.DepartmentId;
        existingEmployee.ProfileImage = employee.ProfileImage;
        existingEmployee.Status = employee.Status;

        await _employeeRepository.UpdateAsync(existingEmployee);
        await _employeeRepository.SaveAsync();

        return existingEmployee;
    }

    public async Task<bool> DeleteEmployeeAsync(int id)
    {
        ValidateId(id);

        var employee = await _employeeRepository.GetByIdAsync(id);

        if (employee is null)
        {
            return false;
        }

        await _employeeRepository.DeleteAsync(id);
        await _employeeRepository.SaveAsync();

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
