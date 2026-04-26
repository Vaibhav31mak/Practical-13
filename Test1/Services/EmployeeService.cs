using System.Collections.Generic;
using System.Data.Entity;
using System.Threading.Tasks;
using Test1.Data;
using Test1.Models;

// Please read comments for better understanding of what should be ideally done in a real-world application for
// better performance, security, and maintainability and why have I used certain practices.
namespace Test1.Services
{
    // Ideally repository pattern should be used for better separation of concerns and to follow SOLID principles,
    // but as its a normal CRUD application without any complex business logic, I have implemented the service directly
    // without a repository layer for simplicity and to avoid unnecessary abstraction.
    public class EmployeeService
    {
        // The EmployeeDbContext would really be a scoped service in .NET Core, which would be
        // injected into the service via DI using PRIMARY CONSTRUCTOR for better performance and to avoid issues with
        // multiple instances of DbContext. But .NET Framework 4.8 does not have built-in DI,
        // so I have instantiated it directly here. 
        public readonly EmployeeDbContext _context = new EmployeeDbContext();

        // Used lambda functions here for better readability.
        // I have used async/await for better performance and to avoid blocking the main thread,
        // especially in web applications when concurrecy situations arrive.
        public async Task<List<Employee>> GetAllAsync() => 
            await _context.Employees.ToListAsync();

        public async Task<Employee> GetByIdAsync(int id) => 
            await _context.Employees.FindAsync(id);

        // Here I attach changes to context if the employee already exists.
        public async Task SaveAsync(Employee employee)
        {
            if (employee.Id == 0)
            {
                _context.Employees.Add(employee);

            }
            else
            {
                _context.Employees.Attach(employee);
                _context.Entry(employee).State = EntityState.Modified;
            }
            await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee != null)
            {
                _context.Employees.Remove(employee);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}