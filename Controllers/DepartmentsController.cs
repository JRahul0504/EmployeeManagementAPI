using EmployeeManagementAPI.DTOs;
using EmployeeManagementAPI.Interfaces;
using EmployeeManagementAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DepartmentsController : ControllerBase
{
    private readonly IDepartmentService _departmentService;

    public DepartmentsController(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,User")]
    public async Task<ActionResult<IEnumerable<DepartmentResponseDto>>>
    GetAllDepartments()
    {
        var departments =
            await _departmentService.GetAllDepartmentsAsync();

        var result = departments.Select(department =>
            new DepartmentResponseDto
            {
                Id = department.Id,
                DepartmentName = department.DepartmentName!
            });

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,User")]
    public async Task<ActionResult<DepartmentResponseDto>>
     GetDepartmentById(int id)
    {
        var department =
            await _departmentService.GetDepartmentByIdAsync(id);

        if (department is null)
        {
            return NotFound();
        }

        var result = new DepartmentResponseDto
        {
            Id = department.Id,
            DepartmentName = department.DepartmentName!
        };

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Department>>
    CreateDepartment(DepartmentUpdateDto dto)
    {
        var department = new Department
        {
            DepartmentName = dto.DepartmentName
        };

        var createdDepartment =
            await _departmentService
                .CreateDepartmentAsync(department);

        return CreatedAtAction(
            nameof(GetDepartmentById),
            new { id = createdDepartment.Id },
            createdDepartment);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Department>>
     UpdateDepartment(
         int id,
         DepartmentUpdateDto dto)
    {
        var department = new Department
        {
            DepartmentName = dto.DepartmentName
        };

        var updatedDepartment =
            await _departmentService
                .UpdateDepartmentAsync(id, department);

        if (updatedDepartment == null)
        {
            return NotFound();
        }

        return Ok(updatedDepartment);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var deleted = await _departmentService.DeleteDepartmentAsync(id);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
