using System.ComponentModel.DataAnnotations;

namespace EmployeeManagementAPI.DTOs
{
    public class DepartmentUpdateDto
    {
        [Required]
        public string DepartmentName { get; set; }
            = string.Empty;
    }
}
