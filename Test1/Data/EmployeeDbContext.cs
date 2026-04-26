using System.Data.Entity;
using Test1.Models;

namespace Test1.Data
{
    // Ideally a primary constructor should be used to inject the connection string for
    // better readability and to follow modern C# practices, but as the practical is required
    // to be done in .NET Framework 4.8, I have used the parameterless constructor
    // and specified the connection string name in the base constructor.
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext() : base("name=EmployeeDbConnection")
        {
        }
        public DbSet<Employee> Employees { get; set; }
    }
}