using BusinessObjects;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    public class CompanyDAO : SingletonBase<CompanyDAO>
    {
        private readonly HrmDbContext _context;
        public CompanyDAO()
        {
            _context = new HrmDbContext();
        }

        public async Task<List<Company>> GetCompanies()
        {
            return await _context.Companies.Include(c => c.Employees).ToListAsync();
        }
        public async Task<Company> CreateAsync(Company company)
        {
            await _context.Companies.AddAsync(company);
            await _context.SaveChangesAsync();
            return company;
        }

        public async Task<Company?> UpdateAsync(Company company, int id)
        {
            var existingCompany = await _context.Companies.FindAsync(id);
            if (existingCompany == null || existingCompany.IsDeleted)
            {
                return null;
            }

            // Set the original RowVersion for concurrency check
            _context.Entry(existingCompany).OriginalValues["RowVersion"] = company.RowVersion;

            existingCompany.Name = company.Name;
            existingCompany.Address = company.Address;

            await _context.SaveChangesAsync();
            return existingCompany;
        }

        public async Task<Company?> DeleteAsync(int id)
        {
            var existingCompany = await _context.Companies.FindAsync(id);
            if (existingCompany == null || existingCompany.IsDeleted)
            {
                return null;
            }
            existingCompany.IsDeleted = true;
            await _context.SaveChangesAsync();
            return existingCompany;
        }

        public async Task<Company?> GetByIdAsync(int id)
        {
            var company = await _context.Companies
                .Include(c => c.Employees)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
            return company;
        }
    }
}
