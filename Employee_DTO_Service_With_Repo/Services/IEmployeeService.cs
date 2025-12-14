using Employee_DTO_Service_With_Repo.DTOs;
using Employee_DTO_Service_With_Repo.Entites;

namespace Employee_DTO_Service_With_Repo.Services
{
    public interface IEmployeeService
    {
        Task<IEnumerable<ReadEmployeeDTO>> GetAllEmployeesAsync();
        Task<ReadEmployeeDTO> GetEmployeeById(int id);
        Task<ReadEmployeeDTO> AddNewEmployee(CreateEmployeeDTO emp);
        Task<ReadEmployeeDTO> UpdateEmployee(int id,UpdateEmployeeDTO emp);
        Task DeleteEmployeeById(int id);
    }
}
