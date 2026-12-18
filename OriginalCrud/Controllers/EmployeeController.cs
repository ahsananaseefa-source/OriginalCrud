using Microsoft.AspNetCore.Mvc;
using OriginalCrud.Interfaces;
using OriginalCrud.Models;


namespace OriginalCrud.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeServices _employeeServices;

        public EmployeeController(IEmployeeServices employeeServices)
        {
            _employeeServices = employeeServices;
        }

        [HttpGet]
        public IActionResult GetEmployee()
        {
            var employees = _employeeServices.GetAllEmployees();
            return Ok(employees);
        }
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            var employee = _employeeServices.GetEmployeeById(id);

            if (employee == null)
                return NotFound("Employee not found");

            return Ok(employee);
        }
        [HttpPost]
        public IActionResult PostEmployees(Employee employee)
        {
            var newEmployee = _employeeServices.AddEmployee(employee);
            return Ok(newEmployee);
        }
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, Employee employee)
        {
            var updatedEmployee = _employeeServices.UpdateEmployee(id, employee);
            if (updatedEmployee == null)
                return NotFound("Employee not found");
            return Ok(updatedEmployee);
        }

        [HttpPatch("{id}")]
        public IActionResult PatchEmployee(int id, UpdateEmployeeDto employee)
        {
            var updatedEmployee = _employeeServices.PatchEmployee(id, employee);

            if (updatedEmployee == null)
                return NotFound("Employee not found");

            return Ok(updatedEmployee);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            bool result = _employeeServices.DeleteEmployee(id);

            if (!result)
                return NotFound("Employee not found");

            return NoContent();
        }
    }

}
