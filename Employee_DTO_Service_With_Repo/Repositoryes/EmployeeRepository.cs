using Employee_DTO_Service_With_Repo.Data;
using Employee_DTO_Service_With_Repo.Entites;
using Microsoft.EntityFrameworkCore;

namespace Employee_DTO_Service_With_Repo.Repositoryes
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly EmployeeDbContext _context;
        public EmployeeRepository(EmployeeDbContext context)
        {
            _context = context;
        }
        public async Task<Employee> AddNewEmployee(Employee emp)
        {
            _context.Employees.Add(emp);
            await _context.SaveChangesAsync();
            return emp;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
           return await _context.Employees.ToListAsync();

        }

        public async Task<Employee> GetEmployeeById(int id)
        {
           var emp= await _context.Employees.FindAsync(id);
            return emp;
        }

        public async Task<Employee> UpdateEmployee(Employee emp)
        {
            _context.Employees.Update(emp);
           await _context.SaveChangesAsync();
            return emp;
        }
        public async Task<bool> DeleteEmployee(Employee emp)
        {
              _context.Employees.Remove(emp);
             return  await _context.SaveChangesAsync()>0;
           // return true;
        }
    }
}
