using System.ComponentModel.DataAnnotations;

namespace CompanyWebAPI.Models.DTO
{
    public class EmployeeSearchDto
    {
        public string? Name { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Minimum salary must be a positive number.")]
        public decimal? MinSalary { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Page must be greater than 0.")]
        public int Page { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100.")]
        public int PageSize { get; set; } = 10;
    }
} 