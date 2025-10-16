using BusinessObjects;

namespace Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetEmployees();
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee> CreateAsync(Employee employee);
        Task<Employee?> UpdateAsync(Employee employee, int id);
        Task<Employee?> DeleteAsync(int id);
        Task<Employee?> GetByCompanyAndIdAsync(int companyId, int id);
        Task<List<Employee>> CreateBulkAsync(List<Employee> employees);
    }
}
