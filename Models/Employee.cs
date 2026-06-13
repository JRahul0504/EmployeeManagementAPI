using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementAPI.Models;

public class Employee
{
    public int Id { get; set; }

    [Required]
    public string? Name { get; set; }

    [Required]
    [EmailAddress]
    public string? Email { get; set; }

    public string? Phone { get; set; }

    [Range(1, 1000000)]
    public decimal Salary { get; set; }

    public int DepartmentId { get; set; }

    public Department? Department { get; set; }

    public string? ProfileImage { get; set; }

    public string? Status { get; set; }

    public DateTime CreatedDate { get; set; }

}
