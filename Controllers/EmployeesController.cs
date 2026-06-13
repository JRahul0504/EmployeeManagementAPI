using EmployeeManagementAPI.DTOs;
using EmployeeManagementAPI.Interfaces;
using EmployeeManagementAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    public EmployeesController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,User")]
    public async Task<ActionResult<IEnumerable<EmployeeResponseDto>>>
        GetAllEmployees()
    {
        var employees =
            await _employeeService.GetAllEmployeesAsync();

        var result = employees.Select(employee =>
            new EmployeeResponseDto
            {
                Id = employee.Id,
                Name = employee.Name ?? string.Empty,
                Email = employee.Email ?? string.Empty,
                Phone = employee.Phone ?? string.Empty,
                Salary = employee.Salary,
                DepartmentId = employee.DepartmentId,

                DepartmentName =
                    employee.Department?.DepartmentName
                    ?? string.Empty,

                ProfileImage = employee.ProfileImage,
                Status = employee.Status,
                CreatedDate = employee.CreatedDate
            });

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,User")]
    public async Task<ActionResult<EmployeeResponseDto>>
     GetEmployeeById(int id)
    {
        var employee =
            await _employeeService.GetEmployeeByIdAsync(id);

        if (employee is null)
        {
            return NotFound();
        }

        var result = new EmployeeResponseDto
        {
            Id = employee.Id,
            Name = employee.Name ?? string.Empty,
            Email = employee.Email ?? string.Empty,
            Phone = employee.Phone ?? string.Empty,
            Salary = employee.Salary,
            DepartmentId = employee.DepartmentId,

            DepartmentName =
                employee.Department?.DepartmentName
                ?? string.Empty,

            ProfileImage = employee.ProfileImage,
            Status = employee.Status,
            CreatedDate = employee.CreatedDate
        };

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Employee>> CreateEmployee(
     EmployeeCreateDto dto)
    {
        var employee = new Employee
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            Salary = dto.Salary,
            DepartmentId = dto.DepartmentId,
            ProfileImage = dto.ProfileImage,
            Status = dto.Status,
            CreatedDate = DateTime.UtcNow
        };

        var createdEmployee =
            await _employeeService.CreateEmployeeAsync(employee);

        return CreatedAtAction(
            nameof(GetEmployeeById),
            new { id = createdEmployee.Id },
            createdEmployee);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Employee>> UpdateEmployee(int id, EmployeeUpdateDto dto)
    {
        var employee = new Employee
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            Salary = dto.Salary,
            DepartmentId = dto.DepartmentId,
            ProfileImage = dto.ProfileImage,
            Status = dto.Status
        };

        var updatedEmployee =
            await _employeeService.UpdateEmployeeAsync(id, employee);

        if (updatedEmployee == null)
        {
            return NotFound();
        }

        return Ok(updatedEmployee);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var deleted = await _employeeService.DeleteEmployeeAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
