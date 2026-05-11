using DataBase_Project_1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Project.Domain.Entities;

namespace DataBase_Project_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        // Dependency Injection ke zariye EmployeeService ko inject karna
        private readonly IEmployeeService _service;
        public EmployeeController(IEmployeeService service)
        {
            _service = service;
        }

        [HttpPost("AddEmployee")]
        // Ye method ek naya employee add karta hai. Employee object ko request body se receive karta hai aur service ke CreateEmployee method ko call karta hai.
        public IActionResult AddEmployee(Employee employee) 
        {
            _service.CreateEmployee(employee);
            return Ok("Employee added successfully!");
        }

        [HttpDelete("DeleteEmployee/{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            _service.DeleteEmployee(id);
            return Ok("Employee deleted successfully!");
        }

        [HttpPut("UpdateEmployee")]
        public IActionResult UpdateEmployee(Employee employee)
        {
            _service.UpdateEmployee(employee);
            return Ok("Employee Updated successfully!");
        }
        [HttpGet("GetEmployeeById/{id}")]
        public IActionResult GetEmployeeDetails(int id)
        {
            var employee = _service.GetEmployee(id);
            if (employee == null)
            {
                return NotFound($"Employee with ID {id} not found.");
            }
            return Ok(employee);
        }

        [HttpGet("SearchByName")]
        public IActionResult SearchByName(string name)
        {
            var employees = _service.GetSearchResults(name);
            if (employees == null || !employees.Any())
            {
                return NotFound($"No employees found with name '{name}'.");
            }
            return Ok(employees);
        }
    }
}