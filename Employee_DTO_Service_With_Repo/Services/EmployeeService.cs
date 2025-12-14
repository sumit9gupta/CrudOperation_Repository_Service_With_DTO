using AutoMapper;
using Employee_DTO_Service_With_Repo.DTOs;
using Employee_DTO_Service_With_Repo.Entites;
using Employee_DTO_Service_With_Repo.Repositoryes;

namespace Employee_DTO_Service_With_Repo.Services
{
    public class EmployeeService: IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        private readonly IMapper _mapper;
        public EmployeeService(IEmployeeRepository repo,IMapper mapper )
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task<ReadEmployeeDTO> AddNewEmployee(CreateEmployeeDTO dto)
        {
            
            if(dto.Age<18)
                throw new Exception("Employee age must be greater than 18");
            var emp = _mapper.Map<Employee>(dto);
            emp.IsActive = true;

            var addedEmp = await _repo.AddNewEmployee(emp);
            return  _mapper.Map<ReadEmployeeDTO>(addedEmp);

        }

        public Task DeleteEmployeeById(int id)
        {
            if (id <= 0)
            {
                return null;
                
            }
           var emp= _repo.GetEmployeeById(id);
            if(emp!=null)
            {
                return emp;
            }
            return null;

        }

        public async Task<IEnumerable<ReadEmployeeDTO>> GetAllEmployeesAsync()
        {
           var searchRepository= await _repo.GetAllEmployeesAsync();
             var emps= _mapper.Map<IEnumerable<ReadEmployeeDTO>>(searchRepository);
            if (searchRepository != null)
            {
                return emps;
            }
            return null;
            
            
              

        }

        public async Task<ReadEmployeeDTO> GetEmployeeById(int id)
        {
            var Searchemp= await _repo.GetEmployeeById(id);
            if(Searchemp != null)
            {
                var emp = _mapper.Map<ReadEmployeeDTO>(Searchemp);
                return emp;
            }
            return null;    

        }

        public async Task<ReadEmployeeDTO> UpdateEmployee(int id,UpdateEmployeeDTO dto)
        {
            if(id<=0)
            {
                return null;
               
            }
            var emp=await _repo.GetEmployeeById(id);  //use await in side the method
            if(emp==null) { return null;}
            _mapper.Map(dto,emp);   //converting dto to emp
            var updateEmp = await _repo.UpdateEmployee(emp);
            return  _mapper.Map<ReadEmployeeDTO>(updateEmp);
        }
    }
}
