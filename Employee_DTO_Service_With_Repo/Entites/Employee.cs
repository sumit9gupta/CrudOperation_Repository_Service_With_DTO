using System.ComponentModel.DataAnnotations;

namespace Employee_DTO_Service_With_Repo.Entites
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }
        public string? EmpName { get; set; }
        public int Age { get; set; }
        public double Salary { get; set; }
        public bool IsActive { get; set; }
    }
}
