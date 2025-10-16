using BusinessObjects;

namespace Repositories
{
    public interface ICompanyRepository
    {
        Task<List<Company>> GetCompanies();
        Task<Company> CreateAsync(Company company);
        Task<Company?> UpdateAsync(Company company, int id);
        Task<Company?> DeleteAsync(int id);
        Task<Company?> GetByIdAsync(int id);
    }
}
