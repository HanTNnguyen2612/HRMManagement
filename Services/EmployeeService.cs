using BusinessObjects;
using Repositories;

namespace Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }
        public async Task<Employee> CreateAsync(Employee employee)
        {
            return await _repository.CreateAsync(employee);
        }

        public async Task<Employee?> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<List<Employee>> GetEmployees()
        {
            return await _repository.GetEmployees();
        }

        public async Task<Employee?> UpdateAsync(Employee employee, int id)
        {
            return await _repository.UpdateAsync(employee, id);
        }
        public async Task<Employee?> GetByCompanyAndIdAsync(int companyId, int id)
        {
            return await _repository.GetByCompanyAndIdAsync(companyId, id);
        }

        public async Task<List<Employee>> CreateBulkAsync(List<Employee> employees)
        {
            return await _repository.CreateBulkAsync(employees);
        }
    }
}
