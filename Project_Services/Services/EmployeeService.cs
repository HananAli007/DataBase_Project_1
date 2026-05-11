using Project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

// EmployeeService class IEmployeeService interface ko implement karti hai aur business logic ko handle karti hai. Is class mein hum repository layer ke methods ko call karte hain taake data access operations perform kiye ja sakein. Business logic ke andar hum kuch rules define kar sakte hain, jaise ke agar search term khali ho to empty list return karna, ya agar multiple employees milte hain to pehla employee return karna. Is tarah se service layer humare application ke core business rules ko encapsulate karti hai aur controller ke zariye use ki jaati hai.
namespace DataBase_Project_1.Services
{
    public class EmployeeService : IEmployeeService
    {
        //Dependency Injection ke zariye repository ko inject karna
        private readonly IEmployeeRepository _repository;
        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        // Business Logic: Employees ki list lana
        public List<Employee> GetSearchResults(string name)
        {
            // Business Rule: Agar naam khali ho to empty list bhej do
            if (string.IsNullOrEmpty(name)) return new List<Employee>();

            return _repository.SearchByName(name);
        }

        public void CreateEmployee(Employee employee)
        {
            _repository.AddEmployee(employee);
        }

        public void DeleteEmployee(int id)
        {
            _repository.DeleteEmployee(id);
        }

        public void UpdateEmployee(Employee employee)
        {
            _repository.UpdateEmployee(employee);
        }
        public Employee GetEmployee(int id)
        {
            return _repository.GetEmployeeDetails(id);
        }
        public Employee SearchEmployee(string Name)
        {
            var employees = _repository.SearchByName(Name);
            // Business Rule: Agar multiple employees milte hain to pehla employee return karo
            return employees.FirstOrDefault();
        }
    }
}