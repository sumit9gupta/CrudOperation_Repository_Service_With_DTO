using Employee_DTO_Service_With_Repo.DTOs;
using Employee_DTO_Service_With_Repo.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Employee_DTO_Service_With_Repo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }
        [HttpGet("AllEmp")]
        public async Task<IActionResult> GetAllEmp()
        {
            var emps = await _service.GetAllEmployeesAsync();
            return Ok(emps);
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetByIdEmp(int id)
        {
            var emp = await _service.GetEmployeeById(id);
            if (emp != null)
            {
                return Ok(emp);
            }
            return NotFound($"Employee with id {id} not found");
        }
        [HttpPost("Add")]
        public async Task<IActionResult> AddEmp(CreateEmployeeDTO dto)
        {
            await _service.AddNewEmployee(dto);

            return Ok($"Employee added successfully{dto}");

        }
        [HttpPut("Update/{id}")]
        public async Task<IActionResult> UpdateEmp(int id,UpdateEmployeeDTO dto)
        { 
            var updatedEmp = await _service.UpdateEmployee(id, dto);
            if (updatedEmp != null)
            {
                return Ok(updatedEmp);
            }
            return NotFound($"Employee with id {id} not found");
        }
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> DeleteEmp(int id)
        {
            await _service.DeleteEmployeeById(id);
            return Ok($"Employee with id {id} deleted successfully");
        }

    }
}
