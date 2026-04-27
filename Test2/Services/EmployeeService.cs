using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using Test2.Models;

// Please read comments for better understanding of what should be ideally done in a real-world application for
// better performance, security, and maintainability and why have I used certain practices.
namespace Test2.Services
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
        public readonly AppDbContext _context = new AppDbContext();

        // Used lambda functions here for better readability.
        // I have used async/await for better performance and to avoid blocking the main thread,
        // especially in web applications when concurrecy situations arrive.
        public async Task<List<Employee>> GetAllAsync() =>
            await _context.Employees.Include(e => e.Designation).ToListAsync();

        public async Task<Employee> GetByIdAsync(int id) =>
            await _context.Employees.Include(e => e.Designation).FirstOrDefaultAsync(e => e.Id == id);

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

        // Used a separate ViewModel here to only select necessary columns for better performance.
        public async Task<List<EmployeeColumnsViewModel>> GetEmployeeColumnsAsync()
        {
            return await _context.Employees
                .Include(e => e.Designation)
                .Select(e => new EmployeeColumnsViewModel
                {
                    Id = e.Id,
                    FirstName = e.FirstName,
                    MiddleName = e.MiddleName,
                    LastName = e.LastName,
                    DesignationName = e.Designation.DesignationName,
                    DOB = e.DOB,
                    MobileNumber = e.MobileNumber,
                    Address = e.Address,
                    Salary = e.Salary
                })
                .ToListAsync();
        }

        // Used ViewModel here to group by designation and count employees for better performance and to avoid loading unnecessary data.
        public async Task<List<EmployeeCountByDesignationViewModel>> GetEmployeeCountByDesignationAsync()
        {
            return await _context.Employees
                .Include(e => e.Designation)
                .GroupBy(e => e.Designation.DesignationName)
                .Select(g => new EmployeeCountByDesignationViewModel
                {
                    DesignationName = g.Key,
                    Count = g.Count()
                })
                .ToListAsync();
        }

    }
}