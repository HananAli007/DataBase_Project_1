// DataBase_Project_1/Services/IEmployeeService.cs
using Project.Domain.Entities;

namespace DataBase_Project_1.Services
{
    // IEmployeeService interface mein hum apne service layer ke methods ko define karte hain. Ye methods business logic ko represent karte hain aur controller ke zariye call kiye jaate hain. Is interface ko implement karne wali class (EmployeeService) mein hum in methods ka actual implementation denge, jismein hum repository layer ke methods ko call karenge.
    public interface IEmployeeService
    {
        List<Employee> GetSearchResults(string name);
        void CreateEmployee(Employee employee);
        void DeleteEmployee(int id);
        void UpdateEmployee(Employee employee);
        Employee GetEmployee(int id);
        Employee SearchEmployee(string Name);
    }
}