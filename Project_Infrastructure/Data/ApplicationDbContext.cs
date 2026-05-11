using Project.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Project.Infrastructure.Data
{
    // ApplicationDbContext class Entity Framework Core ka DbContext hai, jo ke database ke saath interact karne ke liye use hota hai. Is class mein hum apne entities ko DbSet ke zariye define karte hain, jisse EF Core ko pata chalta hai ke kaunse tables create karne hain aur unke saath kaise interact karna hai.
    public class ApplicationDbContext : DbContext
    {
        // Constructor jo ke DbContextOptions ko accept karta hai, jismein hum database connection string aur other configurations set karte hain. Ye options hum usually Startup.cs ya Program.cs mein configure karte hain jab hum services ko register karte hain.
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Yeh line batati hai ke 'Employee' model ko database ki 'Employees' table se link karna hai
        public DbSet<Employee> Employees { get; set; }
    }
}
