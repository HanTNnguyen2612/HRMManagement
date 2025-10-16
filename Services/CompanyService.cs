using BusinessObjects;
using Repositories;

namespace Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _companyRepository;

        public CompanyService(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }
        public async Task<Company> CreateAsync(Company company)
        {
            return await _companyRepository.CreateAsync(company);
        }

        public async Task<Company?> DeleteAsync(int id)
        {
            return await _companyRepository.DeleteAsync(id);
        }

        public async Task<Company?> GetByIdAsync(int id)
        {
            return await _companyRepository.GetByIdAsync(id);
        }

        public async Task<List<Company>> GetCompanies()
        {
            return await _companyRepository.GetCompanies();
        }

        public Task<Company?> UpdateAsync(Company company, int id)
        {
            return _companyRepository.UpdateAsync(company, id);
        }
    }
}
