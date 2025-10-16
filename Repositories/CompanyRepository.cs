using BusinessObjects;
using DataAccessLayer;


namespace Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        public async Task<Company> CreateAsync(Company company)
        {
            return await CompanyDAO.Instance.CreateAsync(company);
        }

        public async Task<Company?> DeleteAsync(int id)
        {
            return await CompanyDAO.Instance.DeleteAsync(id);
        }

        public async Task<Company?> GetByIdAsync(int id)
        {
            return await CompanyDAO.Instance.GetByIdAsync(id);
        }

        public async Task<List<Company>> GetCompanies()
        {
            return await CompanyDAO.Instance.GetCompanies();
        }

        public async Task<Company?> UpdateAsync(Company company, int id)
        {
            return await CompanyDAO.Instance.UpdateAsync(company, id);
        }

    }
}
