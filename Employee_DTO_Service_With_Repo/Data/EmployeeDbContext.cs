using Microsoft.EntityFrameworkCore;
using Employee_DTO_Service_With_Repo.Entites;

namespace Employee_DTO_Service_With_Repo.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {

        }
        public DbSet<Employee> Employees { get; set; }
        }
}
