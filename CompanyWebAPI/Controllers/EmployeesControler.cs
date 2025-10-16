using AutoMapper;
using BusinessObjects;
using CompanyWebAPI.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Services;

namespace HRMWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly ICompanyService _companyService;
        private readonly IMapper _mapper;

        public EmployeesController(IEmployeeService employeeService, ICompanyService companyService, IMapper mapper)
        {
            _employeeService = employeeService;
            _companyService = companyService;
            _mapper = mapper;
        }

        // GET /api/employees/{id} và GET /api/staff/{id} – alias cùng resource
        [HttpGet("/api/employees/{id:int}")]
        [HttpGet("/api/staff/{id:int}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            var employeeDto = _mapper.Map<EmployeeDto>(employee);
            return Ok(employeeDto);
        }

        // GET /api/companies/{companyId}/employees/{id} – nested route
        [HttpGet]
        [Route("~/api/companies/{companyId:int}/employees/{id:int}")]
        public async Task<IActionResult> GetEmployeeByCompanyAndId(int companyId, int id)
        {
            // First check if company exists
            var company = await _companyService.GetByIdAsync(companyId);
            if (company == null)
            {
                return NotFound();
            }

            var employee = await _employeeService.GetByCompanyAndIdAsync(companyId, id);
            if (employee == null)
            {
                return NotFound();
            }

            var employeeDto = _mapper.Map<EmployeeDto>(employee);
            return Ok(employeeDto);
        }

        // GET /api/employees/search?name=&minSalary=&page=&pageSize= – tìm kiếm
        [HttpGet]
        [Route("search")]
        public async Task<IActionResult> SearchEmployees([FromQuery] string? name = null, [FromQuery] decimal? minSalary = null, [FromQuery] int page = 1, [FromQuery] int PageSize = 5)
        {
            var all = await _employeeService.GetEmployees();
            if (!string.IsNullOrEmpty(name))
            {
                all = all.Where(e => e.FullName.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (minSalary.HasValue)
            {
                all = all.Where(e => e.Salary >= minSalary.Value).ToList();
            }
            var paged = all.Skip((page - 1) * PageSize).Take(PageSize).ToList();
            var total = all.Count;
            return Ok(new
            {
                TotalItems = total,
                Page = page,
                PageSize = PageSize,
                Items = _mapper.Map<List<EmployeeDto>>(paged)
            });

        }

        // POST /api/employees – tạo mới (complex binding + validation)
        [HttpPost]
        public async Task<IActionResult> CreateEmployee([FromBody] AddEmployeeRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate company exists
            var company = await _companyService.GetByIdAsync(request.CompanyId);
            if (company == null)
            {
                return NotFound();
            }

            try
            {
                var employee = _mapper.Map<Employee>(request);

                var createdEmployee = await _employeeService.CreateAsync(employee);
                var createdEmployeeDto = _mapper.Map<EmployeeDto>(createdEmployee);

                return CreatedAtAction(nameof(GetEmployeeById), new { id = createdEmployee.Id }, createdEmployeeDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST /api/employees/bulk – tạo nhiều (collection binding)
        [HttpPost]
        [Route("bulk")]
        public async Task<IActionResult> CreateEmployeesBulk([FromBody] List<AddEmployeeRequestDto> requests)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (requests == null || !requests.Any())
            {
                return NotFound();
            }

            // Validate all companies exist
            var companyIds = requests.Select(e => e.CompanyId).Distinct().ToList();
            var validationErrors = new List<string>();

            foreach (var companyId in companyIds)
            {
                var company = await _companyService.GetByIdAsync(companyId);
                if (company == null)
                {
                    validationErrors.Add($"Company with ID {companyId} does not exist.");
                }
            }

            if (validationErrors.Any())
            {
                return BadRequest(new { Errors = validationErrors });
            }

            try
            {
                var employees = _mapper.Map<List<Employee>>(requests);

                var createdEmployees = await _employeeService.CreateBulkAsync(employees);
                var createdEmployeeDtos = _mapper.Map<List<EmployeeDto>>(createdEmployees);

                return Ok(new { Message = $"Successfully created {createdEmployees.Count} employees.", Employees = createdEmployeeDtos });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PUT /api/employees/{id} – cập nhật (route id + body DTO)
        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate company exists
            var company = await _companyService.GetByIdAsync(request.CompanyId);
            if (company == null)
            {
                return NotFound();
            }

            try
            {
                var employee = _mapper.Map<Employee>(request);
                employee.Id = id;

                var updatedEmployee = await _employeeService.UpdateAsync(employee, id);

                if (updatedEmployee == null)
                {
                    return NotFound();
                }

                var updatedEmployeeDto = _mapper.Map<EmployeeDto>(updatedEmployee);
                return Ok(updatedEmployeeDto);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict("The record has been modified by another user. Please refresh and try again.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // DELETE /api/employees/{id} – soft delete
        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> DeleteEmployee(int id)
        {
            try
            {
                var deletedEmployee = await _employeeService.DeleteAsync(id);
                if (deletedEmployee == null)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
