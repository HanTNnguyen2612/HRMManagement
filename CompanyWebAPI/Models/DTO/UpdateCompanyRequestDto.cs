using System.ComponentModel.DataAnnotations;

namespace CompanyWebAPI.Models.DTO
{
    public class UpdateCompanyRequestDto
    {
        [Required(ErrorMessage = "Company name is required.")]
        [StringLength(100, ErrorMessage = "Company name cannot exceed 100 characters.")]
        public string Name { get; set; }

        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters.")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "RowVersion is required for updates.")]
        public byte[] RowVersion { get; set; }
    }
}
