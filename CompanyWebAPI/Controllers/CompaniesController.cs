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
    public class CompaniesController : ControllerBase
    {
        private readonly ICompanyService _service;
        private readonly IMapper _mapper;

        public CompaniesController(ICompanyService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        // GET /api/companies?page=&pageSize=&name= – (paging/filter)
        [HttpGet]
        public async Task<IActionResult> GetCompanies([FromQuery] int page = 1, [FromQuery] int pageSize = 5, [FromQuery] string? name = null)
        {
            var all = await _service.GetCompanies();

            if (!string.IsNullOrEmpty(name))
            {
                all = all.Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            var paged = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            var total = all.Count;

            return Ok(new
            {
                TotalItems = total,
                Page = page,
                PageSize = pageSize,
                Items = _mapper.Map<List<CompanyDto>>(paged)
            });
        }

        // GET /api/companies/{id} – chi tiết
        [HttpGet]
        [Route("{id:int}")]
        public async Task<IActionResult> GetCompanyById(int id)
        {
            var company = await _service.GetByIdAsync(id);
            if (company == null)
            {
                return NotFound();
            }
            var companyDto = _mapper.Map<CompanyDto>(company);
            return Ok(companyDto);
        }

        // POST /api/companies – tạo
        [HttpPost]
        public async Task<IActionResult> CreateCompany([FromBody] AddCompanyRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var company = _mapper.Map<Company>(request);

                var createdCompany = await _service.CreateAsync(company);
                var createdCompanyDto = _mapper.Map<CompanyDto>(createdCompany);

                return CreatedAtAction(nameof(GetCompanyById), new { id = createdCompany.Id }, createdCompanyDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // PUT /api/companies/{id} – cập nhật (bắt buộc gửi RowVersion)
        [HttpPut]
        [Route("{id:int}")]
        public async Task<IActionResult> UpdateCompany(int id, [FromBody] UpdateCompanyRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var company = _mapper.Map<Company>(request);

                company.Id = id; // Set the ID from route parameter

                var updatedCompany = await _service.UpdateAsync(company, id);

                if (updatedCompany == null)
                {
                    return NotFound();
                }
                var updatedCompanyDto = _mapper.Map<CompanyDto>(updatedCompany);
                return Ok(updatedCompanyDto);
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

        // DELETE /api/companies/{id} – soft delete
        [HttpDelete]
        [Route("{id:int}")]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            try
            {
                var deletedCompany = await _service.DeleteAsync(id);
                if (deletedCompany == null)
                {
                    return NotFound($"Company with ID {id} not found.");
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
