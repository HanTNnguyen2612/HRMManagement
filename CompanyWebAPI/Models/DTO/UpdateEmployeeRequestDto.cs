using System.ComponentModel.DataAnnotations;

namespace CompanyWebAPI.Models.DTO
{
    public class UpdateEmployeeRequestDto
    {
        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; }

        [Range(1000, 10000, ErrorMessage = "Salary must be between 1000 and 10000.")]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Company ID is required.")]
        public int CompanyId { get; set; }

        [Required(ErrorMessage = "RowVersion is required for updates.")]
        public byte[] RowVersion { get; set; }
    }
}
