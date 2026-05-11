using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Project.Domain.Entities
{
    // Ye interface EmployeeRepository ke liye contract define karta hai, jismein humne CRUD operations aur search functionality ke methods declare kiye hain.
    public interface IEmployeeRepository
    {
        List<Employee> GetAllEmployees();
        List<Employee> SearchByName(String name);
        void AddEmployee(Employee employee);
        void DeleteEmployee(int id);
        void UpdateEmployee(Employee employee);
        Employee GetEmployeeDetails(int id);
    }
}
