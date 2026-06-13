using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementAPI.DTOs
{
    public class EmployeeUpdateDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string? Phone { get; set; }

        [Range(1, 1000000)]
        public decimal Salary { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        public string? ProfileImage { get; set; }

        public string? Status { get; set; }

    }
}
