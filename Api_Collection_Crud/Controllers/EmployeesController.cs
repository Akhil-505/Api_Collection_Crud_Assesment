using Api_Collection_Crud.Models;
using Api_Collection_Crud.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_Collection_Crud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        public IEmployeeRepo _MyRepo;
        public EmployeesController(IEmployeeRepo myRepo)
        {
            _MyRepo = myRepo;
        }
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            return Ok(_MyRepo.GetAllEmployees());
        }
        [HttpGet("empid")]
        public IActionResult GetEmployeeById([FromQuery] int id)
        {
            if (!_MyRepo.IsExists(id))
            {
                return BadRequest();
            }
            return Ok(_MyRepo.GetEmployeeById(id));
        }
        [HttpGet("{Department}")]
        public IActionResult GetEmployeeByDepartment([FromRoute] string Department)
        {
            return Ok(_MyRepo.GetEmployeeByDepartment(Department));
        }
        [HttpPost]
        public IActionResult AddEmployee([FromBody] Employee employee)
        {
            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.Id }, employee);
        }
        [HttpPut]
        public IActionResult UpdateEmployee([FromBody] Employee employee)
        {
            if (_MyRepo.IsExists(employee.Id))
            {
                _MyRepo.UpdateEmployee(employee);
                return Ok();
                
            }
            return BadRequest();

        }
        [HttpPatch]
        public IActionResult UpdateEmployeeEmail([FromBody] Employee employee) {
            if (!_MyRepo.IsExists(employee.Id))
            {
                return BadRequest();
            }
            _MyRepo.UpdateEmployeeEmail(employee);
            return Ok(_MyRepo.GetEmployeeById(employee.Id));
        }
        [HttpDelete]
        public IActionResult DeleteEmployee([FromQuery] int id)
        {
            if (!_MyRepo.IsExists(id))
            {
                return BadRequest();
            }
            _MyRepo.DeleteEmployee(id);
            return Ok();
        }
        [HttpHead]
        public IActionResult TotalEmployees()
        {
            List<Employee> employees=(List<Employee>)_MyRepo.GetAllEmployees();
            Response.Headers.Append("Total Number of Employees",employees.Count.ToString());
            return Ok();
        }
        [HttpOptions]
        public IActionResult Methods()
        {
            Response.Headers.Append("Allow", "Get Put Patch Delete Head Options Post");
            return Ok();
        }
    }
}
