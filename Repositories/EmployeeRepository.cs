using BusinessObjects;
using DataAccessLayer;

namespace Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        public async Task<Employee> CreateAsync(Employee employee)
        {
            return await EmployeeDAO.Instance.CreateAsync(employee);
        }

        public async Task<Employee?> DeleteAsync(int id)
        {
            return await EmployeeDAO.Instance.DeleteAsync(id);
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await EmployeeDAO.Instance.GetByIdAsync(id);
        }

        public async Task<List<Employee>> GetEmployees()
        {
            return await EmployeeDAO.Instance.GetEmployees();
        }

        public async Task<Employee?> UpdateAsync(Employee employee, int id)
        {
            return await EmployeeDAO.Instance.UpdateAsync(employee, id);
        }

        public async Task<Employee?> GetByCompanyAndIdAsync(int companyId, int id)
        {
            return await EmployeeDAO.Instance.GetByCompanyAndIdAsync(companyId, id);
        }

        public async Task<List<Employee>> CreateBulkAsync(List<Employee> employees)
        {
            return await EmployeeDAO.Instance.CreateBulkAsync(employees);
        }
    }
}
