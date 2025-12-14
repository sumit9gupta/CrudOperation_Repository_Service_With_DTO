using Employee_DTO_Service_With_Repo.Entites;
using System.Collections;

namespace Employee_DTO_Service_With_Repo.Repositoryes
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        Task<Employee> GetEmployeeById(int id);
        Task<Employee> AddNewEmployee(Employee emp);
        Task<Employee> UpdateEmployee(Employee emp);
        Task<bool> DeleteEmployee(Employee emp);
    }
}
