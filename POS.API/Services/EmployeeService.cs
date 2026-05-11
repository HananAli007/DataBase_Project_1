using Project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Application.Services
{
    public class EmployeeService
    {
        private readonly IEmployeeRepository _repository;

        // Constructor Injection
        public EmployeeService(IEmployeeRepository repository)
        {
            _repository = repository;
        }

        public void CreateEmployee(Employee employee)
        {
            throw new NotImplementedException();
        }

        public List<Employee> GetSearchResults(string name)
        {
            // Business Rule: Agar naam khali ho to empty list bhej do
            if (string.IsNullOrEmpty(name)) return new List<Employee>();

            return _repository.SearchByName(name);
        }
    }
}
