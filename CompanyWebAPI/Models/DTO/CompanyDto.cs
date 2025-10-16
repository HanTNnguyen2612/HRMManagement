using System.ComponentModel.DataAnnotations;

namespace CompanyWebAPI.Models.DTO
{
    public class CompanyDto
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "Company name is required.")]
        [StringLength(100, ErrorMessage = "Company name cannot exceed 100 characters.")]
        public string Name { get; set; }

        [StringLength(200)]
        public string Address { get; set; }

        public bool IsDeleted { get; set; } = false;

        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
