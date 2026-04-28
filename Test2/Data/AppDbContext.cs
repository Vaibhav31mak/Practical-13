using System.Data.Entity;
using Test2.Models;

// Ideally a primary constructor should be used to inject the connection string for better readability and to follow modern C# practices,
// but as the practical is required to be done in .NET Framework 4.8.
public class AppDbContext : DbContext
{
    public AppDbContext() : base("name=DefaultConnection") { }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Designation> Designations { get; set; }
}