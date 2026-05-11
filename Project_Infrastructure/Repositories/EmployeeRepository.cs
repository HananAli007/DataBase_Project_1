using Project.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient; // SQL Parameters ke liye
using Project.Infrastructure.Data; // Apne DbContext ke namespace ke mutabiq

namespace Project.Infrastructure.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        // Dependency Injection ke zariye ApplicationDbContext ko inject karna
        private readonly ApplicationDbContext _context;
        public EmployeeRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public void AddEmployee(Employee employee)
        {
            var pFirstName = new SqlParameter("@FirstName", employee.FirstName);
            var pLastName = new SqlParameter("@LastName", employee.LastName);
            var pEmail = new SqlParameter("@Email", employee.Email);
            var pHireDate = new SqlParameter("@HireDate", DateTime.Now);
            var pSalary = new SqlParameter("@Salary", employee.Salary);
            var pIsDeleted = new SqlParameter("@IsDeleted", employee.IsDeleted);
            // Asli Stored Procedure call
            _context.Database.ExecuteSqlRaw(
                "EXEC dbo.sp_AddEmployee @FirstName, @LastName, @Email, @HireDate, @Salary,@IsDeleted",
                                             pFirstName, pLastName, pEmail, pHireDate, pSalary, pIsDeleted);
        }

        public List<Employee> SearchByName(string name)
        {
            // Future mein yahan sp_SearchEmployees ki logic aayegi
            var pName = new SqlParameter("@Name", name);
            return _context.Employees
                           .FromSqlRaw("EXEC dbo.sp_SearchEmployeesByName @Name", pName)
                           .ToList();
        }

        public List<Employee> GetAllEmployees()
        {
            return _context.Employees.ToList();
        }

        public void DeleteEmployee(int id)
        {
            var pId = new SqlParameter("@Id", id);
            _context.Database.ExecuteSqlRaw("EXEC dbo.sp_DeleteEmployee @Id", pId);
        }

        public void UpdateEmployee(Employee employee)
        {
            SqlParameter pId = new SqlParameter("@Id", employee.EmployeeID);
            var pFirstName = new SqlParameter("@FirstName", employee.FirstName);
            var pLastName = new SqlParameter("@LastName", employee.LastName);
            var pEmail = new SqlParameter("@Email", employee.Email);
            var pHireDate = new SqlParameter("@HireDate", employee.HireDate);
            var pSalary = new SqlParameter("@Salary", employee.Salary);
            var pIsDeleted = new SqlParameter("@IsDeleted", employee.IsDeleted);

            _context.Database.ExecuteSqlRaw(
                "EXEC dbo.sp_UpdateEmployee @Id, @FirstName, @LastName, @Email, @HireDate, @Salary, @IsDeleted",
                                             pId, pFirstName, pLastName, pEmail, pHireDate, pSalary, pIsDeleted);

        }
        public Employee GetEmployeeDetails(int id)

        {
            var pId = new SqlParameter("@Id", id);
            return _context.Employees
                           .FromSqlRaw("EXEC dbo.sp_GetEmployeeDetails @Id", pId)
                           .AsEnumerable()
                           .FirstOrDefault();
        }
        public Employee SearchEmployee(string Name)
        {
            var pName = new SqlParameter("@Name", Name);
            return _context.Employees
                           .FromSqlRaw("EXEC dbo.sp_SearchEmployeesByName @Name", pName)
                           .AsEnumerable()
                           .FirstOrDefault();
        }
    }
}