using AutoMapper;
using Employee_DTO_Service_With_Repo.DTOs;
using Employee_DTO_Service_With_Repo.Entites;

namespace Employee_DTO_Service_With_Repo.DTOsProfiles
{
    public class EmployeesProfiles:Profile
    {
        public EmployeesProfiles() 
        {
            CreateMap<Employee, ReadEmployeeDTO>();
            CreateMap<CreateEmployeeDTO, Employee>();
            CreateMap<UpdateEmployeeDTO, Employee>();
        }
    }
}
