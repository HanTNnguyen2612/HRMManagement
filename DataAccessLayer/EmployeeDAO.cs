using BusinessObjects;
using Microsoft.EntityFrameworkCore;
namespace DataAccessLayer
{
    public class EmployeeDAO : SingletonBase<EmployeeDAO>
    {
        private readonly HrmDbContext _dbContext;
        public EmployeeDAO()
        {
            _dbContext = new HrmDbContext();
        }

        public async Task<List<Employee>> GetEmployees()
        {
            return await _dbContext.Employees.Include(e => e.Company).ToListAsync();
        }

        public async Task<Employee> CreateAsync(Employee employee)
        {
            await _dbContext.Employees.AddAsync(employee);
            await _dbContext.SaveChangesAsync();
            return employee;
        }

        public async Task<Employee?> UpdateAsync(Employee employee, int id)
        {
            var existingEmployee = await _dbContext.Employees.FindAsync(id);
            if (existingEmployee == null || existingEmployee.IsDeleted)
            {
                return null;
            }

            // Set the original RowVersion for concurrency check
            _dbContext.Entry(existingEmployee).OriginalValues["RowVersion"] = employee.RowVersion;

            existingEmployee.FullName = employee.FullName;
            existingEmployee.Email = employee.Email;
            existingEmployee.Salary = employee.Salary;
            existingEmployee.CompanyId = employee.CompanyId;

            await _dbContext.SaveChangesAsync();
            return existingEmployee;
        }

        public async Task<Employee?> DeleteAsync(int id)
        {
            var existingEmployee = await _dbContext.Employees.FindAsync(id);
            if (existingEmployee == null || existingEmployee.IsDeleted)
            {
                return null;
            }
            existingEmployee.IsDeleted = true;
            await _dbContext.SaveChangesAsync();
            return existingEmployee;
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            var employee = await _dbContext.Employees
                .Include(e => e.Company)
                .FirstOrDefaultAsync(e => e.Id == id && !e.IsDeleted);
            return employee;
        }

        public async Task<Employee?> GetByCompanyAndIdAsync(int companyId, int id)
        {
            var employee = await _dbContext.Employees
                .Include(e => e.Company)
                .FirstOrDefaultAsync(e => e.Id == id && e.CompanyId == companyId && !e.IsDeleted);
            return employee;
        }

        public async Task<List<Employee>> CreateBulkAsync(List<Employee> employees)
        {
            await _dbContext.Employees.AddRangeAsync(employees);
            await _dbContext.SaveChangesAsync();
            return employees;
        }
    }
}
